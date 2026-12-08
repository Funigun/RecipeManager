using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Features.Units;
using RecipeManager.Api.Features.Units.Command.CreateUnit;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.Units;

[CollectionDefinition("Units", DisableParallelization = true)]
public sealed class UnitsCollectionDefinition
{
}

[Collection("Units")]
[Trait("Core.Api", "Units")]
public sealed class CreateUnitTests : BaseIntegrationTest
{
    public CreateUnitTests(WebApiFactory apiFactory) : base(apiFactory)
    {

    }

    [Fact]
    public async Task CreateUnit_ShouldReturn_NotAuthorized_ForNonAdminUser()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));

        CreateUnitRequest createUnitRequest = new(
            "Valid Unit", "VA", "Valid Units", "VAs", 0, true, 1.25m
        );
        using StringContent content = new(JsonSerializer.Serialize(createUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("", "TU", "", "", 1, true, "Missing Unit Name")]
    [InlineData("Test", "", "Tests", "", 1, true, "Missing Short Name")]
    [InlineData("Another Unit", "AU", "Another Units", "AUs", 100, true, "Invalid Unit Group")]
    [InlineData("Duplicated Name", null, "Duplicated Names", null, 1, true, "Duplicate Unit Name")]
    [InlineData("Test", "Duplicated Short Name", "Tests", "Duplicated Short Names", 1, true, "Duplicate Unit Short Name")]
    public async Task CreateUnit_ShouldReturn_BadRequest_ForInvalidInput(string unitName, string? shortName, string pluralName, string? pluralShortName, int group, bool isReferenceUnit, string justification)
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        CreateUnitRequest createUnitRequest = new(unitName, shortName, pluralName, pluralShortName, group, isReferenceUnit, 1);
        using StringContent content = new(JsonSerializer.Serialize(createUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(response.StatusCode == System.Net.HttpStatusCode.BadRequest, $"Expected BadRequest for justification: {justification}");
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.NotEmpty(problem.Errors);
    }

    [Fact]
    public async Task CreateUnit_ShouldReturn_UnitId_ForValidInput()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        CreateUnitRequest createUnitRequest = new(
            "Valid Unit", "VA", "Valid Units", "VAs", 0, false, 0.5m
        );
        using StringContent content = new(JsonSerializer.Serialize(createUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);
        string responseContent = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        CreateUnitResponse? unitId = JsonSerializer.Deserialize<CreateUnitResponse?>(responseContent, JsonOptions);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.NotNull(unitId);
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Contains(UnitsGroup.UnitById(unitId.Id), response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Valid Units", unitId.PluralName);
        Assert.Equal("VAs", unitId.PluralShortName);
        Assert.Equal("Weight", unitId.Group);
        Assert.False(unitId.IsReferenceUnit);
        Assert.Equal(0.5m, unitId.ConversionFactor);
        Assert.DoesNotContain("\"primaryUnit\"", responseContent, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateUnit_ShouldReject_SecondReferenceUnitInGroup()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        CreateUnitRequest request = new("Second Gram", null, "Second Grams", null, 0, true, 1m);
        using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Contains(problem.Errors.Values.SelectMany(errors => errors), message => message == "Group already has a reference unit");
    }

    [Fact]
    public async Task CreateUnit_ShouldReject_ReferenceFactorOtherThanOne()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        RecipeManager.Api.Domain.Units.Unit existingReference = await DbContext.Units.SingleAsync(
            unit => unit.Name == "Can",
            TestContext.Current.CancellationToken);
        existingReference.IsReferenceUnit = false;
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        try
        {
            CreateUnitRequest request = new("Invalid Reference", null, "Invalid References", null, 2, true, 1.25m);
            using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }
        finally
        {
            existingReference.IsReferenceUnit = true;
            await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task CreateUnit_ShouldAllow_GroupWithoutAReferenceUnit()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        RecipeManager.Api.Domain.Units.Unit existingReference = await DbContext.Units.SingleAsync(
            unit => unit.Name == "Can",
            TestContext.Current.CancellationToken);
        existingReference.IsReferenceUnit = false;
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        try
        {
            CreateUnitRequest request = new("Quantity Unit", null, "Quantity Units", null, 2, false, 2m);
            using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);
            CreateUnitResponse? created = await response.Content.ReadFromJsonAsync<CreateUnitResponse>(JsonOptions, TestContext.Current.CancellationToken);

            Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(created);
            Assert.False(created.IsReferenceUnit);
            Assert.Equal("Quantity", created.Group);
        }
        finally
        {
            existingReference.IsReferenceUnit = true;
            await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task CreateUnit_ShouldReject_FactorWithMoreThanTwoDecimalPlaces()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        CreateUnitRequest request = new("Fractional Unit", null, "Fractional Units", null, 0, false, 0.123m);
        using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateUnit_ShouldReject_NonPositiveConversionFactor()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        foreach (decimal conversionFactor in new[] { 0m, -0.5m })
        {
            CreateUnitRequest request = new($"Invalid Factor {conversionFactor}", null, "Invalid Factors", null, 2, false, conversionFactor);
            using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await HttpClient.PostAsync(UnitsGroup.Route, content, TestContext.Current.CancellationToken);

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Features.Units;
using RecipeManager.Api.Features.Units.Command.UpdateUnit;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.Units;

[Collection("Units")]
[Trait("Core.Api", "Units")]
public sealed class UpdateUnitTests : BaseIntegrationTest
{
    public UpdateUnitTests(WebApiFactory apiFactory) : base(apiFactory)
    {
    }

    [Fact]
    public async Task UpdateUnit_ShouldReturn_NotAuthorized_ForNonAdminUser()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));

        Guid unitId = Guid.CreateVersion7();
        UpdateUnitRequest updateUnitRequest = new("Updated Unit", "UU", "Updated Units", "UUs", 0, true, 1);
        using StringContent content = new(JsonSerializer.Serialize(updateUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("", "TU", "", "", 1, true, "Missing Unit Name")]
    [InlineData("Test", "", "Tests", "", 1, true, "Missing Short Name")]
    [InlineData("Another Unit", "AU", "Another Units", "AUs", 100, true, "Invalid Unit Group")]
    public async Task UpdateUnit_ShouldReturn_BadRequest_ForInvalidInput(string unitName, string? shortName, string pluralName, string? pluralShortName, int group, bool isReferenceUnit, string justification)
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = await DbContext.Units.AsNoTracking().Select(unit => unit.Id.Value).FirstAsync(TestContext.Current.CancellationToken);
        UpdateUnitRequest updateUnitRequest = new(unitName, shortName, pluralName, pluralShortName, group, isReferenceUnit, 1);
        using StringContent content = new(JsonSerializer.Serialize(updateUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(response.StatusCode == System.Net.HttpStatusCode.BadRequest, $"Expected BadRequest for justification: {justification}");
    }

    [Fact]
    public async Task UpdateUnit_ShouldReturn_BadRequest_ForDuplicatedName()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = (await DbContext.Units.AsNoTracking().FirstAsync(unit => unit.Name != "Duplicated Name", TestContext.Current.CancellationToken)).Id.Value;
        UpdateUnitRequest updateUnitRequest = new("Duplicated Name", "shortName", "Duplicated Names", "shortNames", 1, true, 1);
        using StringContent content = new(JsonSerializer.Serialize(updateUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUnit_ShouldReturn_BadRequest_ForDuplicatedShortName()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = (await DbContext.Units.AsNoTracking().FirstAsync(unit => unit.ShortName != "Duplicated Short Name", TestContext.Current.CancellationToken)).Id.Value;
        UpdateUnitRequest updateUnitRequest = new("Duplicated", "Duplicated Short Name", "Duplicateds", "Duplicated Short Names", 1, true, 1);
        using StringContent content = new(JsonSerializer.Serialize(updateUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUnit_ShouldReturn_NoContent_ForValidInput()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = await DbContext.Units.AsNoTracking().Where(unit => unit.Name == "To Update").Select(unit => unit.Id.Value).FirstAsync(TestContext.Current.CancellationToken);
        UpdateUnitRequest updateUnitRequest = new("To Update", "UU", "Updated Units", "UUs", 0, false, 0.75m);
        using StringContent content = new(JsonSerializer.Serialize(updateUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
        decimal conversionFactor = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Id == new RecipeManager.Api.Domain.Units.UnitId(unitId))
            .Select(unit => unit.ConversionFactor)
            .SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0.75m, conversionFactor);
    }

    [Fact]
    public async Task UpdateUnit_ShouldAllow_DemotingThenPromotingReferenceUnit()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid referenceUnitId = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Name == "Gram")
            .Select(unit => unit.Id.Value)
            .SingleAsync(TestContext.Current.CancellationToken);
        Guid replacementUnitId = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Name == "To Update")
            .Select(unit => unit.Id.Value)
            .SingleAsync(TestContext.Current.CancellationToken);

        try
        {
            UpdateUnitRequest demoteRequest = new("Gram", "g,", "Grams", "g", 0, false, 1m);
            using StringContent demoteContent = new(JsonSerializer.Serialize(demoteRequest), Encoding.UTF8, "application/json");
            HttpResponseMessage demoteResponse = await HttpClient.PutAsync(UnitsGroup.UnitById(referenceUnitId), demoteContent, TestContext.Current.CancellationToken);

            Assert.Equal(System.Net.HttpStatusCode.NoContent, demoteResponse.StatusCode);
            Assert.False(await DbContext.Units.AsNoTracking()
                .Where(unit => unit.Id == new RecipeManager.Api.Domain.Units.UnitId(referenceUnitId))
                .Select(unit => unit.IsReferenceUnit)
                .SingleAsync(TestContext.Current.CancellationToken));
            Assert.False(await DbContext.Units.AsNoTracking()
                .AnyAsync(
                    unit => unit.Group == RecipeManager.Api.Domain.Units.Enums.UnitGroup.Weight
                        && unit.IsReferenceUnit,
                    TestContext.Current.CancellationToken));

            UpdateUnitRequest promoteRequest = new("To Update", null, "To Update", null, 0, true, 1m);
            using StringContent promoteContent = new(JsonSerializer.Serialize(promoteRequest), Encoding.UTF8, "application/json");
            HttpResponseMessage promoteResponse = await HttpClient.PutAsync(UnitsGroup.UnitById(replacementUnitId), promoteContent, TestContext.Current.CancellationToken);

            Assert.Equal(System.Net.HttpStatusCode.NoContent, promoteResponse.StatusCode);
            Assert.True(await DbContext.Units.AsNoTracking()
                .Where(unit => unit.Id == new RecipeManager.Api.Domain.Units.UnitId(replacementUnitId))
                .Select(unit => unit.IsReferenceUnit)
                .SingleAsync(TestContext.Current.CancellationToken));
        }
        finally
        {
            await DbContext.Units
                .Where(unit => unit.Id == new RecipeManager.Api.Domain.Units.UnitId(replacementUnitId))
                .ExecuteUpdateAsync(update => update.SetProperty(unit => unit.IsReferenceUnit, false), TestContext.Current.CancellationToken);
            await DbContext.Units
                .Where(unit => unit.Id == new RecipeManager.Api.Domain.Units.UnitId(referenceUnitId))
                .ExecuteUpdateAsync(update => update.SetProperty(unit => unit.IsReferenceUnit, true), TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task UpdateUnit_ShouldReject_SecondReferenceUnitInGroup()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Name == "To Update")
            .Select(unit => unit.Id.Value)
            .SingleAsync(TestContext.Current.CancellationToken);
        UpdateUnitRequest request = new("To Update", null, "To Update", null, 0, true, 1m);
        using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(true, 0.5)]
    [InlineData(false, 0.123)]
    public async Task UpdateUnit_ShouldReject_InvalidConversionFactor(bool isReferenceUnit, decimal conversionFactor)
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Name == (isReferenceUnit ? "Gram" : "To Update"))
            .Select(unit => unit.Id.Value)
            .SingleAsync(TestContext.Current.CancellationToken);
        UpdateUnitRequest request = new("Valid Unit", null, "Valid Units", null, 0, isReferenceUnit, conversionFactor);
        using StringContent content = new(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(unitId), content, TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUnit_ShouldReturn_NotFound_ForNonExistingUnit()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
        string uniqueName = $"Updated {Guid.CreateVersion7():N}";
        UpdateUnitRequest updateUnitRequest = new(uniqueName, null, uniqueName, null, 0, true, 1);
        using StringContent content = new(JsonSerializer.Serialize(updateUnitRequest), Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await HttpClient.PutAsync(UnitsGroup.UnitById(Guid.CreateVersion7()), content, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }
}

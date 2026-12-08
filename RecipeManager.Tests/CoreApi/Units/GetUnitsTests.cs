using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Features.Units;
using RecipeManager.Api.Features.Units.Query.GetAllUnits;
using RecipeManager.Api.Features.Units.Query.GetPrimaryUnits;
using RecipeManager.Api.Features.Units.Query.GetUnitById;
using RecipeManager.Api.Shared.Contracts.Authorization;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.Units;

[Collection("Units")]
[Trait("Core.Api", "Units")]
public sealed class GetUnitsTests : BaseIntegrationTest
{
    public GetUnitsTests(WebApiFactory apiFactory) : base(apiFactory)
    {
    }

    [Fact]
    public async Task GetUnits_ShouldReturn_NotAuthorized_WhenUserIsNotLoggedIn()
    {
        // Act
        HttpResponseMessage response = await HttpClient.GetAsync(UnitsGroup.Route, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAllUnits_ShouldReturn_DisabledActions_ForNonAdminUser()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));

        // Act
        HttpResponseMessage response = await HttpClient.GetAsync(UnitsGroup.Route, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.NotNull(content);

        GetAllUnitsCollectionResponse? units = JsonSerializer.Deserialize<GetAllUnitsCollectionResponse>(content, JsonOptions);
        Assert.NotNull(units);
        Assert.NotEmpty(units.Units);
        Assert.False(units.Actions.CanAdd);
        Assert.DoesNotContain("\"primaryUnit\"", content, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"isBaseUnit\"", content, StringComparison.OrdinalIgnoreCase);
        GetAllUnitsResponse gram = units.Units.Single(unit => unit.Name == "Gram");
        Assert.Equal("Weight", gram.Group);
        Assert.True(gram.IsReferenceUnit);
        Assert.Equal(1m, gram.ConversionFactor);
        Assert.All(units.Units, unit =>
        {
            Assert.True(unit.Actions.CanView);
            Assert.False(unit.Actions.CanEdit);
            Assert.False(unit.Actions.CanDelete);
        });
    }

    [Fact]
    public async Task GetAllUnits_ShouldReturn_EnabledActions_ForAdminUser()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        // Act
        HttpResponseMessage response = await HttpClient.GetAsync(UnitsGroup.Route, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.NotNull(content);

        GetAllUnitsCollectionResponse? units = JsonSerializer.Deserialize<GetAllUnitsCollectionResponse>(content, JsonOptions);
        Assert.NotNull(units);
        Assert.NotEmpty(units.Units);
        Assert.True(units.Actions.CanAdd);
        Assert.DoesNotContain("\"primaryUnit\"", content, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"isBaseUnit\"", content, StringComparison.OrdinalIgnoreCase);
        Assert.All(units.Units, unit =>
        {
            Assert.True(unit.Actions.CanView);
            Assert.True(unit.Actions.CanEdit);
            Assert.True(unit.Actions.CanDelete);
        });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetUnitById_ShouldReturnActions_ForCurrentUser(bool isAdmin)
    {
        // Arrange
        ICurrentUser user = isAdmin ? UserMockFactory.CreateMockedAdmin() : UserMockFactory.CreateMockedUser();
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(user));
        Guid unitId = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Name == "Gram")
            .Select(unit => unit.Id.Value)
            .SingleAsync(TestContext.Current.CancellationToken);

        // Act
        HttpResponseMessage response = await HttpClient.GetAsync(UnitsGroup.UnitById(unitId), TestContext.Current.CancellationToken);
        string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        GetUnitByIdResponse? unit = JsonSerializer.Deserialize<GetUnitByIdResponse>(content, JsonOptions);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.NotNull(unit);
        Assert.True(unit.Actions.CanView);
        Assert.Equal(isAdmin, unit.Actions.CanEdit);
        Assert.Equal(isAdmin, unit.Actions.CanDelete);
        Assert.Equal("Weight", unit.Group);
        Assert.True(unit.IsReferenceUnit);
        Assert.Equal(1m, unit.ConversionFactor);
        Assert.DoesNotContain("\"primaryUnit\"", content, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"isBaseUnit\"", content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetPrimaryUnits_ShouldReturn_OnlyReferenceUnitsAndExcludeGroupsWithoutOne()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));

        RecipeManager.Api.Domain.Units.Unit quantityReference = await DbContext.Units.SingleAsync(
            unit => unit.Name == "Can",
            TestContext.Current.CancellationToken);
        quantityReference.IsReferenceUnit = false;
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        try
        {
            HttpResponseMessage response = await HttpClient.GetAsync(UnitsGroup.PrimaryUnitsRoute, TestContext.Current.CancellationToken);
            response.EnsureSuccessStatusCode();
            GetPrimaryUnitsResponse[]? units = await response.Content.ReadFromJsonAsync<GetPrimaryUnitsResponse[]>(JsonOptions, TestContext.Current.CancellationToken);

            Assert.NotNull(units);
            Assert.DoesNotContain(units, unit => unit.UnitId == quantityReference.Id.Value);
            HashSet<Guid> referenceUnitIds = await DbContext.Units.AsNoTracking()
                .Where(unit => unit.IsReferenceUnit)
                .Select(unit => unit.Id.Value)
                .ToHashSetAsync(TestContext.Current.CancellationToken);
            Assert.True(referenceUnitIds.SetEquals(units.Select(unit => unit.UnitId)));
        }
        finally
        {
            quantityReference.IsReferenceUnit = true;
            await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task GetUnitById_ShouldReturn_NotFound_ForNonExistingUnit()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        HttpResponseMessage response = await HttpClient.GetAsync(UnitsGroup.UnitById(Guid.CreateVersion7()), TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }
}

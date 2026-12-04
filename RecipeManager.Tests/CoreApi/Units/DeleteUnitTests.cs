using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Features.Units;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.Units;

[Trait("Core.Api", "Units")]
public sealed class DeleteUnitTests : BaseIntegrationTest
{
    public DeleteUnitTests(WebApiFactory apiFactory) : base(apiFactory)
    {
    }

    [Fact]
    public async Task DeleteUnit_ShouldReturn_NotAuthorized_ForNonAdminUser()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));
        Guid guid = Guid.CreateVersion7();

        // Act
        HttpResponseMessage response = await HttpClient.DeleteAsync(UnitsGroup.UnitById(guid), TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteUnit_ShouldReturn_NotFound_ForNonExistingUnit()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
        Guid guid = Guid.CreateVersion7();

        // Act
        HttpResponseMessage response = await HttpClient.DeleteAsync(UnitsGroup.UnitById(guid), TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteUnit_ShouldReturn_NoContent_ForExistingUnit()
    {
        // Arrange
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid unitId = (await DbContext.Units.AsNoTracking().FirstAsync(unit => unit.Name == "To Delete", TestContext.Current.CancellationToken)).Id.Value;

        // Act
        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(UnitsGroup.UnitById(unitId), TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteUnit_ShouldReject_DeletingReferenceUnit()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Guid referenceUnitId = await DbContext.Units.AsNoTracking()
            .Where(unit => unit.Name == "Gram")
            .Select(unit => unit.Id.Value)
            .SingleAsync(TestContext.Current.CancellationToken);

        HttpResponseMessage response = await HttpClient.DeleteAsync(UnitsGroup.UnitById(referenceUnitId), TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(await DbContext.Units.AnyAsync(unit => unit.Id.Value == referenceUnitId, TestContext.Current.CancellationToken));
    }
}

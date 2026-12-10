using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.ValueObjects;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Features.Units;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.Units;

[Collection("Units")]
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

        Unit unusedUnit = Unit.Create($"Unused {Guid.CreateVersion7():N}", null, "Unused Units", null, RecipeManager.Api.Domain.Units.Enums.UnitGroup.Weight, false, 1m);
        DbContext.Units.Add(unusedUnit);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act
        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(UnitsGroup.UnitById(unusedUnit.Id.Value), TestContext.Current.CancellationToken);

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
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Contains(problem.Errors.Values.SelectMany(errors => errors), message => message == "Cannot delete a group's reference unit; demote it first");
        Assert.True(await DbContext.Units.AnyAsync(
            unit => unit.Id == new RecipeManager.Api.Domain.Units.UnitId(referenceUnitId),
            TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("global-primary")]
    [InlineData("private-primary")]
    [InlineData("global-conversion")]
    [InlineData("recipe-line")]
    [InlineData("recipe-output")]
    [InlineData("recipe-basis")]
    public async Task DeleteUnit_ShouldReject_DeletingUnitInUse(string usage)
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        Unit targetUnit = Unit.Create(
            $"In use {Guid.CreateVersion7():N}",
            null,
            $"In use units {Guid.CreateVersion7():N}",
            null,
            RecipeManager.Api.Domain.Units.Enums.UnitGroup.Weight,
            false,
            1m);
        DbContext.Units.Add(targetUnit);
        Unit gram = await DbContext.Units.SingleAsync(unit => unit.Name == "Gram", TestContext.Current.CancellationToken);
        ShoppingListCategory category = await DbContext.ShoppingListCategories.SingleAsync(
            shoppingCategory => shoppingCategory.Name == "Test Shopping List Category",
            TestContext.Current.CancellationToken);

        if (usage == "global-primary")
        {
            DbContext.GlobalIngredients.Add(GlobalIngredient.Create("Delete global primary", targetUnit, category));
        }
        else if (usage == "private-primary")
        {
            DbContext.PrivateIngredients.Add(PrivateIngredient.Create("delete-test-owner", "Delete private primary", targetUnit, category));
        }
        else if (usage == "global-conversion")
        {
            GlobalIngredient ingredient = GlobalIngredient.Create("Delete global conversion", gram, category);
            ingredient.AddConversion(targetUnit, 1m);
            DbContext.GlobalIngredients.Add(ingredient);
        }
        else
        {
            GlobalIngredient ingredient = GlobalIngredient.Create($"Delete recipe {usage}", gram, category);
            Unit outputUnit = usage == "recipe-output" ? targetUnit : gram;
            Unit basisUnit = usage == "recipe-basis" ? targetUnit : gram;
            Unit lineUnit = usage == "recipe-line" ? targetUnit : gram;
            Recipe recipe = Recipe.Create(
                "delete-test-owner",
                $"Delete recipe {usage}",
                RecipeAmount.Create(1m, outputUnit),
                1,
                RecipeDifficulty.Easy,
                new RecipeNutrition
                {
                    Calories = 0,
                    Carbohydrates = 0,
                    Fats = 0,
                    Proteins = 0,
                    BasisAmount = 1m,
                    BasisUnit = basisUnit
                });
            recipe.AddIngredient(RecipeIngredient.ForGlobal(ingredient, lineUnit, 1m));
            recipe.AddSection(RecipeSection.Create((int)RecipeSectionType.IngredientsPreparation, [RecipeStep.Create(1, "Prepare", null)]));
            recipe.AddSection(RecipeSection.Create((int)RecipeSectionType.Cooking, [RecipeStep.Create(1, "Cook", null)]));
            DbContext.GlobalIngredients.Add(ingredient);
            DbContext.Recipes.Add(recipe);
        }

        if (usage.StartsWith("recipe-", StringComparison.Ordinal))
        {
            await DbContext.Database.OpenConnectionAsync(TestContext.Current.CancellationToken);
            try
            {
                await DbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.RecipeStep ON", TestContext.Current.CancellationToken);
                await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
            }
            finally
            {
                await DbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.RecipeStep OFF", TestContext.Current.CancellationToken);
                await DbContext.Database.CloseConnectionAsync();
            }
        }
        else
        {
            await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        HttpResponseMessage response = await HttpClient.DeleteAsync(UnitsGroup.UnitById(targetUnit.Id.Value), TestContext.Current.CancellationToken);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Contains(problem.Errors.Values.SelectMany(errors => errors), message => message == "Cannot delete a unit that is in use");
        Assert.True(await DbContext.Units.AnyAsync(unit => unit.Id == targetUnit.Id, TestContext.Current.CancellationToken));
    }
}

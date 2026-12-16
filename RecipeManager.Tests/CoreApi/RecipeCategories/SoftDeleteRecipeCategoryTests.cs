using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.ValueObjects;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Api.Features.RecipeCategories.Query.GetActiveRecipeCategoryOptions;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.RecipeCategories;

[Trait("Core.Api", "RecipeCategories")]
[Collection("RecipeCategories")]
public sealed class SoftDeleteRecipeCategoryTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task SoftDelete_DeactivatesCategoryAndPreservesRecipeAssignment()
    {
        UseAdmin();
        RecipeCategory category = RecipeCategory.Create(
            $"SoftDeleteRecipeCategory-{Guid.NewGuid():N}",
            RecipeCategoryType.Events);
        Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        Recipe recipe = CreateRecipeWithCategory(category, unit);
        DbContext.RecipeCategories.Add(category);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        RecipeCategory deleted = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken);
        Assert.Equal(category.Id, deleted.Id);
        Assert.Equal(RecipeCategoryStatus.Inactive, deleted.Status);
        Assert.True(await DbContext.Recipes.AsNoTracking()
            .AnyAsync(
                candidate => candidate.Id == recipe.Id
                    && candidate.Categories.Any(recipeCategory => recipeCategory.Id == category.Id),
                TestContext.Current.CancellationToken));

        UseRegularUser();
        using HttpResponseMessage optionsResponse = await HttpClient.GetAsync(
            RecipeCategoriesGroup.OptionsRoute,
            TestContext.Current.CancellationToken);
        RecipeCategoryOptionDto[] options = (await optionsResponse.Content
            .ReadFromJsonAsync<RecipeCategoryOptionDto[]>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.OK, optionsResponse.StatusCode);
        Assert.DoesNotContain(options, option => option.Id == category.Id.Value);
    }

    [Fact]
    public async Task SoftDelete_EnforcesAuthorizationLifecycleAndRouteErrors()
    {
        RecipeCategory category = RecipeCategory.Create(
            $"SoftDeleteRecipeCategory-{Guid.NewGuid():N}",
            RecipeCategoryType.Events);
        Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        Recipe recipe = CreateRecipeWithCategory(category, unit);
        DbContext.RecipeCategories.Add(category);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        UseRegularUser();
        using HttpResponseMessage forbiddenResponse = await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResponse.StatusCode);
        RecipeCategory unchanged = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken);
        Assert.Equal(RecipeCategoryStatus.Active, unchanged.Status);
        Assert.True(await DbContext.Recipes.AsNoTracking()
            .AnyAsync(
                candidate => candidate.Id == recipe.Id
                    && candidate.Categories.Any(recipeCategory => recipeCategory.Id == category.Id),
                TestContext.Current.CancellationToken));

        UseAdmin();
        using HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using HttpResponseMessage alreadyInactiveResponse = await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            TestContext.Current.CancellationToken);
        ValidationProblemDetails validationProblem = (await alreadyInactiveResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.BadRequest, alreadyInactiveResponse.StatusCode);
        Assert.Equal(
            ["The category is not in the required state for this operation."],
            validationProblem.Errors["CategoryId"]);

        using HttpResponseMessage missingResponse = await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.CategoryById(Guid.NewGuid()),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);

        using HttpResponseMessage invalidIdResponse = await HttpClient.DeleteAsync(
            $"{RecipeCategoriesGroup.Route}/not-a-guid",
            TestContext.Current.CancellationToken);
        string invalidIdResponseBody = await invalidIdResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(
            invalidIdResponse.StatusCode == HttpStatusCode.BadRequest,
            $"Expected BadRequest but got {invalidIdResponse.StatusCode}: {invalidIdResponseBody}");

        HttpClient.DefaultRequestHeaders.Authorization = null;
        using HttpResponseMessage unauthenticatedResponse = await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedResponse.StatusCode);
    }

    private static Recipe CreateRecipeWithCategory(RecipeCategory category, Unit unit)
    {
        RecipeNutrition nutrition = new()
        {
            BasisAmount = 1,
            BasisUnit = unit
        };
        Recipe recipe = Recipe.Create(
            $"recipe-category-owner-{Guid.NewGuid():N}",
            "Recipe category soft-delete test recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            nutrition);
        recipe.AddCategory(category);
        return recipe;
    }

    private void UseAdmin()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
    }

    private void UseRegularUser()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));
    }
}

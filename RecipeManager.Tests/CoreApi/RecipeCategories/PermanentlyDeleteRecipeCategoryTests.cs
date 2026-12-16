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
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.RecipeCategories;

[Trait("Core.Api", "RecipeCategories")]
[Collection("RecipeCategories")]
public sealed class PermanentlyDeleteRecipeCategoryTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task PermanentlyDelete_RemovesInactiveUnassignedCategory()
    {
        UseAdmin();
        RecipeCategory category = CreateInactiveCategory();
        DbContext.RecipeCategories.Add(category);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await DeleteAsync(category.Id.Value);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(
            string.Empty,
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.False(await DbContext.RecipeCategories.AsNoTracking()
            .AnyAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PermanentlyDelete_EnforcesAuthorizationLifecycleAssignmentsAndMissingCategory()
    {
        RecipeCategory assignedCategory = CreateInactiveCategory();
        RecipeCategory activeCategory = RecipeCategory.Create(
            $"PermanentlyDeleteRecipeCategory-{Guid.NewGuid():N}",
            RecipeCategoryType.Events);
        Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        Recipe recipe = CreateRecipeWithCategory(assignedCategory, unit);
        DbContext.RecipeCategories.AddRange(assignedCategory, activeCategory);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        UseRegularUser();
        using HttpResponseMessage forbiddenResponse = await DeleteAsync(assignedCategory.Id.Value);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResponse.StatusCode);
        await AssertCategoryStatusAsync(assignedCategory, RecipeCategoryStatus.Inactive);
        await AssertRecipeAssignmentExistsAsync(assignedCategory, recipe);

        UseAdmin();
        using HttpResponseMessage assignedResponse = await DeleteAsync(assignedCategory.Id.Value);
        ValidationProblemDetails assignedProblem = (await assignedResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.BadRequest, assignedResponse.StatusCode);
        Assert.Contains("assigned", assignedProblem.Errors["CategoryId"][0], StringComparison.OrdinalIgnoreCase);
        await AssertCategoryStatusAsync(assignedCategory, RecipeCategoryStatus.Inactive);
        await AssertRecipeAssignmentExistsAsync(assignedCategory, recipe);

        using HttpResponseMessage activeResponse = await DeleteAsync(activeCategory.Id.Value);
        ValidationProblemDetails activeProblem = (await activeResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.BadRequest, activeResponse.StatusCode);
        Assert.Equal(
            ["Only inactive recipe categories can be permanently deleted."],
            activeProblem.Errors["CategoryId"]);
        await AssertCategoryStatusAsync(activeCategory, RecipeCategoryStatus.Active);

        using HttpResponseMessage missingResponse = await DeleteAsync(Guid.NewGuid());
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    private static RecipeCategory CreateInactiveCategory()
    {
        RecipeCategory category = RecipeCategory.Create(
            $"PermanentlyDeleteRecipeCategory-{Guid.NewGuid():N}",
            RecipeCategoryType.Events);
        category.Deactivate();
        return category;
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
            "Recipe category permanent-delete test recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            nutrition);
        recipe.AddCategory(category);
        return recipe;
    }

    private async Task<HttpResponseMessage> DeleteAsync(Guid categoryId)
    {
        return await HttpClient.DeleteAsync(
            RecipeCategoriesGroup.PermanentlyDeleteCategory(categoryId),
            TestContext.Current.CancellationToken);
    }

    private async Task AssertRecipeAssignmentExistsAsync(RecipeCategory category, Recipe recipe)
    {
        Assert.True(await DbContext.Recipes.AsNoTracking()
            .AnyAsync(
                candidate => candidate.Id == recipe.Id
                    && candidate.Categories.Any(recipeCategory => recipeCategory.Id == category.Id),
                TestContext.Current.CancellationToken));
    }

    private async Task AssertCategoryStatusAsync(RecipeCategory category, RecipeCategoryStatus status)
    {
        RecipeCategory persistedCategory = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken);
        Assert.Equal(status, persistedCategory.Status);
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

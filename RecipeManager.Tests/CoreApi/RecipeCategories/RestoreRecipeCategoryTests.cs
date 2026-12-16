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
public sealed class RestoreRecipeCategoryTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task Restore_ActivatesCategoryAndPreservesRecipeAssignment()
    {
        UseAdmin();
        RecipeCategory category = CreateInactiveCategory();
        Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        Recipe recipe = CreateRecipeWithCategory(category, unit);
        DbContext.RecipeCategories.Add(category);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.PostAsync(
            RecipeCategoriesGroup.RestoreCategory(category.Id.Value),
            content: null,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(
            string.Empty,
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        RecipeCategory restored = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken);
        Assert.Equal(RecipeCategoryStatus.Active, restored.Status);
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
        Assert.Contains(options, option => option.Id == category.Id.Value);
    }

    [Fact]
    public async Task Restore_EnforcesAuthorizationLifecycleAndRouteErrors()
    {
        RecipeCategory inactiveCategory = CreateInactiveCategory();
        RecipeCategory activeCategory = RecipeCategory.Create(
            $"RestoreRecipeCategory-{Guid.NewGuid():N}",
            RecipeCategoryType.Events);
        Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        Recipe recipe = CreateRecipeWithCategory(inactiveCategory, unit);
        DbContext.RecipeCategories.AddRange(inactiveCategory, activeCategory);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        UseRegularUser();
        using HttpResponseMessage forbiddenResponse = await RestoreAsync(inactiveCategory.Id.Value);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResponse.StatusCode);
        RecipeCategory unchanged = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == inactiveCategory.Id, TestContext.Current.CancellationToken);
        Assert.Equal(RecipeCategoryStatus.Inactive, unchanged.Status);
        Assert.True(await DbContext.Recipes.AsNoTracking()
            .AnyAsync(
                candidate => candidate.Id == recipe.Id
                    && candidate.Categories.Any(recipeCategory => recipeCategory.Id == inactiveCategory.Id),
                TestContext.Current.CancellationToken));

        UseAdmin();
        using HttpResponseMessage alreadyActiveResponse = await RestoreAsync(activeCategory.Id.Value);
        ValidationProblemDetails validationProblem = (await alreadyActiveResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.BadRequest, alreadyActiveResponse.StatusCode);
        Assert.Equal(
            ["Only inactive recipe categories can be restored."],
            validationProblem.Errors["CategoryId"]);

        using HttpResponseMessage missingResponse = await RestoreAsync(Guid.NewGuid());
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);

        HttpClient.DefaultRequestHeaders.Authorization = null;
        using HttpResponseMessage unauthenticatedResponse = await RestoreAsync(inactiveCategory.Id.Value);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedResponse.StatusCode);
    }

    private static RecipeCategory CreateInactiveCategory()
    {
        RecipeCategory category = RecipeCategory.Create(
            $"RestoreRecipeCategory-{Guid.NewGuid():N}",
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
            "Recipe category restore test recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            nutrition);
        recipe.AddCategory(category);
        return recipe;
    }

    private async Task<HttpResponseMessage> RestoreAsync(Guid categoryId)
    {
        return await HttpClient.PostAsync(
            RecipeCategoriesGroup.RestoreCategory(categoryId),
            content: null,
            TestContext.Current.CancellationToken);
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

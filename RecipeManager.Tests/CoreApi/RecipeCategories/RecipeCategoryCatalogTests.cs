using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.ValueObjects;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Api.Features.RecipeCategories.Query.GetActiveRecipeCategoryOptions;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryTypes;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.RecipeCategories;

[Trait("Core.Api", "RecipeCategories")]
public sealed class RecipeCategoryCatalogTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task Catalog_FiltersSortsPagesAndReportsAssignmentActions()
    {
        UseAdmin();
        string prefix = $"RecipeCategory-{Guid.NewGuid():N}";
        RecipeCategory alpha = CreateCategory($"{prefix}-Alpha", RecipeCategoryType.Cuisine);
        RecipeCategory activeZulu = CreateCategory($"{prefix}-Zulu", RecipeCategoryType.Events);
        RecipeCategory inactive = CreateCategory($"{prefix}-Bravo", RecipeCategoryType.Course, RecipeCategoryStatus.Inactive);
        RecipeCategory inactiveInUse = CreateCategory(
            $"{prefix}-Charlie",
            RecipeCategoryType.MealType,
            RecipeCategoryStatus.Inactive);
        RecipeCategory extraOne = CreateCategory($"{prefix}-Delta", RecipeCategoryType.CookingMethod);
        RecipeCategory extraTwo = CreateCategory($"{prefix}-Echo", RecipeCategoryType.Course);

        Unit unit = Unit.Create(
            $"RecipeCategoryUnit-{Guid.NewGuid():N}",
            null,
            "RecipeCategory test units",
            null,
            UnitGroup.Weight,
            false,
            1);
        RecipeNutrition nutrition = new()
        {
            BasisAmount = 1,
            BasisUnit = unit
        };
        Recipe recipe = Recipe.Create(
            $"recipe-category-owner-{Guid.NewGuid():N}",
            "Recipe category test recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            nutrition);
        recipe.AddCategory(inactiveInUse);

        DbContext.RecipeCategories.AddRange(alpha, activeZulu, inactive, inactiveInUse, extraOne, extraTwo);
        DbContext.Units.Add(unit);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage pageOneResponse = await HttpClient.GetAsync(
            $"{RecipeCategoriesGroup.Route}?status=ALL&name={Uri.EscapeDataString(prefix.ToUpperInvariant())}&sortBy=name&sortDirection=DESC&page=1&pageSize=5",
            TestContext.Current.CancellationToken);
        GetRecipeCategoryCatalogResponse pageOne = (await pageOneResponse.Content
            .ReadFromJsonAsync<GetRecipeCategoryCatalogResponse>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.OK, pageOneResponse.StatusCode);
        Assert.True(pageOne.Actions.CanAdd);
        Assert.Equal(6, pageOne.TotalCount);
        Assert.Equal(2, pageOne.TotalPages);
        Assert.Equal(5, pageOne.Categories.Count);
        Assert.Equal([extraTwo.Id.Value, extraOne.Id.Value, inactiveInUse.Id.Value, inactive.Id.Value, activeZulu.Id.Value],
            pageOne.Categories.Select(category => category.Id));
        Assert.Equal("Course", pageOne.Categories[0].Type);
        Assert.Equal(nameof(RecipeCategoryStatus.Inactive), pageOne.Categories[2].Status);
        Assert.True(pageOne.Categories[2].IsInUse);
        Assert.True(pageOne.Categories[2].Actions.CanView);
        Assert.True(pageOne.Categories[2].Actions.CanEdit);
        Assert.True(pageOne.Categories[2].Actions.CanRestore);
        Assert.False(pageOne.Categories[2].Actions.CanPermanentlyDelete);
        Assert.True(pageOne.Categories[4].Actions.CanSoftDelete);

        using HttpResponseMessage pageTwoResponse = await HttpClient.GetAsync(
            $"{RecipeCategoriesGroup.Route}?status=all&name={Uri.EscapeDataString(prefix)}&sortBy=name&sortDirection=DESC&page=2&pageSize=5",
            TestContext.Current.CancellationToken);
        GetRecipeCategoryCatalogResponse pageTwo = (await pageTwoResponse.Content
            .ReadFromJsonAsync<GetRecipeCategoryCatalogResponse>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.OK, pageTwoResponse.StatusCode);
        Assert.Equal(alpha.Id.Value, Assert.Single(pageTwo.Categories).Id);
        Assert.Equal(5, pageTwo.PageSize);
        Assert.Equal(6, pageTwo.TotalCount);

        using HttpResponseMessage activeResponse = await HttpClient.GetAsync(
            $"{RecipeCategoriesGroup.Route}?status=active&name={Uri.EscapeDataString(prefix)}&page=1&pageSize=10&sortBy=name&sortDirection=asc",
            TestContext.Current.CancellationToken);
        GetRecipeCategoryCatalogResponse active = (await activeResponse.Content
            .ReadFromJsonAsync<GetRecipeCategoryCatalogResponse>(TestContext.Current.CancellationToken))!;

        Assert.Equal(4, active.TotalCount);
        Assert.All(active.Categories, category => Assert.Equal(nameof(RecipeCategoryStatus.Active), category.Status));
        Assert.Equal(10, active.PageSize);
    }

    [Fact]
    public async Task Options_AreActiveForAuthenticatedUsers_AndTypesAreAdminOnly()
    {
        string prefix = $"RecipeCategoryOptions-{Guid.NewGuid():N}";
        RecipeCategory active = CreateCategory($"{prefix}-Active", RecipeCategoryType.Events);
        RecipeCategory inactive = CreateCategory(
            $"{prefix}-Inactive",
            RecipeCategoryType.Cuisine,
            RecipeCategoryStatus.Inactive);
        DbContext.RecipeCategories.AddRange(active, inactive);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        UseRegularUser();
        using HttpResponseMessage optionsResponse = await HttpClient.GetAsync(
            RecipeCategoriesGroup.OptionsRoute,
            TestContext.Current.CancellationToken);
        RecipeCategoryOptionDto[] options = (await optionsResponse.Content
            .ReadFromJsonAsync<RecipeCategoryOptionDto[]>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.OK, optionsResponse.StatusCode);
        Assert.Contains(options, option => option.Id == active.Id.Value && option.Type == nameof(RecipeCategoryType.Events));
        Assert.DoesNotContain(options, option => option.Id == inactive.Id.Value);

        using HttpResponseMessage regularTypesResponse = await HttpClient.GetAsync(
            RecipeCategoriesGroup.TypesRoute,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, regularTypesResponse.StatusCode);

        UseAdmin();
        using HttpResponseMessage adminTypesResponse = await HttpClient.GetAsync(
            RecipeCategoriesGroup.TypesRoute,
            TestContext.Current.CancellationToken);
        RecipeCategoryTypeOptionDto[] types = (await adminTypesResponse.Content
            .ReadFromJsonAsync<RecipeCategoryTypeOptionDto[]>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.OK, adminTypesResponse.StatusCode);
        Assert.Equal(
            [
                new RecipeCategoryTypeOptionDto("Events", "Events and occasions"),
                new RecipeCategoryTypeOptionDto("Cuisine", "Cuisine"),
                new RecipeCategoryTypeOptionDto("Course", "Course"),
                new RecipeCategoryTypeOptionDto("MealType", "Meal Type"),
                new RecipeCategoryTypeOptionDto("CookingMethod", "Cooking method")
            ],
            types);
    }

    [Fact]
    public async Task Catalog_RejectsInvalidFiltersAndMissingPage()
    {
        UseAdmin();
        using HttpResponseMessage invalidResponse = await HttpClient.GetAsync(
            $"{RecipeCategoriesGroup.Route}?status=unknown&sortBy=name&sortDirection=sideways&page=0&pageSize=6",
            TestContext.Current.CancellationToken);
        ValidationProblemDetails invalid = (await invalidResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
        Assert.Contains("status", invalid.Errors.Keys);
        Assert.Contains("sortDirection", invalid.Errors.Keys);
        Assert.Contains("page", invalid.Errors.Keys);
        Assert.Contains("pageSize", invalid.Errors.Keys);

        using HttpResponseMessage missingPageResponse = await HttpClient.GetAsync(
            $"{RecipeCategoriesGroup.Route}?status=all&sortBy=name&sortDirection=asc&pageSize=10",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, missingPageResponse.StatusCode);
    }

    private static RecipeCategory CreateCategory(
        string name,
        RecipeCategoryType type,
        RecipeCategoryStatus status = RecipeCategoryStatus.Active)
    {
        RecipeCategory category = RecipeCategory.Create(name, type);
        category.Status = status;
        return category;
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

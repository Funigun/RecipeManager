using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Dishes.ValueObjects;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.MealCategories.Command.CreateMealCategory;
using RecipeManager.Api.Features.MealCategories.Query.GetMealCategories;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.MealCategories;

[Trait("Core.Api", "MealCategories")]
public sealed class MealCategoryCatalogTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task Create_TrimsName_AndRejectsDuplicateAfterSoftDelete()
    {
        UseAdmin();
        string name = UniqueName();
        using HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            MealCategoriesGroup.Route,
            new CreateMealCategoryRequest($"  {name}  "),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        MealCategoryDto category = (await createResponse.Content.ReadFromJsonAsync<MealCategoryDto>(
            TestContext.Current.CancellationToken))!;
        Assert.Equal(name, category.Name);
        Assert.Equal("Active", category.Status);

        using HttpResponseMessage softDeleteResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, softDeleteResponse.StatusCode);

        using HttpResponseMessage duplicateResponse = await HttpClient.PostAsJsonAsync(
            MealCategoriesGroup.Route,
            new CreateMealCategoryRequest(name.ToUpperInvariant()),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);
        ValidationProblemDetails validationProblem = (await duplicateResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            TestContext.Current.CancellationToken))!;
        Assert.Equal(["Meal category name must be unique"], validationProblem.Errors["Name"]);
    }

    [Fact]
    public async Task List_FiltersAndSortsBothStatuses_WithActionFlags()
    {
        UseAdmin();
        string prefix = $"Catalog-{Guid.NewGuid():N}";
        MealCategoryDto zulu = await CreateAsync($"{prefix}-Zulu");
        MealCategoryDto alpha = await CreateAsync($"{prefix}-Alpha");
        using HttpResponseMessage softDeleteResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(zulu.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, softDeleteResponse.StatusCode);

        using HttpResponseMessage ascendingResponse = await HttpClient.GetAsync(
            $"{MealCategoriesGroup.Route}?name={Uri.EscapeDataString(prefix)}",
            TestContext.Current.CancellationToken);
        GetMealCategoriesCollectionResponse ascending = (await ascendingResponse.Content
            .ReadFromJsonAsync<GetMealCategoriesCollectionResponse>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.OK, ascendingResponse.StatusCode);
        Assert.True(ascending.Actions.CanAdd);
        Assert.Equal([alpha.Id, zulu.Id], ascending.Items.Select(item => item.Id));
        Assert.Equal("SoftDeleted", ascending.Items[1].Status);
        Assert.True(ascending.Items[0].Actions.CanView);
        Assert.True(ascending.Items[0].Actions.CanSoftDelete);
        Assert.False(ascending.Items[0].Actions.CanRestore);
        Assert.True(ascending.Items[0].Actions.CanHardDelete);
        Assert.False(ascending.Items[1].Actions.CanSoftDelete);
        Assert.True(ascending.Items[1].Actions.CanRestore);

        using HttpResponseMessage descendingResponse = await HttpClient.GetAsync(
            $"{MealCategoriesGroup.Route}?name={Uri.EscapeDataString(prefix)}&sortDirection=DESC",
            TestContext.Current.CancellationToken);
        GetMealCategoriesCollectionResponse descending = (await descendingResponse.Content
            .ReadFromJsonAsync<GetMealCategoriesCollectionResponse>(TestContext.Current.CancellationToken))!;
        Assert.Equal([zulu.Id, alpha.Id], descending.Items.Select(item => item.Id));

        using HttpResponseMessage invalidSortResponse = await HttpClient.GetAsync(
            $"{MealCategoriesGroup.Route}?sortDirection=sideways",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidSortResponse.StatusCode);

        using HttpResponseMessage invalidSortByResponse = await HttpClient.GetAsync(
            $"{MealCategoriesGroup.Route}?sortBy=unknown",
            TestContext.Current.CancellationToken);
        ValidationProblemDetails invalidSortByProblem = (await invalidSortByResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.BadRequest, invalidSortByResponse.StatusCode);
        Assert.Contains("sortBy", invalidSortByProblem.Errors.Keys);
    }

    [Fact]
    public async Task Dropdown_ReturnsOnlyActiveCategoriesForAuthenticatedUsers()
    {
        UseAdmin();
        MealCategoryDto active = await CreateAsync(UniqueName());
        MealCategoryDto deleted = await CreateAsync(UniqueName());
        using HttpResponseMessage softDeleteResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(deleted.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, softDeleteResponse.StatusCode);

        UseRegularUser();
        using HttpResponseMessage dropdownResponse = await HttpClient.GetAsync(
            MealCategoriesGroup.DropdownRoute,
            TestContext.Current.CancellationToken);
        MealCategoryOptionDto[] options = (await dropdownResponse.Content
            .ReadFromJsonAsync<MealCategoryOptionDto[]>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.OK, dropdownResponse.StatusCode);
        Assert.Contains(options, option => option.Id == active.Id);
        Assert.DoesNotContain(options, option => option.Id == deleted.Id);

        HttpClient.DefaultRequestHeaders.Authorization = null;
        using HttpResponseMessage anonymousResponse = await HttpClient.GetAsync(
            MealCategoriesGroup.DropdownRoute,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
    }

    [Fact]
    public async Task Lifecycle_ReturnsConflictForRepeatedTransitions_AndNotFoundForMissingCategory()
    {
        UseAdmin();
        MealCategoryDto category = await CreateAsync(UniqueName());
        using HttpResponseMessage firstDelete = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, firstDelete.StatusCode);

        using HttpResponseMessage repeatedDelete = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        ProblemDetails deleteConflict = (await repeatedDelete.Content.ReadFromJsonAsync<ProblemDetails>(
            TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.Conflict, repeatedDelete.StatusCode);
        Assert.Equal("Meal category is already soft-deleted.", deleteConflict.Detail);

        using HttpResponseMessage firstRestore = await HttpClient.PostAsync(
            MealCategoriesGroup.Restore(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, firstRestore.StatusCode);

        using HttpResponseMessage repeatedRestore = await HttpClient.PostAsync(
            MealCategoriesGroup.Restore(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        ProblemDetails restoreConflict = (await repeatedRestore.Content.ReadFromJsonAsync<ProblemDetails>(
            TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.Conflict, repeatedRestore.StatusCode);
        Assert.Equal("Meal category is already active.", restoreConflict.Detail);

        Guid missingId = Guid.NewGuid();
        using HttpResponseMessage missingResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.Restore(missingId),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);

        using HttpResponseMessage missingSoftDeleteResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(missingId),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, missingSoftDeleteResponse.StatusCode);

        using HttpResponseMessage missingHardDeleteResponse = await HttpClient.DeleteAsync(
            MealCategoriesGroup.MealCategoryById(missingId),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, missingHardDeleteResponse.StatusCode);
    }

    [Fact]
    public async Task HardDelete_DeletesUnusedCategories_AndConflictsWhenReferenced()
    {
        UseAdmin();
        MealCategoryDto unused = await CreateAsync(UniqueName());
        using HttpResponseMessage softDeleteUnused = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(unused.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, softDeleteUnused.StatusCode);
        using HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            MealCategoriesGroup.MealCategoryById(unused.Id),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        MealCategory category = MealCategory.Create(UniqueName());
        Dish dish = Dish.Create(
            "meal-category-test-owner",
            "Meal category test dish",
            "https://example.com/meal-category-test.png",
            new DishNutrition { Calories = 100, Carbohydrates = 10, Fats = 5, Proteins = 3 });
        MealPlan mealPlan = MealPlan.Create("meal-category-test-owner", new DateOnly(2026, 12, 8));
        mealPlan.AddEntry(dish, category);
        DbContext.MealCategories.Add(category);
        DbContext.Dishes.Add(dish);
        DbContext.MealPlans.Add(mealPlan);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage softDeleteInUse = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(category.Id.Value),
            content: null,
            TestContext.Current.CancellationToken);
        MealCategoryDto softDeletedCategory = (await softDeleteInUse.Content.ReadFromJsonAsync<MealCategoryDto>(
            TestContext.Current.CancellationToken))!;
        Assert.Equal(HttpStatusCode.OK, softDeleteInUse.StatusCode);
        Assert.Equal("SoftDeleted", softDeletedCategory.Status);
        Assert.True(softDeletedCategory.IsInUse);
        using HttpResponseMessage inUseCatalogResponse = await HttpClient.GetAsync(
            $"{MealCategoriesGroup.Route}?name={Uri.EscapeDataString(category.Name)}",
            TestContext.Current.CancellationToken);
        GetMealCategoriesCollectionResponse inUseCatalog = (await inUseCatalogResponse.Content
            .ReadFromJsonAsync<GetMealCategoriesCollectionResponse>(TestContext.Current.CancellationToken))!;
        MealCategoryDto inUseItem = Assert.Single(inUseCatalog.Items);
        Assert.True(inUseItem.IsInUse);
        Assert.False(inUseItem.Actions.CanHardDelete);
        Assert.True(await DbContext.MealPlans
            .SelectMany(plan => plan.Entries)
            .AnyAsync(entry => entry.MealCategory.Id == category.Id, TestContext.Current.CancellationToken));

        using HttpResponseMessage conflictResponse = await HttpClient.DeleteAsync(
            MealCategoriesGroup.MealCategoryById(category.Id.Value),
            TestContext.Current.CancellationToken);
        ProblemDetails conflict = (await conflictResponse.Content.ReadFromJsonAsync<ProblemDetails>(
            TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.Conflict, conflictResponse.StatusCode);
        Assert.Equal("Meal category is in use and cannot be hard-deleted.", conflict.Detail);
        Assert.True(await DbContext.MealCategories.AnyAsync(
            candidate => candidate.Id == category.Id,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AdminEndpoints_RejectRegularUsers()
    {
        HttpClient.DefaultRequestHeaders.Authorization = null;
        using HttpResponseMessage anonymousList = await HttpClient.GetAsync(
            MealCategoriesGroup.Route,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);

        UseAdmin();
        MealCategoryDto category = await CreateAsync(UniqueName());

        UseRegularUser();
        using HttpResponseMessage listResponse = await HttpClient.GetAsync(
            MealCategoriesGroup.Route,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, listResponse.StatusCode);

        using HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            MealCategoriesGroup.Route,
            new CreateMealCategoryRequest(UniqueName()),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, createResponse.StatusCode);

        using HttpResponseMessage deleteResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.SoftDelete(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);

        using HttpResponseMessage restoreResponse = await HttpClient.PostAsync(
            MealCategoriesGroup.Restore(category.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, restoreResponse.StatusCode);

        using HttpResponseMessage hardDeleteResponse = await HttpClient.DeleteAsync(
            MealCategoriesGroup.MealCategoryById(category.Id),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, hardDeleteResponse.StatusCode);
    }

    private async Task<MealCategoryDto> CreateAsync(string name)
    {
        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            MealCategoriesGroup.Route,
            new CreateMealCategoryRequest(name),
            TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<MealCategoryDto>(
            TestContext.Current.CancellationToken))!;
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

    private static string UniqueName() => $"MealCategory-{Guid.NewGuid():N}";
}

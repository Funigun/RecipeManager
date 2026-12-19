using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.ValueObjects;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Features.GlobalIngredients;
using RecipeManager.Api.Features.GlobalIngredients.Query.GetGlobalIngredientCatalog;
using RecipeManager.Api.Features.Ingredients;
using RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategoriesOptions;
using RecipeManager.Api.Features.ShoppingListCategories;
using RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategoriesOptions;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.GlobalIngredients;

[Trait("Core.Api", "GlobalIngredients")]
public sealed class GetGlobalIngredientCatalogTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task Catalog_IsAdminOnly_AndUsesTheDocumentedDefaults()
    {
        string prefix = UniqueName("CatalogDefaults");
        GlobalIngredient active = await CreateIngredientAsync($"{prefix}-Active");
        GlobalIngredient archived = await CreateIngredientAsync($"{prefix}-Archived", IngredientStatus.Archived);

        using HttpResponseMessage anonymousResponse = await HttpClient.GetAsync(
            $"{GlobalIngredientsGroup.Route}?name={Uri.EscapeDataString(prefix)}",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);

        UseRegularUser();
        using HttpResponseMessage forbiddenResponse = await HttpClient.GetAsync(
            $"{GlobalIngredientsGroup.Route}?status=invalid",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResponse.StatusCode);

        UseAdmin();
        using HttpResponseMessage defaultResponse = await HttpClient.GetAsync(
            $"{GlobalIngredientsGroup.Route}?name={Uri.EscapeDataString(prefix)}",
            TestContext.Current.CancellationToken);
        GetGlobalIngredientCatalogResponse defaultResult = await ReadCatalogAsync(defaultResponse);

        Assert.Equal(HttpStatusCode.OK, defaultResponse.StatusCode);
        Assert.True(defaultResult.Actions.CanAdd);
        Assert.Equal(1, defaultResult.Page);
        Assert.Equal(10, defaultResult.PageSize);
        Assert.Equal(1, defaultResult.TotalCount);
        Assert.Equal(active.Id.Value, Assert.Single(defaultResult.Ingredients).IngredientId);
        Assert.Equal(nameof(IngredientStatus.Active), Assert.Single(defaultResult.Ingredients).Status);

        GetGlobalIngredientCatalogResponse all = await GetCatalogAsync($"name={Uri.EscapeDataString(prefix)}&status=ALL");
        Assert.Equal(2, all.TotalCount);

        GetGlobalIngredientCatalogResponse archivedResult = await GetCatalogAsync(
            $"name={Uri.EscapeDataString(prefix)}&status=archived");
        GlobalIngredientCatalogItemDto archivedRow = Assert.Single(archivedResult.Ingredients);
        Assert.Equal(archived.Id.Value, archivedRow.IngredientId);
        Assert.False(archivedRow.Actions.CanEdit);
        Assert.False(archivedRow.Actions.CanArchive);

        using HttpResponseMessage invalidResponse = await HttpClient.GetAsync(
            $"{GlobalIngredientsGroup.Route}?status=unknown&sortBy=unit&page=0&pageSize=6&sortDirection=down",
            TestContext.Current.CancellationToken);
        ValidationProblemDetails? problem = await invalidResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
        Assert.NotNull(problem);
        Assert.Equal("Validation failed", problem.Title);
        Assert.Contains("status", problem.Errors.Keys);
        Assert.Contains("sortBy", problem.Errors.Keys);
        Assert.Contains("sortDirection", problem.Errors.Keys);
        Assert.Contains("page", problem.Errors.Keys);
        Assert.Contains("pageSize", problem.Errors.Keys);

        using HttpResponseMessage invalidGuidResponse = await HttpClient.GetAsync(
            $"{GlobalIngredientsGroup.Route}?shoppingListCategoryIds=not-a-guid",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, invalidGuidResponse.StatusCode);
    }

    [Fact]
    public async Task CategoryOptions_ReturnActiveAndInactiveCategoriesWithoutPagination()
    {
        UseAdmin();
        IngredientCategory activeClassification = IngredientCategory.Create(UniqueName("ActiveClassification"));
        IngredientCategory inactiveClassification = IngredientCategory.Create(UniqueName("InactiveClassification"));
        inactiveClassification.Deactivate();
        DbContext.IngredientCategories.AddRange(activeClassification, inactiveClassification);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        ShoppingListCategory activeShoppingList = await CreateShoppingListCategoryAsync(
            UniqueName("ActiveShoppingList"));
        ShoppingListCategory inactiveShoppingList = await CreateShoppingListCategoryAsync(
            UniqueName("InactiveShoppingList"));
        inactiveShoppingList.SoftDelete();
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage classificationResponse = await HttpClient.GetAsync(
            IngredientsGroup.OptionsRoute,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, classificationResponse.StatusCode);
        IngredientCategoryOptionDto[]? classificationOptions =
            await classificationResponse.Content.ReadFromJsonAsync<IngredientCategoryOptionDto[]>(
                JsonOptions,
                TestContext.Current.CancellationToken);
        Assert.NotNull(classificationOptions);
        Assert.Contains(classificationOptions, option =>
            option.Id == activeClassification.Id.Value && option.Status == nameof(IngredientCategoryStatus.Active));
        Assert.Contains(classificationOptions, option =>
            option.Id == inactiveClassification.Id.Value && option.Status == nameof(IngredientCategoryStatus.Inactive));

        using HttpResponseMessage shoppingListResponse = await HttpClient.GetAsync(
            ShoppingListCategoriesGroup.AllOptionsRoute,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, shoppingListResponse.StatusCode);
        ShoppingListCategoryOptionDto[]? shoppingListOptions =
            await shoppingListResponse.Content.ReadFromJsonAsync<ShoppingListCategoryOptionDto[]>(
                JsonOptions,
                TestContext.Current.CancellationToken);
        Assert.NotNull(shoppingListOptions);
        Assert.Contains(shoppingListOptions, option =>
            option.Id == activeShoppingList.Id.Value && option.Status == nameof(ShoppingListCategoryStatus.Active));
        Assert.Contains(shoppingListOptions, option =>
            option.Id == inactiveShoppingList.Id.Value && option.Status == nameof(ShoppingListCategoryStatus.Inactive));
    }

    [Fact]
    public async Task Catalog_CombinesNameAndCategoryFilters_IncludingInactiveClassificationAssignments()
    {
        UseAdmin();
        string prefix = UniqueName("CatalogFilters");
        ShoppingListCategory produce = await CreateShoppingListCategoryAsync(UniqueName("Produce"));
        ShoppingListCategory pantry = await CreateShoppingListCategoryAsync(UniqueName("Pantry"));
        IngredientCategory vegetables = IngredientCategory.Create(UniqueName("Vegetables"));
        IngredientCategory legacy = IngredientCategory.Create(UniqueName("Legacy"));
        DbContext.IngredientCategories.AddRange(vegetables, legacy);

        GlobalIngredient target = CreateIngredient($"{prefix}-Tomato", shoppingListCategory: produce);
        GlobalIngredient secondCategoryMatch = CreateIngredient($"{prefix}-Onion", shoppingListCategory: pantry);
        GlobalIngredient otherClassification = CreateIngredient($"{prefix}-Potato", shoppingListCategory: produce);
        GlobalIngredient wrongShoppingList = CreateIngredient($"{prefix}-Apple", shoppingListCategory: pantry);
        target.AddCategory(vegetables);
        secondCategoryMatch.AddCategory(legacy);
        otherClassification.AddCategory(vegetables);
        wrongShoppingList.AddCategory(legacy);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        legacy.Deactivate();
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        string query = $"name={Uri.EscapeDataString(prefix.ToUpperInvariant())}"
            + $"&shoppingListCategoryIds={produce.Id.Value}"
            + $"&shoppingListCategoryIds={pantry.Id.Value}"
            + $"&classificationCategoryIds={legacy.Id.Value}"
            + $"&classificationCategoryIds={vegetables.Id.Value}";
        GetGlobalIngredientCatalogResponse response = await GetCatalogAsync(query);

        Assert.Equal(3, response.TotalCount);
        Assert.Equal(
            new[] { target.Id.Value, secondCategoryMatch.Id.Value, otherClassification.Id.Value }.Order(),
            response.Ingredients.Select(item => item.IngredientId).Order());
        Assert.Equal(
            IngredientCategoryStatus.Inactive,
            (await DbContext.IngredientCategories.SingleAsync(
                category => category.Id == legacy.Id,
                TestContext.Current.CancellationToken)).Status);

        GetGlobalIngredientCatalogResponse singleFilter = await GetCatalogAsync(
            $"name={Uri.EscapeDataString(prefix)}&classificationCategoryIds={legacy.Id.Value}");
        Assert.Contains(singleFilter.Ingredients, item => item.IngredientId == secondCategoryMatch.Id.Value);
        Assert.DoesNotContain(singleFilter.Ingredients, item => item.IngredientId == wrongShoppingList.Id.Value);
    }

    [Fact]
    public async Task Catalog_SortsByEverySupportedFieldAndDirection_WithStableTieOrdering()
    {
        UseAdmin();
        string prefix = UniqueName("CatalogSort");
        Unit zuluUnit = Unit.Create(UniqueName("ZuluUnit"), null, "Zulu", null, UnitGroup.Weight, false, 1);
        Unit alphaUnit = Unit.Create(UniqueName("AlphaUnit"), null, "Alpha", null, UnitGroup.Weight, false, 1);
        ShoppingListCategory zuluCategory = await CreateShoppingListCategoryAsync(UniqueName("ZuluCategory"));
        ShoppingListCategory alphaCategory = await CreateShoppingListCategoryAsync(UniqueName("AlphaCategory"));
        DbContext.Units.AddRange(zuluUnit, alphaUnit);
        GlobalIngredient zulu = CreateIngredient($"{prefix}-Bravo", IngredientStatus.Active, zuluCategory, zuluUnit);
        GlobalIngredient alpha = CreateIngredient($"{prefix}-Alpha", IngredientStatus.Active, zuluCategory, zuluUnit);
        GlobalIngredient archived = CreateIngredient($"{prefix}-Charlie", IngredientStatus.Archived, alphaCategory, alphaUnit);
        GlobalIngredient anotherAlpha = CreateIngredient($"{prefix}-Alpha", IngredientStatus.Active, alphaCategory, alphaUnit);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        Guid[] alphaIds = await DatabaseIdOrder(alpha, anotherAlpha);
        Guid[] alphaUnitIds = await DatabaseIdOrder(archived, anotherAlpha);
        Guid[] zuluUnitIds = await DatabaseIdOrder(zulu, alpha);
        Guid[] alphaCategoryIds = await DatabaseIdOrder(archived, anotherAlpha);
        Guid[] zuluCategoryIds = await DatabaseIdOrder(zulu, alpha);

        async Task<Guid[]> SortedIds(string field, string direction)
        {
            GetGlobalIngredientCatalogResponse response = await GetCatalogAsync(
                $"status=all&name={Uri.EscapeDataString(prefix)}&sortBy={field}&sortDirection={direction}");
            return response.Ingredients.Select(item => item.IngredientId).ToArray();
        }

        Guid[] ascendingByName = [.. alphaIds, zulu.Id.Value, archived.Id.Value];
        Guid[] descendingByName = [archived.Id.Value, zulu.Id.Value, .. alphaIds];
        Guid[] ascendingByUnit = [.. alphaUnitIds, .. zuluUnitIds];
        Guid[] descendingByUnit = [.. zuluUnitIds, .. alphaUnitIds];
        Guid[] ascendingByCategory = [.. alphaCategoryIds, .. zuluCategoryIds];
        Guid[] descendingByCategory = [.. zuluCategoryIds, .. alphaCategoryIds];
        Guid[] ascendingByStatus = [.. alphaIds, zulu.Id.Value, archived.Id.Value];

        Assert.Equal(ascendingByName, await SortedIds("name", "asc"));
        Assert.Equal(descendingByName, await SortedIds("name", "desc"));
        Assert.Equal(ascendingByUnit, await SortedIds("primaryUnit", "asc"));
        Assert.Equal(descendingByUnit, await SortedIds("primaryUnit", "desc"));
        Assert.Equal(ascendingByCategory, await SortedIds("shoppingListCategory", "asc"));
        Assert.Equal(descendingByCategory, await SortedIds("shoppingListCategory", "desc"));
        Assert.Equal(ascendingByStatus, await SortedIds("status", "asc"));
        Assert.Equal(
            await DatabaseIdOrder(archived, alpha, anotherAlpha, zulu),
            await SortedIds("status", "desc"));
    }

    [Fact]
    public async Task Catalog_PagesAndReportsRecipeReferenceAndActionState()
    {
        UseAdmin();
        string prefix = UniqueName("CatalogPages");
        List<GlobalIngredient> ingredients = [];
        for (int index = 0; index < 26; index++)
        {
            ingredients.Add(CreateIngredient($"{prefix}-{index:D2}"));
        }

        GlobalIngredient referenced = ingredients[0];
        GlobalIngredient archivedUnreferenced = CreateIngredient(
            $"{prefix}-Archived",
            IngredientStatus.Archived);

        Unit unit = await DbContext.Units.SingleAsync(
            candidate => candidate.Name == "Gram",
            TestContext.Current.CancellationToken);
        RecipeNutrition nutrition = new() { BasisAmount = 1, BasisUnit = unit };
        Recipe recipe = Recipe.Create(
            $"catalog-owner-{Guid.NewGuid():N}",
            $"{prefix}-Recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            nutrition);
        recipe.AddIngredient(RecipeIngredient.ForGlobal(referenced, unit, 1));
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        foreach (int pageSize in new[] { 5, 10, 25, 50 })
        {
            GetGlobalIngredientCatalogResponse page = await GetCatalogAsync(
                $"status=all&name={Uri.EscapeDataString(prefix)}&pageSize={pageSize}&page=2");
            Assert.Equal(pageSize, page.PageSize);
            Assert.Equal(27, page.TotalCount);
            Assert.Equal(2, page.TotalPages);
            Assert.Equal(2, page.Page);
            Assert.Equal(Math.Min(pageSize, Math.Max(27 - pageSize, 0)), page.Ingredients.Count);
        }

        GetGlobalIngredientCatalogResponse result = await GetCatalogAsync(
            $"status=all&name={Uri.EscapeDataString(prefix)}&pageSize=50");
        Assert.Equal(27, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(27, result.Ingredients.Count);
        GlobalIngredientCatalogItemDto referencedRow = result.Ingredients.Single(
            item => item.IngredientId == referenced.Id.Value);
        Assert.True(referencedRow.IsReferencedByRecipe);
        Assert.False(referencedRow.Actions.CanPermanentlyDelete);
        Assert.True(referencedRow.Actions.CanEdit);
        Assert.True(referencedRow.Actions.CanArchive);

        GlobalIngredientCatalogItemDto unreferencedRow = result.Ingredients.Single(
            item => item.IngredientId == ingredients[1].Id.Value);
        Assert.False(unreferencedRow.IsReferencedByRecipe);
        Assert.True(unreferencedRow.Actions.CanPermanentlyDelete);
        Assert.Equal(archivedUnreferenced.Id.Value, result.Ingredients.Single(
            item => item.IngredientId == archivedUnreferenced.Id.Value).IngredientId);
        Assert.True(result.Ingredients.Single(
            item => item.IngredientId == archivedUnreferenced.Id.Value).Actions.CanPermanentlyDelete);

        GetGlobalIngredientCatalogResponse empty = await GetCatalogAsync(
            $"name={Uri.EscapeDataString(UniqueName("NoMatch"))}");
        Assert.Empty(empty.Ingredients);
        Assert.Equal(0, empty.TotalCount);
        Assert.Equal(0, empty.TotalPages);
    }

    private static string UniqueName(string prefix) => $"{prefix}-{Guid.CreateVersion7():N}";

    private GlobalIngredient CreateIngredient(
        string name,
        IngredientStatus status = IngredientStatus.Active,
        ShoppingListCategory? shoppingListCategory = null,
        Unit? primaryUnit = null)
    {
        shoppingListCategory ??= DbContext.ShoppingListCategories.First();
        primaryUnit ??= DbContext.Units.First(unit => unit.Name == "Gram");
        GlobalIngredient ingredient = GlobalIngredient.Create(name, primaryUnit, shoppingListCategory);
        ingredient.Status = status;
        DbContext.GlobalIngredients.Add(ingredient);
        return ingredient;
    }

    private async Task<GlobalIngredient> CreateIngredientAsync(
        string name,
        IngredientStatus status = IngredientStatus.Active)
    {
        GlobalIngredient ingredient = CreateIngredient(name, status);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        return ingredient;
    }

    private async Task<ShoppingListCategory> CreateShoppingListCategoryAsync(string name)
    {
        int position = Random.Shared.Next(1_000_000, 2_000_000);
        ShoppingListCategory category = ShoppingListCategory.Create(name, position);
        DbContext.ShoppingListCategories.Add(category);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        return category;
    }

    private async Task<Guid[]> DatabaseIdOrder(params GlobalIngredient[] ingredients)
    {
        GlobalIngredientId[] ids = ingredients.Select(ingredient => ingredient.Id).ToArray();
        return await DbContext.GlobalIngredients.AsNoTracking()
            .Where(ingredient => ids.Contains(ingredient.Id))
            .OrderBy(ingredient => ingredient.Id)
            .Select(ingredient => ingredient.Id.Value)
            .ToArrayAsync(TestContext.Current.CancellationToken);
    }

    private async Task<GetGlobalIngredientCatalogResponse> GetCatalogAsync(string query)
    {
        using HttpResponseMessage response = await HttpClient.GetAsync(
            $"{GlobalIngredientsGroup.Route}?{query}",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await ReadCatalogAsync(response);
    }

    private async Task<GetGlobalIngredientCatalogResponse> ReadCatalogAsync(HttpResponseMessage response)
    {
        GetGlobalIngredientCatalogResponse? catalog = await response.Content.ReadFromJsonAsync<GetGlobalIngredientCatalogResponse>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(catalog);
        return catalog;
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

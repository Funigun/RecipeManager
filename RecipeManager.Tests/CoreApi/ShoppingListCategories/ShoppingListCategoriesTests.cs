using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.ShoppingListCategories;
using RecipeManager.Api.Features.ShoppingListCategories.Command.CreateShoppingListCategory;
using RecipeManager.Api.Features.ShoppingListCategories.Command.ReorderShoppingListCategories;
using RecipeManager.Api.Features.ShoppingListCategories.Query.GetActiveShoppingListCategoryOptions;
using RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategories;
using RecipeManager.Api.Persistance;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.ShoppingListCategories;

[Trait("Core.Api", "ShoppingListCategories")]
public sealed class ShoppingListCategoriesTests : BaseIntegrationTest
{
    private static string UniqueName(string prefix) => $"{prefix}-{Guid.CreateVersion7():N}";

    private static StringContent JsonContent(object payload)
    {
        return new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
    }

    public ShoppingListCategoriesTests(WebApiFactory webApiFactory) : base(webApiFactory)
    {
    }

    [Fact]
    public async Task Catalog_IsAdminOnly_AndOptionsExcludeInactiveCategories()
    {
        SetUser();
        HttpResponseMessage catalogResponse = await HttpClient.GetAsync(
            ShoppingListCategoriesGroup.Route,
            TestContext.Current.CancellationToken);
        HttpResponseMessage optionsResponse = await HttpClient.GetAsync(
            ShoppingListCategoriesGroup.OptionsRoute,
            TestContext.Current.CancellationToken);
        HttpResponseMessage mutationResponse = await PostJsonAsync(
            ShoppingListCategoriesGroup.Route,
            new CreateShoppingListCategoryRequest(UniqueName("Forbidden")));

        Assert.Equal(HttpStatusCode.Forbidden, catalogResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, optionsResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, mutationResponse.StatusCode);

        SetAdmin();
        CreateShoppingListCategoryResponse category = await CreateCategoryAsync(UniqueName("Options"));
        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.CategoryById(category.Id),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        SetUser();
        List<ShoppingListCategoryOptionDto>? options = await HttpClient.GetFromJsonAsync<List<ShoppingListCategoryOptionDto>>(
            ShoppingListCategoriesGroup.OptionsRoute,
            JsonOptions,
            TestContext.Current.CancellationToken);

        Assert.NotNull(options);
        Assert.DoesNotContain(options, option => option.Id == category.Id);
    }

    [Fact]
    public async Task Catalog_RejectsInvalidStatusFilter()
    {
        SetAdmin();
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"{ShoppingListCategoriesGroup.Route}?status=invalid",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Contains("Status", problem.Errors.Keys);
    }

    [Fact]
    public async Task Create_RejectsCaseInsensitiveDuplicateAcrossInactiveCategories()
    {
        SetAdmin();
        string name = UniqueName("Duplicate");
        CreateShoppingListCategoryResponse inactiveCategory = await CreateCategoryAsync(name);
        HttpResponseMessage softDeleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.CategoryById(inactiveCategory.Id),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, softDeleteResponse.StatusCode);

        HttpResponseMessage duplicateResponse = await PostJsonAsync(
            ShoppingListCategoriesGroup.Route,
            new CreateShoppingListCategoryRequest(name.ToUpperInvariant()));

        Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);
        ValidationProblemDetails? problem = await duplicateResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Contains("Name", problem.Errors.Keys);

        CreateShoppingListCategoryResponse nextActive = await CreateCategoryAsync(UniqueName("Next"));
        GetShoppingListCategoriesResponse? catalog = await HttpClient.GetFromJsonAsync<GetShoppingListCategoriesResponse>(
            ShoppingListCategoriesGroup.Route,
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(catalog);
        GetShoppingListCategoryDto? inactive = catalog.Categories.SingleOrDefault(category => category.Id == inactiveCategory.Id);
        GetShoppingListCategoryDto? active = catalog.Categories.SingleOrDefault(category => category.Id == nextActive.Id);
        Assert.NotNull(inactive);
        Assert.NotNull(active);
        Assert.True(active.Position < inactive.Position);
    }

    [Fact]
    public async Task Create_RejectsBlankAndOverlongNames()
    {
        SetAdmin();
        foreach (string name in new[] { "   ", new string('x', 101) })
        {
            HttpResponseMessage response = await PostJsonAsync(
                ShoppingListCategoriesGroup.Route,
                new CreateShoppingListCategoryRequest(name));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            ValidationProblemDetails? problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
                TestContext.Current.CancellationToken);
            Assert.NotNull(problem);
            Assert.Contains("Name", problem.Errors.Keys);
        }
    }

    [Fact]
    public async Task Reorder_SoftDeleteRestoreAndPermanentDelete_KeepCatalogOrderValid()
    {
        SetAdmin();
        CreateShoppingListCategoryResponse first = await CreateCategoryAsync(UniqueName("First"));
        CreateShoppingListCategoryResponse second = await CreateCategoryAsync(UniqueName("Second"));
        HttpResponseMessage reorderResponse = await PutJsonAsync(
            ShoppingListCategoriesGroup.ReorderRoute,
            new ReorderShoppingListCategoriesRequest(second.Id, 0));
        Assert.Equal(HttpStatusCode.OK, reorderResponse.StatusCode);

        List<ReorderShoppingListCategoryResponse>? reordered = await reorderResponse.Content.ReadFromJsonAsync<List<ReorderShoppingListCategoryResponse>>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(reordered);
        Assert.Equal(0, reordered.Single(category => category.Id == second.Id).Position);

        HttpResponseMessage softDeleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.CategoryById(second.Id),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, softDeleteResponse.StatusCode);

        HttpResponseMessage restoreResponse = await HttpClient.PostAsync(
            ShoppingListCategoriesGroup.RestoreById(second.Id),
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, restoreResponse.StatusCode);

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.CategoryById(first.Id),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        HttpResponseMessage permanentDeleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.PermanentlyDeleteById(first.Id),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, permanentDeleteResponse.StatusCode);
        Assert.False(await DbContext.ShoppingListCategories.AnyAsync(
            category => category.Id == new ShoppingListCategoryId(first.Id),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PermanentDelete_IsBlockedByGlobalAndPrivateIngredientAssignments()
    {
        SetAdmin();
        CreateShoppingListCategoryResponse globalCategoryDto = await CreateCategoryAsync(UniqueName("Global"));
        CreateShoppingListCategoryResponse privateCategoryDto = await CreateCategoryAsync(UniqueName("Private"));
        await SoftDeleteCategoryAsync(globalCategoryDto.Id);
        await SoftDeleteCategoryAsync(privateCategoryDto.Id);

        ShoppingListCategory globalCategory = await DbContext.ShoppingListCategories.SingleAsync(
            category => category.Id == new ShoppingListCategoryId(globalCategoryDto.Id),
            TestContext.Current.CancellationToken);
        ShoppingListCategory privateCategory = await DbContext.ShoppingListCategories.SingleAsync(
            category => category.Id == new ShoppingListCategoryId(privateCategoryDto.Id),
            TestContext.Current.CancellationToken);
        RecipeManager.Api.Domain.Units.Unit primaryUnit = await DbContext.Units.SingleAsync(
            unit => unit.Name == "Gram",
            TestContext.Current.CancellationToken);
        GlobalIngredient globalIngredient = GlobalIngredient.Create(
            UniqueName("GlobalIngredient"),
            primaryUnit,
            globalCategory);
        PrivateIngredient privateIngredient = PrivateIngredient.Create(
            "shopping-category-test-user",
            UniqueName("PrivateIngredient"),
            primaryUnit,
            privateCategory);
        DbContext.GlobalIngredients.Add(globalIngredient);
        DbContext.PrivateIngredients.Add(privateIngredient);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        HttpResponseMessage globalDeleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.PermanentlyDeleteById(globalCategoryDto.Id),
            TestContext.Current.CancellationToken);
        HttpResponseMessage privateDeleteResponse = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.PermanentlyDeleteById(privateCategoryDto.Id),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, globalDeleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, privateDeleteResponse.StatusCode);
        ValidationProblemDetails? globalProblem = await globalDeleteResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            TestContext.Current.CancellationToken);
        ValidationProblemDetails? privateProblem = await privateDeleteResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(globalProblem);
        Assert.NotNull(privateProblem);
        Assert.Contains("CategoryId", globalProblem.Errors.Keys);
        Assert.Contains("CategoryId", privateProblem.Errors.Keys);

        GetShoppingListCategoriesResponse? inactiveCatalog = await HttpClient.GetFromJsonAsync<GetShoppingListCategoriesResponse>(
            $"{ShoppingListCategoriesGroup.Route}?status=Inactive",
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(inactiveCatalog);
        Assert.False(inactiveCatalog.Categories.Single(category => category.Id == globalCategoryDto.Id).Actions.CanPermanentlyDelete);
        Assert.False(inactiveCatalog.Categories.Single(category => category.Id == privateCategoryDto.Id).Actions.CanPermanentlyDelete);
    }

    private async Task<CreateShoppingListCategoryResponse> CreateCategoryAsync(string name)
    {
        HttpResponseMessage response = await PostJsonAsync(
            ShoppingListCategoriesGroup.Route,
            new CreateShoppingListCategoryRequest(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        CreateShoppingListCategoryResponse? category = await response.Content.ReadFromJsonAsync<CreateShoppingListCategoryResponse>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(category);
        return category;
    }

    private async Task SoftDeleteCategoryAsync(Guid categoryId)
    {
        HttpResponseMessage response = await HttpClient.DeleteAsync(
            ShoppingListCategoriesGroup.CategoryById(categoryId),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private async Task<HttpResponseMessage> PostJsonAsync(string route, object payload)
    {
        using StringContent content = JsonContent(payload);
        return await HttpClient.PostAsync(route, content, TestContext.Current.CancellationToken);
    }

    private async Task<HttpResponseMessage> PutJsonAsync(string route, object payload)
    {
        using StringContent content = JsonContent(payload);
        return await HttpClient.PutAsync(route, content, TestContext.Current.CancellationToken);
    }

    private void SetAdmin()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
    }

    private void SetUser()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));
    }
}

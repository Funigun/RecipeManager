using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Ingredients;
using RecipeManager.Api.Features.Ingredients.Command.CreateIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Command.RenameIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Command.RestoreIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.IngredientCategories;

[Trait("Core.Api", "IngredientCategories")]
public sealed class IngredientCategoryLifecycleTests : BaseIntegrationTest
{
    public IngredientCategoryLifecycleTests(WebApiFactory apiFactory) : base(apiFactory)
    {
    }

    [Fact]
    public async Task Admin_Can_Create_Rename_SoftDelete_Restore_And_HardDelete_Category()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
        string suffix = Guid.CreateVersion7().ToString("N");
        string initialName = $"Catalog-{suffix}";
        string renamedName = $"Renamed-{suffix}";

        using HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            IngredientsGroup.Route,
            new CreateIngredientCategoryRequest($"  {initialName}  "),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        CreateIngredientCategoryResponse? created = await createResponse.Content.ReadFromJsonAsync<CreateIngredientCategoryResponse>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal(IngredientsGroup.CategoryById(created.CategoryId), createResponse.Headers.Location?.OriginalString);
        Assert.Equal(initialName, created.Name);
        Assert.Equal("Active", created.Status);
        Assert.True(created.Actions.CanDelete);
        Assert.False(created.Actions.CanHardDelete);

        string listUrl = $"{IngredientsGroup.Route}?name={Uri.EscapeDataString(suffix)}&status=active&page=1&pageSize=5&sortBy=name&sortDirection=asc";
        GetIngredientCategoriesResponse? listed = await HttpClient.GetFromJsonAsync<GetIngredientCategoriesResponse>(
            listUrl,
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(listed);
        Assert.Equal(1, listed.TotalCount);
        Assert.Equal(created.CategoryId, Assert.Single(listed.Categories).CategoryId);
        Assert.True(listed.Actions.CanAdd);

        using HttpResponseMessage duplicateResponse = await HttpClient.PostAsJsonAsync(
            IngredientsGroup.Route,
            new CreateIngredientCategoryRequest(initialName.ToUpperInvariant()),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);

        using HttpResponseMessage renameResponse = await HttpClient.PutAsJsonAsync(
            IngredientsGroup.CategoryById(created.CategoryId),
            new RenameIngredientCategoryRequest($" {renamedName} "),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, renameResponse.StatusCode);

        using HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            IngredientsGroup.CategoryById(created.CategoryId),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        GetIngredientCategoriesResponse? inactiveList = await HttpClient.GetFromJsonAsync<GetIngredientCategoriesResponse>(
            $"{IngredientsGroup.Route}?name={Uri.EscapeDataString(suffix)}&status=inactive&page=1&pageSize=5&sortBy=name&sortDirection=asc",
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(inactiveList);
        IngredientCategoryItemDto inactive = Assert.Single(inactiveList.Categories);
        Assert.Equal("Inactive", inactive.Status);
        Assert.True(inactive.Actions.CanRestore);
        Assert.True(inactive.Actions.CanHardDelete);

        using HttpResponseMessage restoreResponse = await HttpClient.PostAsync(
            $"{IngredientsGroup.CategoryById(created.CategoryId)}/restore",
            content: null,
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, restoreResponse.StatusCode);
        RestoreIngredientCategoryResponse? restored = await restoreResponse.Content.ReadFromJsonAsync<RestoreIngredientCategoryResponse>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(restored);
        Assert.Equal(renamedName, restored.Name);
        Assert.Equal("Active", restored.Status);

        using HttpResponseMessage secondDeleteResponse = await HttpClient.DeleteAsync(
            IngredientsGroup.CategoryById(created.CategoryId),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, secondDeleteResponse.StatusCode);

        using HttpResponseMessage hardDeleteResponse = await HttpClient.DeleteAsync(
            $"{IngredientsGroup.CategoryById(created.CategoryId)}/permanent",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, hardDeleteResponse.StatusCode);
    }

    [Fact]
    public async Task NonAdmin_Can_List_But_Cannot_Create_Categories()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));

        using HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            IngredientsGroup.Route,
            new CreateIngredientCategoryRequest($"Denied-{Guid.CreateVersion7():N}"),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, createResponse.StatusCode);

        using HttpResponseMessage listResponse = await HttpClient.GetAsync(
            $"{IngredientsGroup.Route}?status=all&page=1&pageSize=5&sortBy=name&sortDirection=asc",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        GetIngredientCategoriesResponse? listed = await listResponse.Content.ReadFromJsonAsync<GetIngredientCategoriesResponse>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(listed);
        Assert.False(listed.Actions.CanAdd);
        Assert.All(listed.Categories, category =>
        {
            Assert.True(category.Actions.CanView);
            Assert.False(category.Actions.CanEdit);
            Assert.False(category.Actions.CanDelete);
            Assert.False(category.Actions.CanRestore);
            Assert.False(category.Actions.CanHardDelete);
        });
    }

    [Fact]
    public async Task Empty_Name_Returns_Contract_Validation_Error()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            IngredientsGroup.Route,
            new CreateIngredientCategoryRequest("  "),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Enter a category name.", content, StringComparison.Ordinal);
        Assert.Contains("\"Name\"", content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HardDelete_Is_Blocked_By_Global_And_Private_Ingredient_Assignments()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
        string suffix = Guid.CreateVersion7().ToString("N");

        using HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync(
            IngredientsGroup.Route,
            new CreateIngredientCategoryRequest($"Assigned-{suffix}"),
            TestContext.Current.CancellationToken);
        createResponse.EnsureSuccessStatusCode();
        IngredientCategoryItemDto? created = await createResponse.Content.ReadFromJsonAsync<IngredientCategoryItemDto>(
            JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(created);

        RecipeManager.Api.Domain.Units.Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        IngredientCategory category = await DbContext.IngredientCategories.FirstAsync(
            candidate => candidate.Id == new IngredientCategoryId(created.CategoryId),
            TestContext.Current.CancellationToken);
        ShoppingListCategory shoppingListCategory = await DbContext.ShoppingListCategories.SingleAsync(
            shoppingCategory => shoppingCategory.Name == "Test Shopping List Category",
            TestContext.Current.CancellationToken);
        GlobalIngredient globalIngredient = GlobalIngredient.Create(
            $"Global-{suffix}",
            unit,
            shoppingListCategory);
        globalIngredient.AddCategory(category);
        PrivateIngredient privateIngredient = PrivateIngredient.Create(
            "category-test-owner",
            $"Private-{suffix}",
            unit,
            shoppingListCategory);
        privateIngredient.AddCategory(category);
        DbContext.GlobalIngredients.Add(globalIngredient);
        DbContext.PrivateIngredients.Add(privateIngredient);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage softDeleteResponse = await HttpClient.DeleteAsync(
            IngredientsGroup.CategoryById(created.CategoryId),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, softDeleteResponse.StatusCode);

        DbContext.ChangeTracker.Clear();
        GlobalIngredient persistedGlobal = await DbContext.GlobalIngredients
            .Include(ingredient => ingredient.Categories)
            .SingleAsync(ingredient => ingredient.Name == $"Global-{suffix}", TestContext.Current.CancellationToken);
        PrivateIngredient persistedPrivate = await DbContext.PrivateIngredients
            .Include(ingredient => ingredient.Categories)
            .SingleAsync(ingredient => ingredient.Name == $"Private-{suffix}", TestContext.Current.CancellationToken);
        Assert.Equal(IngredientCategoryStatus.Inactive, Assert.Single(persistedGlobal.Categories).Status);
        Assert.Equal(IngredientCategoryStatus.Inactive, Assert.Single(persistedPrivate.Categories).Status);

        using HttpResponseMessage blockedWithBothResponse = await HttpClient.DeleteAsync(
            $"{IngredientsGroup.CategoryById(created.CategoryId)}/permanent",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, blockedWithBothResponse.StatusCode);

        DbContext.GlobalIngredients.Remove(persistedGlobal);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        using HttpResponseMessage blockedWithPrivateResponse = await HttpClient.DeleteAsync(
            $"{IngredientsGroup.CategoryById(created.CategoryId)}/permanent",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, blockedWithPrivateResponse.StatusCode);

        DbContext.PrivateIngredients.Remove(persistedPrivate);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        using HttpResponseMessage hardDeleteResponse = await HttpClient.DeleteAsync(
            $"{IngredientsGroup.CategoryById(created.CategoryId)}/permanent",
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, hardDeleteResponse.StatusCode);
    }
}

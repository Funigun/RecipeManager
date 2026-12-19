using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

public sealed class ShoppingListCategoriesApiClient(ApiClientTransport transport)
{
    public Task<ApiResult<ShoppingListCategoriesResponse>> GetAsync(
        string status,
        CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = new(
            HttpMethod.Get,
            $"api/shopping-list-categories?status={Uri.EscapeDataString(status)}");
        return transport.SendAsync<ShoppingListCategoriesResponse>(request, cancellationToken);
    }

    public Task<ApiResult<ShoppingListCategoryResponse>> CreateAsync(
        CreateShoppingListCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = new(HttpMethod.Post, "api/shopping-list-categories")
        {
            Content = JsonContent.Create(requestBody)
        };
        return transport.SendAsync<ShoppingListCategoryResponse>(request, cancellationToken);
    }

    public Task<ApiResult<IReadOnlyList<ShoppingListCategoryResponse>>> ReorderAsync(
        ReorderShoppingListCategoriesRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = new(HttpMethod.Put, "api/shopping-list-categories/order")
        {
            Content = JsonContent.Create(requestBody)
        };
        return transport.SendAsync<IReadOnlyList<ShoppingListCategoryResponse>>(request, cancellationToken);
    }

    public Task<ApiResult<ShoppingListCategoryOptionResponse[]>> GetAllOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<ShoppingListCategoryOptionResponse[]>(
            new HttpRequestMessage(HttpMethod.Get, "api/shopping-list-categories/options/all"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> SoftDeleteAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/shopping-list-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> RestoreAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/shopping-list-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> PermanentlyDeleteAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/shopping-list-categories/{categoryId:D}/permanent"),
            cancellationToken);
    }
}

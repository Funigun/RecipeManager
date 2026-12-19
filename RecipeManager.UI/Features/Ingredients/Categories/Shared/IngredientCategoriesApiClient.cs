using RecipeManager.UI.Features.Ingredients.Categories.Models;
using RecipeManager.UI.Features.Shared.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.Categories.Shared;

public sealed class IngredientCategoriesApiClient(ApiClientTransport transport)
{
    public Task<ApiResult<IngredientCategoriesResponse>> GetCategoriesAsync(
        IngredientCategoriesFilterModel filter,
        PageState pageState,
        CancellationToken cancellationToken = default)
    {
        string query = $"api/ingredient-categories?status={Uri.EscapeDataString(filter.Status)}" +
                       $"&page={pageState.CurrentPage}&pageSize={pageState.PageSize}" +
                       "&sortBy=name" +
                       $"&sortDirection={Uri.EscapeDataString(filter.Order)}";
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query += $"&name={Uri.EscapeDataString(filter.Name)}";
        }

        return transport.SendAsync<IngredientCategoriesResponse>(
            new HttpRequestMessage(HttpMethod.Get, query),
            cancellationToken);
    }

    public Task<ApiResult<IngredientCategoryOptionResponse[]>> GetOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<IngredientCategoryOptionResponse[]>(
            new HttpRequestMessage(HttpMethod.Get, "api/ingredient-categories/options"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/ingredient-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> CreateAsync(
        IngredientCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Post, "api/ingredient-categories")
            {
                Content = JsonContent.Create(requestBody)
            },
            cancellationToken);
    }

    public Task<ApiResult<bool>> RenameAsync(
        Guid categoryId,
        IngredientCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Put, $"api/ingredient-categories/{categoryId:D}")
            {
                Content = JsonContent.Create(requestBody)
            },
            cancellationToken);
    }

    public Task<ApiResult<bool>> RestoreAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/ingredient-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> PermanentlyDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/ingredient-categories/{categoryId:D}/permanent"),
            cancellationToken);
    }
}

using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;
using RecipeManager.UI.Features.Shared.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

public sealed class RecipeCategoryCatalogApiClient(ApiClientTransport transport)
{
    public Task<ApiResult<RecipeCategoryTypeOptionResponse[]>> GetTypeOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<RecipeCategoryTypeOptionResponse[]>(
            CreateRequest("api/recipe-categories/types"),
            cancellationToken);
    }

    public Task<ApiResult<RecipeCategoryCatalogResponse>> GetCatalogAsync(
        RecipeCategoryCatalogFilterModel filter,
        PageState pageState,
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<RecipeCategoryCatalogResponse>(
            CreateRequest(BuildCatalogQuery(filter, pageState)),
            cancellationToken);
    }

    public async Task<ApiResult<bool>> CreateAsync(
        CreateRecipeCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = new(HttpMethod.Post, "api/recipe-categories")
        {
            Content = JsonContent.Create(requestBody)
        };
        return await transport.SendForSuccessAsync(request, cancellationToken);
    }

    public Task<ApiResult<RecipeCategoryCatalogItemResponse>> UpdateAsync(
        Guid categoryId,
        UpdateRecipeCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = new(HttpMethod.Put, $"api/recipe-categories/{categoryId}")
        {
            Content = JsonContent.Create(requestBody)
        };
        return transport.SendAsync<RecipeCategoryCatalogItemResponse>(request, cancellationToken);
    }

    public Task<ApiResult<bool>> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/recipe-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> RestoreAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/recipe-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> PermanentlyDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendForSuccessAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/recipe-categories/{categoryId:D}/permanent"),
            cancellationToken);
    }

    private static string BuildCatalogQuery(
        RecipeCategoryCatalogFilterModel filter,
        PageState pageState)
    {
        string query = $"api/recipe-categories?status={Uri.EscapeDataString(filter.Status)}" +
                       "&sortBy=name" +
                       $"&sortDirection={Uri.EscapeDataString(filter.SortDirection)}" +
                       $"&page={pageState.CurrentPage}&pageSize={pageState.PageSize}";
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query += $"&name={Uri.EscapeDataString(filter.Name)}";
        }

        return query;
    }

    private static HttpRequestMessage CreateRequest(string uri)
    {
        return new HttpRequestMessage(HttpMethod.Get, uri);
    }
}

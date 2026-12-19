using RecipeManager.UI.Features.MealPlanner.Categories.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Shared;

public sealed class MealCategoriesApiClient(ApiClientTransport transport)
{
    private const string ApiRoute = "api/meal-categories";

    public Task<ApiResult<MealCategoryCatalogResponse>> GetAsync(
        MealCategoryFilterModel filter,
        CancellationToken cancellationToken = default)
    {
        string query = $"{ApiRoute}?sortDirection={Uri.EscapeDataString(filter.Order)}";
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query += $"&name={Uri.EscapeDataString(filter.Name)}";
        }

        return transport.SendAsync<MealCategoryCatalogResponse>(
            CreateRequest(HttpMethod.Get, query),
            cancellationToken);
    }

    public Task<ApiResult<MealCategoryItemResponse>> CreateAsync(
        CreateMealCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = CreateRequest(HttpMethod.Post, ApiRoute);
        request.Content = JsonContent.Create(requestBody);
        return transport.SendAsync<MealCategoryItemResponse>(
            request,
            cancellationToken);
    }

    public Task<ApiResult<MealCategoryItemResponse>> SoftDeleteAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<MealCategoryItemResponse>(
            CreateRequest(HttpMethod.Post, $"{ApiRoute}/{mealCategoryId:D}/soft-delete"),
            cancellationToken);
    }

    public Task<ApiResult<MealCategoryItemResponse>> RestoreAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<MealCategoryItemResponse>(
            CreateRequest(HttpMethod.Post, $"{ApiRoute}/{mealCategoryId:D}/restore"),
            cancellationToken);
    }

    public async Task<ApiResult<bool>> HardDeleteAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        return await transport.SendForSuccessAsync(
            CreateRequest(HttpMethod.Delete, $"{ApiRoute}/{mealCategoryId:D}"),
            cancellationToken);
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string relativePath)
    {
        return new HttpRequestMessage(method, relativePath);
    }

}

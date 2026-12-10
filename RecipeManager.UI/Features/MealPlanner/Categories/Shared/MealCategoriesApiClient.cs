using System.Net.Http.Headers;
using System.Net.Http.Json;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.MealPlanner.Categories.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Shared;

public sealed class MealCategoriesApiClient(HttpClient httpClient, UiAuthenticationStateProvider authenticationState)
    : IDisposable
{
    private const string ApiRoute = "api/meal-categories";

    public async Task<ApiResult<MealCategoryCatalogViewModel>> GetAsync(
        MealCategoryFilterModel filter,
        CancellationToken cancellationToken = default)
    {
        string query = $"{ApiRoute}?sortDirection={Uri.EscapeDataString(filter.Order)}";
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query += $"&name={Uri.EscapeDataString(filter.Name)}";
        }

        using HttpRequestMessage request = CreateRequest(HttpMethod.Get, query);
        ApiResult<MealCategoryCatalogResponse> result =
            await SendAsync<MealCategoryCatalogResponse>(request, cancellationToken);
        return Map(result, MealCategoryCatalogViewModel.FromApiResponse);
    }

    public async Task<ApiResult<MealCategoryItemViewModel>> CreateAsync(
        CreateMealCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(HttpMethod.Post, ApiRoute);
        request.Content = JsonContent.Create(requestBody);
        ApiResult<MealCategoryItemResponse> result =
            await SendAsync<MealCategoryItemResponse>(request, cancellationToken);
        return Map(result, MealCategoryItemViewModel.FromApiResponse);
    }

    public async Task<ApiResult<MealCategoryItemViewModel>> SoftDeleteAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(
            HttpMethod.Post,
            $"{ApiRoute}/{mealCategoryId:D}/soft-delete");
        ApiResult<MealCategoryItemResponse> result =
            await SendAsync<MealCategoryItemResponse>(request, cancellationToken);
        return Map(result, MealCategoryItemViewModel.FromApiResponse);
    }

    public async Task<ApiResult<MealCategoryItemViewModel>> RestoreAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(
            HttpMethod.Post,
            $"{ApiRoute}/{mealCategoryId:D}/restore");
        ApiResult<MealCategoryItemResponse> result =
            await SendAsync<MealCategoryItemResponse>(request, cancellationToken);
        return Map(result, MealCategoryItemViewModel.FromApiResponse);
    }

    public async Task<ApiResult<bool>> HardDeleteAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(
            HttpMethod.Delete,
            $"{ApiRoute}/{mealCategoryId:D}");
        string? accessToken = authenticationState.AccessToken;
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return ApiResults.Failure<bool>(ApiErrorKind.Unauthorized);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string relativePath)
    {
        return new HttpRequestMessage(method, relativePath);
    }

    private static ApiResult<TDestination> Map<TSource, TDestination>(
        ApiResult<TSource> result,
        Func<TSource, TDestination> map)
        where TSource : class
        where TDestination : class
    {
        if (!result.IsSuccess)
        {
            return ApiResults.ToFailure<TSource, TDestination>(result);
        }

        return result.Value is { } value
            ? ApiResults.Success(map(value))
            : ApiResults.Failure<TDestination>(ApiErrorKind.Unexpected);
    }

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        where T : class
    {
        string? accessToken = authenticationState.AccessToken;
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return ApiResults.Failure<T>(ApiErrorKind.Unauthorized);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<T>(response, cancellationToken);
        }

        T? value = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        return value is null
            ? ApiResults.Failure<T>(ApiErrorKind.Unexpected)
            : ApiResults.Success(value);
    }
}

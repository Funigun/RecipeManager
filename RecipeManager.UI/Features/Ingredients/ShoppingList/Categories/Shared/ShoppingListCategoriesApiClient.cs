using System.Net.Http.Headers;
using System.Net.Http.Json;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

public sealed class ShoppingListCategoriesApiClient(
    HttpClient httpClient,
    UiAuthenticationStateProvider authenticationState)
{
    public async Task<ApiResult<ShoppingListCategoryCatalogViewModel>> GetAsync(
        string status,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(
            HttpMethod.Get,
            $"api/shopping-list-categories?status={Uri.EscapeDataString(status)}");
        ApiResult<ShoppingListCategoriesResponse> result =
            await SendAsync<ShoppingListCategoriesResponse>(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return ApiResults.ToFailure<ShoppingListCategoriesResponse, ShoppingListCategoryCatalogViewModel>(
                result);
        }

        return result.Value is not null &&
               ShoppingListCategoryCatalogViewModel.TryFromApiResponse(
                   result.Value,
                   out ShoppingListCategoryCatalogViewModel? catalog) &&
               catalog is not null
            ? ApiResults.Success(catalog)
            : ApiResults.Failure<ShoppingListCategoryCatalogViewModel>(ApiErrorKind.Unexpected);
    }

    public async Task<ApiResult<ShoppingListCategoryItemViewModel>> CreateAsync(
        CreateShoppingListCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "api/shopping-list-categories")
        {
            Content = JsonContent.Create(requestBody)
        };
        ApiResult<ShoppingListCategoryResponse> result =
            await SendAsync<ShoppingListCategoryResponse>(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return ApiResults.ToFailure<ShoppingListCategoryResponse, ShoppingListCategoryItemViewModel>(
                result);
        }

        return result.Value is not null &&
               ShoppingListCategoryItemViewModel.TryFromApiResponse(
                   result.Value,
                   out ShoppingListCategoryItemViewModel? item) &&
               item is not null
            ? ApiResults.Success(item)
            : ApiResults.Failure<ShoppingListCategoryItemViewModel>(ApiErrorKind.Unexpected);
    }

    public async Task<ApiResult<IReadOnlyList<ShoppingListCategoryItemViewModel>>> ReorderAsync(
        ReorderShoppingListCategoriesRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Put, "api/shopping-list-categories/order")
        {
            Content = JsonContent.Create(requestBody)
        };
        ApiResult<IReadOnlyList<ShoppingListCategoryResponse>> result =
            await SendAsync<IReadOnlyList<ShoppingListCategoryResponse>>(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return ApiResults.ToFailure<
                IReadOnlyList<ShoppingListCategoryResponse>,
                IReadOnlyList<ShoppingListCategoryItemViewModel>>(result);
        }

        return result.Value is not null &&
               ShoppingListCategoryCatalogViewModel.TryFromApiResponse(
                   result.Value,
                   out IReadOnlyList<ShoppingListCategoryItemViewModel>? items) &&
               items is not null
            ? ApiResults.Success(items)
            : ApiResults.Failure<IReadOnlyList<ShoppingListCategoryItemViewModel>>(
                ApiErrorKind.Unexpected);
    }

    public Task<ApiResult<bool>> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendNoContentAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/shopping-list-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> RestoreAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendNoContentAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/shopping-list-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> PermanentlyDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendNoContentAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/shopping-list-categories/{categoryId:D}/permanent"),
            cancellationToken);
    }

    private async Task<ApiResult<bool>> SendNoContentAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using (request)
        {
            if (string.IsNullOrWhiteSpace(authenticationState.AccessToken))
            {
                return ApiResults.Failure<bool>(ApiErrorKind.Unauthorized);
            }

            using HttpResponseMessage response = await SendResponseAsync(request, cancellationToken);
            return response.IsSuccessStatusCode
                ? ApiResults.Success(true)
                : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
        }
    }

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        where T : class
    {
        using (request)
        {
            if (string.IsNullOrWhiteSpace(authenticationState.AccessToken))
            {
                return ApiResults.Failure<T>(ApiErrorKind.Unauthorized);
            }

            using HttpResponseMessage response = await SendResponseAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return await ApiResponse.ReadFailureAsync<T>(response, cancellationToken);
            }

            T? content = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            return content is null
                ? ApiResults.Failure<T>(ApiErrorKind.Unexpected)
                : ApiResults.Success(content);
        }
    }

    private async Task<HttpResponseMessage> SendResponseAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        return await httpClient.SendAsync(request, cancellationToken);
    }

}

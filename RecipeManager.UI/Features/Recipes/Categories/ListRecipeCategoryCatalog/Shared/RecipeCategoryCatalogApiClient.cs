using System.Net.Http.Headers;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;
using RecipeManager.UI.Features.Shared.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

public sealed class RecipeCategoryCatalogApiClient(
    HttpClient httpClient,
    UiAuthenticationStateProvider authenticationState) : IDisposable
{
    public async Task<ApiResult<RecipeCategoryCatalogViewModel>> GetCatalogAsync(
        RecipeCategoryCatalogFilterModel filter,
        PageState pageState,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage typesRequest = CreateRequest("api/recipe-categories/types");
        using HttpResponseMessage typesResponse = await httpClient.SendAsync(
            typesRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        if (!typesResponse.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<RecipeCategoryCatalogViewModel>(
                typesResponse,
                cancellationToken);
        }

        RecipeCategoryTypeOptionResponse[]? typeOptions =
            await typesResponse.Content.ReadFromJsonAsync<RecipeCategoryTypeOptionResponse[]>(cancellationToken);
        if (typeOptions is null)
        {
            return ApiResults.Failure<RecipeCategoryCatalogViewModel>(ApiErrorKind.Unexpected);
        }

        using HttpRequestMessage catalogRequest = CreateRequest(BuildCatalogQuery(filter, pageState));
        using HttpResponseMessage catalogResponse = await httpClient.SendAsync(
            catalogRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        if (!catalogResponse.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<RecipeCategoryCatalogViewModel>(
                catalogResponse,
                cancellationToken);
        }

        RecipeCategoryCatalogResponse? catalog =
            await catalogResponse.Content.ReadFromJsonAsync<RecipeCategoryCatalogResponse>(cancellationToken);
        return catalog is null
            ? ApiResults.Failure<RecipeCategoryCatalogViewModel>(ApiErrorKind.Unexpected)
            : ApiResults.Success(RecipeCategoryCatalogViewModel.FromApiResponse(catalog, typeOptions));
    }

    public async Task<ApiResult<bool>> CreateAsync(
        CreateRecipeCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "api/recipe-categories")
        {
            Content = JsonContent.Create(requestBody)
        };
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
    }

    public async Task<ApiResult<RecipeCategoryCatalogItemViewModel>> UpdateAsync(
        Guid categoryId,
        UpdateRecipeCategoryRequest requestBody,
        IReadOnlyList<RecipeCategoryTypeOptionViewModel> typeOptions,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Put, $"api/recipe-categories/{categoryId}")
        {
            Content = JsonContent.Create(requestBody)
        };
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<RecipeCategoryCatalogItemViewModel>(
                response,
                cancellationToken);
        }

        RecipeCategoryCatalogItemResponse? updatedCategory =
            await response.Content.ReadFromJsonAsync<RecipeCategoryCatalogItemResponse>(cancellationToken);
        return updatedCategory is null
            ? ApiResults.Failure<RecipeCategoryCatalogItemViewModel>(ApiErrorKind.Unexpected)
            : ApiResults.Success(RecipeCategoryCatalogItemViewModel.FromApiResponse(updatedCategory, typeOptions));
    }

    public async Task<ApiResult<bool>> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Delete, $"api/recipe-categories/{categoryId:D}");
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }
        else
        {
            return ApiResults.Failure<bool>(ApiErrorKind.Unauthorized);
        }

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
    }

    public async Task<ApiResult<bool>> RestoreAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(
            HttpMethod.Post,
            $"api/recipe-categories/{categoryId:D}/restore");
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }
        else
        {
            return ApiResults.Failure<bool>(ApiErrorKind.Unauthorized);
        }

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
    }

    public async Task<ApiResult<bool>> PermanentlyDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(
            HttpMethod.Delete,
            $"api/recipe-categories/{categoryId:D}/permanent");
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }
        else
        {
            return ApiResults.Failure<bool>(ApiErrorKind.Unauthorized);
        }

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
    }

    public void Dispose()
    {
        httpClient.Dispose();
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

    private HttpRequestMessage CreateRequest(string uri)
    {
        HttpRequestMessage request = new(HttpMethod.Get, uri);
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }

        return request;
    }
}

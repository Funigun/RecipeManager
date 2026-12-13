using System.Net.Http.Headers;
using System.Net.Http.Json;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Ingredients.Categories.Models;
using RecipeManager.UI.Features.Shared.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.Categories.Shared;

public sealed class IngredientCategoriesApiClient(
    HttpClient httpClient,
    UiAuthenticationStateProvider authenticationState) : IDisposable
{
    public async Task<ApiResult<IngredientCategoriesCatalogViewModel>> GetCategoriesAsync(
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

        using HttpRequestMessage request = new(HttpMethod.Get, query);
        using HttpResponseMessage response = await SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<IngredientCategoriesCatalogViewModel>(
                response,
                cancellationToken);
        }

        IngredientCategoriesResponse? value =
            await response.Content.ReadFromJsonAsync<IngredientCategoriesResponse>(cancellationToken);
        return value is null
            ? ApiResults.Failure<IngredientCategoriesCatalogViewModel>(ApiErrorKind.Unexpected)
            : ApiResults.Success(IngredientCategoriesCatalogViewModel.FromApiResponse(value));
    }

    public Task<ApiResult<bool>> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/ingredient-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> CreateAsync(
        IngredientCategoryRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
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
        return SendMutationAsync(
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
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/ingredient-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> PermanentlyDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/ingredient-categories/{categoryId:D}/permanent"),
            cancellationToken);
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }

    private async Task<ApiResult<bool>> SendMutationAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using (request)
        {
            using HttpResponseMessage response = await SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode
                ? ApiResults.Success(true)
                : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
        }
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }

        return await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
    }
}

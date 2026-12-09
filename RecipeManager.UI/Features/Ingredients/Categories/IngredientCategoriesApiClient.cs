using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RecipeManager.UI.Features.Account.Shared;

namespace RecipeManager.UI.Features.Ingredients.Categories;

public sealed class IngredientCategoriesApiClient(
    HttpClient httpClient,
    UiAuthenticationStateProvider authenticationState) : IDisposable
{
    public async Task<IngredientCategoriesCatalogResult> GetCategoriesAsync(
        string name,
        string status,
        int page,
        int pageSize,
        string sortDirection,
        CancellationToken cancellationToken = default)
    {
        string query = $"api/ingredient-categories?status={Uri.EscapeDataString(status)}" +
                       $"&page={page}&pageSize={pageSize}" +
                       $"&sortDirection={Uri.EscapeDataString(sortDirection)}";
        if (!string.IsNullOrWhiteSpace(name))
        {
            query += $"&name={Uri.EscapeDataString(name)}";
        }

        using HttpRequestMessage request = new(HttpMethod.Get, query);
        ApiCallResult<IngredientCategoriesResponse> result = await SendAsync(
            request,
            static (response, token) =>
                response.Content.ReadFromJsonAsync<IngredientCategoriesResponse>(cancellationToken: token),
            cancellationToken);

        if (result.Error is not null)
        {
            return new IngredientCategoriesCatalogResult(null, result.Error);
        }

        IngredientCategoriesResponse responseBody = result.Value!;
        IngredientCategoriesCatalog catalog = new(
            responseBody.Categories.Select(category => new IngredientCategoryCatalogItem(
                category.CategoryId,
                category.Name,
                string.Equals(category.Status, "Inactive", StringComparison.OrdinalIgnoreCase),
                category.Actions.CanEdit,
                category.Actions.CanDelete,
                category.Actions.CanRestore,
                category.Actions.CanHardDelete)).ToArray(),
            responseBody.Actions.CanAdd,
            responseBody.Page,
            responseBody.PageSize,
            responseBody.TotalCount,
            responseBody.TotalPages);

        return new IngredientCategoriesCatalogResult(catalog, null);
    }

    public Task<IngredientCategoriesApiError?> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/ingredient-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<IngredientCategoriesApiError?> CreateAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Post, "api/ingredient-categories")
            {
                Content = JsonContent.Create(new IngredientCategoryRequest(name))
            },
            cancellationToken);
    }

    public Task<IngredientCategoriesApiError?> RenameAsync(
        Guid categoryId,
        string name,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Put, $"api/ingredient-categories/{categoryId:D}")
            {
                Content = JsonContent.Create(new IngredientCategoryRequest(name))
            },
            cancellationToken);
    }

    public Task<IngredientCategoriesApiError?> RestoreAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/ingredient-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<IngredientCategoriesApiError?> PermanentlyDeleteAsync(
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

    private async Task<IngredientCategoriesApiError?> SendMutationAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using (request)
        {
            ApiCallResult<EmptyResponse> result = await SendAsync(
                request,
                static (_, _) => Task.FromResult<EmptyResponse?>(EmptyResponse.Instance),
                cancellationToken);
            return result.Error;
        }
    }

    private async Task<ApiCallResult<TResponse>> SendAsync<TResponse>(
        HttpRequestMessage request,
        Func<HttpResponseMessage, CancellationToken, Task<TResponse?>> readSuccessResponse,
        CancellationToken cancellationToken)
        where TResponse : class
    {
        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }

        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new ApiCallResult<TResponse>(null, await MapErrorAsync(response, cancellationToken));
            }

            TResponse? value = await readSuccessResponse(response, cancellationToken);
            return value is null
                ? new ApiCallResult<TResponse>(null, new IngredientCategoriesApiError(IngredientCategoriesApiErrorKind.Unexpected))
                : new ApiCallResult<TResponse>(value, null);
        }
        catch (HttpRequestException)
        {
            return new ApiCallResult<TResponse>(null, new IngredientCategoriesApiError(IngredientCategoriesApiErrorKind.Network));
        }
        catch (JsonException)
        {
            return new ApiCallResult<TResponse>(null, new IngredientCategoriesApiError(IngredientCategoriesApiErrorKind.Unexpected));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new ApiCallResult<TResponse>(null, new IngredientCategoriesApiError(IngredientCategoriesApiErrorKind.Network));
        }

        static async Task<IngredientCategoriesApiError> MapErrorAsync(
            HttpResponseMessage response,
            CancellationToken token)
        {
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                try
                {
                    ValidationProblemResponse? problem =
                        await response.Content.ReadFromJsonAsync<ValidationProblemResponse>(cancellationToken: token);
                    return new IngredientCategoriesApiError(
                        IngredientCategoriesApiErrorKind.Validation,
                        problem?.Errors);
                }
                catch (JsonException)
                {
                    return new IngredientCategoriesApiError(IngredientCategoriesApiErrorKind.Validation);
                }
            }

            IngredientCategoriesApiErrorKind kind = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => IngredientCategoriesApiErrorKind.Unauthorized,
                HttpStatusCode.Forbidden => IngredientCategoriesApiErrorKind.Forbidden,
                HttpStatusCode.NotFound => IngredientCategoriesApiErrorKind.NotFound,
                _ => IngredientCategoriesApiErrorKind.Unexpected
            };
            return new IngredientCategoriesApiError(kind);
        }
    }

    private sealed record ApiCallResult<TResponse>(
        TResponse? Value,
        IngredientCategoriesApiError? Error)
        where TResponse : class;

    private sealed record EmptyResponse
    {
        public static EmptyResponse Instance { get; } = new();
    }

    [SuppressMessage("Performance", "CA1812", Justification = "System.Text.Json creates this DTO from the API response.")]
    private sealed record IngredientCategoriesResponse(
        CollectionActionsDto Actions,
        IReadOnlyList<IngredientCategoryItemDto> Categories,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);

    [SuppressMessage("Performance", "CA1812", Justification = "System.Text.Json creates this DTO from the API response.")]
    private sealed record CollectionActionsDto(bool CanAdd);

    [SuppressMessage("Performance", "CA1812", Justification = "System.Text.Json creates this DTO from the API response.")]
    private sealed record IngredientCategoryItemDto(
        Guid CategoryId,
        string Name,
        string Status,
        IngredientCategoryActionsDto Actions);

    [SuppressMessage("Performance", "CA1812", Justification = "System.Text.Json creates this DTO from the API response.")]
    private sealed record IngredientCategoryActionsDto(
        bool CanEdit,
        bool CanDelete,
        bool CanRestore,
        bool CanHardDelete);

    private sealed record IngredientCategoryRequest(string Name);

    [SuppressMessage("Performance", "CA1812", Justification = "System.Text.Json creates this DTO from the API response.")]
    private sealed record ValidationProblemResponse(Dictionary<string, string[]>? Errors);
}

public sealed record IngredientCategoriesCatalog(
    IReadOnlyList<IngredientCategoryCatalogItem> Categories,
    bool CanAdd,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record IngredientCategoryCatalogItem(
    Guid Id,
    string Name,
    bool IsInactive,
    bool CanEdit,
    bool CanDelete,
    bool CanRestore,
    bool CanHardDelete);

public sealed record IngredientCategoriesCatalogResult(
    IngredientCategoriesCatalog? Catalog,
    IngredientCategoriesApiError? Error)
{
    public bool IsSuccess => Error is null;
}

public sealed record IngredientCategoriesApiError(
    IngredientCategoriesApiErrorKind Kind,
    Dictionary<string, string[]>? ValidationErrors = null);

public enum IngredientCategoriesApiErrorKind
{
    Unauthorized,
    Forbidden,
    NotFound,
    Validation,
    Network,
    Unexpected
}

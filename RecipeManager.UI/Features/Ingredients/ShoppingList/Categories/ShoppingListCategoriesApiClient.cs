using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RecipeManager.UI.Features.Account.Shared;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories;

public sealed class ShoppingListCategoriesApiClient(
    HttpClient httpClient,
    UiAuthenticationStateProvider authenticationState)
{
    public async Task<ShoppingListApiResult<ShoppingListCatalog>> GetAsync(
        string status,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(
            HttpMethod.Get,
            $"api/shopping-list-categories?status={Uri.EscapeDataString(status)}");
        ShoppingListApiResult<ResponseUtilities.CatalogResponse> result = await SendAsync<ResponseUtilities.CatalogResponse>(
            request,
            expectBody: true,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToFailure<ShoppingListCatalog>();
        }

        if (result.Data is not { Status: not null, Actions: not null, Categories: not null } response ||
            response.Status is not ("All" or "Active" or "Inactive"))
        {
            return ShoppingListApiResults.Failed<ShoppingListCatalog>(ShoppingListApiFailureKind.MalformedResponse);
        }

        List<ShoppingListCategoryItem> categories = [];
        foreach (ResponseUtilities.CategoryResponse category in response.Categories)
        {
            if (!ResponseUtilities.TryMapCategory(category, out ShoppingListCategoryItem? mappedCategory))
            {
                return ShoppingListApiResults.Failed<ShoppingListCatalog>(ShoppingListApiFailureKind.MalformedResponse);
            }

            if (mappedCategory is null)
            {
                return ShoppingListApiResults.Failed<ShoppingListCatalog>(ShoppingListApiFailureKind.MalformedResponse);
            }

            categories.Add(mappedCategory);
        }

        return ShoppingListApiResults.Succeeded(new ShoppingListCatalog(
            response.Status,
            new ShoppingListCollectionActions(response.Actions.CanAdd, response.Actions.CanReorder),
            categories.OrderBy(category => category.Position).ToArray()));
    }

    public async Task<ShoppingListApiResult<ShoppingListCategoryItem>> CreateAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "api/shopping-list-categories")
        {
            Content = JsonContent.Create(new { Name = name })
        };
        ShoppingListApiResult<ResponseUtilities.CategoryResponse> result = await SendAsync<ResponseUtilities.CategoryResponse>(
            request,
            expectBody: true,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToFailure<ShoppingListCategoryItem>();
        }

        return result.Data is not null &&
               ResponseUtilities.TryMapCategory(result.Data, out ShoppingListCategoryItem? category) &&
               category is not null
            ? ShoppingListApiResults.Succeeded(category)
            : ShoppingListApiResults.Failed<ShoppingListCategoryItem>(ShoppingListApiFailureKind.MalformedResponse);
    }

    public async Task<ShoppingListApiResult<IReadOnlyList<ShoppingListCategoryItem>>> ReorderAsync(
        Guid categoryId,
        int targetPosition,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Put, "api/shopping-list-categories/order")
        {
            Content = JsonContent.Create(new { CategoryId = categoryId, TargetPosition = targetPosition })
        };
        ShoppingListApiResult<ResponseUtilities.CategoryResponse[]> result = await SendAsync<ResponseUtilities.CategoryResponse[]>(
            request,
            expectBody: true,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ToFailure<IReadOnlyList<ShoppingListCategoryItem>>();
        }

        if (result.Data is null)
        {
            return ShoppingListApiResults.Failed<IReadOnlyList<ShoppingListCategoryItem>>(
                ShoppingListApiFailureKind.MalformedResponse);
        }

        List<ShoppingListCategoryItem> categories = [];
        foreach (ResponseUtilities.CategoryResponse category in result.Data)
        {
            if (!ResponseUtilities.TryMapCategory(category, out ShoppingListCategoryItem? mappedCategory))
            {
                return ShoppingListApiResults.Failed<IReadOnlyList<ShoppingListCategoryItem>>(
                    ShoppingListApiFailureKind.MalformedResponse);
            }

            if (mappedCategory is null)
            {
                return ShoppingListApiResults.Failed<IReadOnlyList<ShoppingListCategoryItem>>(
                    ShoppingListApiFailureKind.MalformedResponse);
            }

            categories.Add(mappedCategory);
        }

        return ShoppingListApiResults.Succeeded<IReadOnlyList<ShoppingListCategoryItem>>(
            categories.OrderBy(category => category.Position).ToArray());
    }

    public Task<ShoppingListApiResult<object>> SoftDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendNoContentAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/shopping-list-categories/{categoryId:D}"),
            cancellationToken);
    }

    public Task<ShoppingListApiResult<object>> RestoreAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendNoContentAsync(
            new HttpRequestMessage(HttpMethod.Post, $"api/shopping-list-categories/{categoryId:D}/restore"),
            cancellationToken);
    }

    public Task<ShoppingListApiResult<object>> PermanentlyDeleteAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return SendNoContentAsync(
            new HttpRequestMessage(HttpMethod.Delete, $"api/shopping-list-categories/{categoryId:D}/permanent"),
            cancellationToken);
    }

    private async Task<ShoppingListApiResult<object>> SendNoContentAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using (request)
        {
            return await SendAsync<object>(request, expectBody: false, cancellationToken);
        }
    }

    private async Task<ShoppingListApiResult<T>> SendAsync<T>(
        HttpRequestMessage request,
        bool expectBody,
        CancellationToken cancellationToken)
        where T : class
    {
        if (string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            return ShoppingListApiResults.Failed<T>(ShoppingListApiFailureKind.Unauthorized);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);

        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                if (!expectBody)
                {
                    return ShoppingListApiResults.Succeeded<T>(null);
                }

                T? content = await response.Content.ReadFromJsonAsync<T>(
                    ResponseUtilities.JsonOptions,
                    cancellationToken);
                return content is null
                    ? ShoppingListApiResults.Failed<T>(ShoppingListApiFailureKind.MalformedResponse)
                    : ShoppingListApiResults.Succeeded(content);
            }

            return await ResponseUtilities.ReadFailureAsync<T>(response, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return ShoppingListApiResults.Failed<T>(ShoppingListApiFailureKind.Transport);
        }
        catch (JsonException)
        {
            return ShoppingListApiResults.Failed<T>(ShoppingListApiFailureKind.MalformedResponse);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ShoppingListApiResults.Failed<T>(ShoppingListApiFailureKind.Transport);
        }
    }

    private static class ResponseUtilities
    {
        internal static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        internal static async Task<ShoppingListApiResult<T>> ReadFailureAsync<T>(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
            where T : class
        {
            ShoppingListApiFailureKind failureKind = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => ShoppingListApiFailureKind.Unauthorized,
                HttpStatusCode.Forbidden => ShoppingListApiFailureKind.Forbidden,
                HttpStatusCode.NotFound => ShoppingListApiFailureKind.NotFound,
                >= HttpStatusCode.InternalServerError => ShoppingListApiFailureKind.Server,
                HttpStatusCode.BadRequest => ShoppingListApiFailureKind.Validation,
                _ => ShoppingListApiFailureKind.RequestFailed
            };

            if (failureKind != ShoppingListApiFailureKind.Validation)
            {
                return ShoppingListApiResults.Failed<T>(failureKind);
            }

            ValidationProblemResponse? problem = await response.Content.ReadFromJsonAsync<ValidationProblemResponse>(
                JsonOptions,
                cancellationToken);
            return problem?.Errors is { Count: > 0 } errors
                ? ShoppingListApiResults.Failed<T>(failureKind, errors)
                : ShoppingListApiResults.Failed<T>(ShoppingListApiFailureKind.MalformedResponse);
        }

        internal static bool TryMapCategory(
            CategoryResponse response,
            out ShoppingListCategoryItem? category)
        {
            category = null;
            if (response.Status is not ("Active" or "Inactive") ||
                response.Actions is null ||
                response.Name is null ||
                response.Position < 0)
            {
                return false;
            }

            category = new ShoppingListCategoryItem(
                response.Id,
                response.Name,
                response.Position,
                response.Status == "Active",
                new ShoppingListCategoryActions(
                    response.Actions.CanReorder,
                    response.Actions.CanSoftDelete,
                    response.Actions.CanRestore,
                    response.Actions.CanPermanentlyDelete));
            return true;
        }

        [SuppressMessage("Performance", "CA1812", Justification = "Deserialized from catalog API responses.")]
        internal sealed record CatalogResponse(
            string? Status,
            CollectionActionsResponse? Actions,
            CategoryResponse[]? Categories);

        [SuppressMessage("Performance", "CA1812", Justification = "Deserialized from catalog API responses.")]
        internal sealed record CollectionActionsResponse(bool CanAdd, bool CanReorder);

        [SuppressMessage("Performance", "CA1812", Justification = "Deserialized from catalog API responses.")]
        internal sealed record CategoryResponse(
            Guid Id,
            string? Name,
            int Position,
            string? Status,
            ItemActionsResponse? Actions);

        [SuppressMessage("Performance", "CA1812", Justification = "Deserialized from catalog API responses.")]
        internal sealed record ItemActionsResponse(
            bool CanReorder,
            bool CanSoftDelete,
            bool CanRestore,
            bool CanPermanentlyDelete);

        [SuppressMessage("Performance", "CA1812", Justification = "Deserialized from API validation responses.")]
        private sealed record ValidationProblemResponse(Dictionary<string, string[]>? Errors);
    }
}

public sealed record ShoppingListCatalog(
    string Status,
    ShoppingListCollectionActions Actions,
    IReadOnlyList<ShoppingListCategoryItem> Categories);

public sealed record ShoppingListCollectionActions(bool CanAdd, bool CanReorder);

public sealed record ShoppingListCategoryItem(
    Guid Id,
    string Name,
    int Position,
    bool IsActive,
    ShoppingListCategoryActions Actions);

public sealed record ShoppingListCategoryActions(
    bool CanReorder,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete);

public sealed record ShoppingListApiResult<T>(
    bool IsSuccess,
    T? Data,
    ShoppingListApiFailureKind? Failure,
    IReadOnlyDictionary<string, string[]>? ValidationErrors)
    where T : class
{
    public ShoppingListApiResult<TOutput> ToFailure<TOutput>()
        where TOutput : class
    {
        return ShoppingListApiResults.Failed<TOutput>(
            Failure ?? ShoppingListApiFailureKind.RequestFailed,
            ValidationErrors);
    }
}

public static class ShoppingListApiResults
{
    public static ShoppingListApiResult<T> Succeeded<T>(T? data)
        where T : class
    {
        return new ShoppingListApiResult<T>(true, data, null, null);
    }

    public static ShoppingListApiResult<T> Failed<T>(
        ShoppingListApiFailureKind failure,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
        where T : class
    {
        return new ShoppingListApiResult<T>(false, null, failure, validationErrors);
    }
}

public enum ShoppingListApiFailureKind
{
    Unauthorized,
    Forbidden,
    NotFound,
    Validation,
    Server,
    Transport,
    MalformedResponse,
    RequestFailed
}

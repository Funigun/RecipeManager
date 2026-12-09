using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RecipeManager.UI.Features.Account.Shared;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Shared;

public sealed class MealCategoriesApiClient(HttpClient httpClient, UiAuthenticationStateProvider authenticationState)
    : IDisposable
{
    public async Task<MealCategoryApiResult<MealCategoryCatalog>> GetAsync(
        string? name,
        string sortDirection,
        CancellationToken cancellationToken = default)
    {
        string query = $"?sortDirection={Uri.EscapeDataString(sortDirection)}";
        if (!string.IsNullOrWhiteSpace(name))
        {
            query += $"&name={Uri.EscapeDataString(name)}";
        }

        using HttpRequestMessage request = CreateRequest(HttpMethod.Get, query);
        return await SendAsync<MealCategoryCatalog>(request, cancellationToken);
    }

    public async Task<MealCategoryApiResult<MealCategoryItem>> CreateAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(HttpMethod.Post, string.Empty);
        request.Content = JsonContent.Create(new CreateMealCategoryRequest(name));
        return await SendAsync<MealCategoryItem>(request, cancellationToken);
    }

    public async Task<MealCategoryApiResult<MealCategoryItem>> SoftDeleteAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(
            HttpMethod.Post,
            $"{mealCategoryId:D}/soft-delete");
        return await SendAsync<MealCategoryItem>(request, cancellationToken);
    }

    public async Task<MealCategoryApiResult<MealCategoryItem>> RestoreAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(
            HttpMethod.Post,
            $"{mealCategoryId:D}/restore");
        return await SendAsync<MealCategoryItem>(request, cancellationToken);
    }

    public async Task<MealCategoryApiResult<bool>> HardDeleteAsync(
        Guid mealCategoryId,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = CreateRequest(HttpMethod.Delete, mealCategoryId.ToString("D"));
        string? accessToken = authenticationState.AccessToken;
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return MealCategoryApiResults.Failure<bool>(MealCategoryApiError.Unauthorized);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode
                ? MealCategoryApiResults.Success(true)
                : await CreateFailureAsync<bool>(response, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return MealCategoryApiResults.Failure<bool>(MealCategoryApiError.RequestFailed);
        }
        catch (TaskCanceledException)
        {
            return MealCategoryApiResults.Failure<bool>(MealCategoryApiError.RequestFailed);
        }
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string relativePath)
    {
        return new HttpRequestMessage(method, relativePath);
    }

    private static async Task<MealCategoryApiResult<T>> CreateFailureAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        MealCategoryApiError error = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => MealCategoryApiError.Validation,
            HttpStatusCode.Unauthorized => MealCategoryApiError.Unauthorized,
            HttpStatusCode.Forbidden => MealCategoryApiError.Forbidden,
            HttpStatusCode.NotFound => MealCategoryApiError.NotFound,
            HttpStatusCode.Conflict => MealCategoryApiError.Conflict,
            _ => MealCategoryApiError.UnexpectedResponse
        };

        IReadOnlyDictionary<string, string[]>? validationErrors = error == MealCategoryApiError.Validation
            ? await ReadValidationErrorsAsync(response, cancellationToken)
            : null;

        return MealCategoryApiResults.Failure<T>(error, validationErrors);
    }

    private static async Task<IReadOnlyDictionary<string, string[]>> ReadValidationErrorsAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(cancellationToken));
            if (!document.RootElement.TryGetProperty("errors", out JsonElement errors) ||
                errors.ValueKind != JsonValueKind.Object)
            {
                return new Dictionary<string, string[]>();
            }

            Dictionary<string, string[]> result = new(StringComparer.OrdinalIgnoreCase);
            foreach (JsonProperty property in errors.EnumerateObject())
            {
                if (property.Value.ValueKind == JsonValueKind.Array)
                {
                    result[property.Name] = property.Value.EnumerateArray()
                        .Where(value => value.ValueKind == JsonValueKind.String)
                        .Select(value => value.GetString())
                        .Where(value => !string.IsNullOrWhiteSpace(value))
                        .Select(value => value!)
                        .ToArray();
                }
            }

            return result;
        }
        catch (JsonException)
        {
            return new Dictionary<string, string[]>();
        }
    }

    private async Task<MealCategoryApiResult<T>> SendAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        where T : class
    {
        string? accessToken = authenticationState.AccessToken;
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return MealCategoryApiResults.Failure<T>(MealCategoryApiError.Unauthorized);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return await CreateFailureAsync<T>(response, cancellationToken);
            }

            T? value = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            return value is null
                ? MealCategoryApiResults.Failure<T>(MealCategoryApiError.UnexpectedResponse)
                : MealCategoryApiResults.Success(value);
        }
        catch (HttpRequestException)
        {
            return MealCategoryApiResults.Failure<T>(MealCategoryApiError.RequestFailed);
        }
        catch (TaskCanceledException)
        {
            return MealCategoryApiResults.Failure<T>(MealCategoryApiError.RequestFailed);
        }
        catch (JsonException)
        {
            return MealCategoryApiResults.Failure<T>(MealCategoryApiError.UnexpectedResponse);
        }
    }
}

public sealed record MealCategoryCatalog(MealCategoryCollectionActions Actions, IReadOnlyList<MealCategoryItem> Items);

public sealed record MealCategoryCollectionActions(bool CanAdd);

public sealed record MealCategoryItem(
    Guid Id,
    string Name,
    string Status,
    bool IsInUse,
    MealCategoryItemActions Actions);

public sealed record MealCategoryItemActions(
    bool CanView,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanHardDelete);

public enum MealCategoryApiError
{
    None,
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
    RequestFailed,
    UnexpectedResponse
}

public sealed record MealCategoryApiResult<T>(
    bool IsSuccess,
    T? Value,
    MealCategoryApiError Error,
    IReadOnlyDictionary<string, string[]>? ValidationErrors);

internal static class MealCategoryApiResults
{
    public static MealCategoryApiResult<T> Success<T>(T value)
    {
        return new MealCategoryApiResult<T>(true, value, MealCategoryApiError.None, null);
    }

    public static MealCategoryApiResult<T> Failure<T>(
        MealCategoryApiError error,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        return new MealCategoryApiResult<T>(false, default, error, validationErrors);
    }
}

internal sealed record CreateMealCategoryRequest(string Name);

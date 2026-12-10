using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RecipeManager.UI.Shared.Api;

public static class ApiResponse
{
    public static async Task<ApiResult<T>> ReadFailureAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        ApiErrorKind kind = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => ApiErrorKind.Validation,
            HttpStatusCode.Unauthorized => ApiErrorKind.Unauthorized,
            HttpStatusCode.Forbidden => ApiErrorKind.Forbidden,
            HttpStatusCode.NotFound => ApiErrorKind.NotFound,
            HttpStatusCode.Conflict => ApiErrorKind.Conflict,
            _ => ApiErrorKind.Unexpected
        };

        if (kind != ApiErrorKind.Validation)
        {
            return ApiResults.Failure<T>(kind);
        }

        try
        {
            ValidationProblemResponse? problem =
                await response.Content.ReadFromJsonAsync<ValidationProblemResponse>(cancellationToken);
            return ApiResults.Failure<T>(kind, problem?.Errors);
        }
        catch (JsonException)
        {
            return ApiResults.Failure<T>(kind);
        }
    }

    [SuppressMessage("Performance", "CA1812", Justification = "Deserialized from API responses.")]
    private sealed record ValidationProblemResponse(IReadOnlyDictionary<string, string[]>? Errors);
}

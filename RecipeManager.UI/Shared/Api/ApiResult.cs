namespace RecipeManager.UI.Shared.Api;

public enum ApiErrorKind
{
    None,
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
    Network,
    Cancelled,
    Unexpected
}

public sealed record ApiError(
    ApiErrorKind Kind,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null);

public sealed record ApiResult<T>(T? Value, ApiError? Error)
{
    public bool IsSuccess => Error is null;

    public IReadOnlyList<string> ValidationErrorsFor(string field)
    {
        if (Error?.ValidationErrors is null)
        {
            return [];
        }

        foreach ((string key, string[] messages) in Error.ValidationErrors)
        {
            if (key.Equals(field, StringComparison.OrdinalIgnoreCase))
            {
                return messages;
            }
        }

        return [];
    }
}

public static class ApiResults
{
    public static ApiResult<T> Success<T>(T value)
    {
        return new ApiResult<T>(value, null);
    }

    public static ApiResult<T> Failure<T>(
        ApiErrorKind kind,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        return new ApiResult<T>(default, new ApiError(kind, validationErrors));
    }

    public static ApiResult<TDestination> ToFailure<TSource, TDestination>(ApiResult<TSource> result)
    {
        return result.Error is { } error
            ? Failure<TDestination>(error.Kind, error.ValidationErrors)
            : Failure<TDestination>(ApiErrorKind.Unexpected);
    }

    public static ApiResult<TDestination> Map<TSource, TDestination>(
        ApiResult<TSource> result,
        Func<TSource, TDestination> map)
        where TSource : class
        where TDestination : class
    {
        if (!result.IsSuccess)
        {
            return ToFailure<TSource, TDestination>(result);
        }

        return result.Value is { } value
            ? Success(map(value))
            : Failure<TDestination>(ApiErrorKind.Unexpected);
    }
}

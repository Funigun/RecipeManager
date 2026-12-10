namespace RecipeManager.UI.Shared.Api;

public enum ApiFailureDisplay
{
    Inline,
    Snackbar
}

public sealed class ApiOperationPolicy
{
    private readonly Dictionary<ApiErrorKind, Func<ApiError, string>> _messages = [];
    private readonly HashSet<ApiErrorKind> _snackbarFailures = [];
    private readonly HashSet<ApiErrorKind> _refreshFailures = [];
    private readonly HashSet<ApiErrorKind> _closeFailures = [];
    private readonly HashSet<string> _validationFields = new(StringComparer.OrdinalIgnoreCase);

    public ApiOperationPolicy(ApiFailureDisplay display = ApiFailureDisplay.Snackbar)
    {
        Display = display;
    }

    public ApiFailureDisplay Display { get; }

    public string? SuccessMessage { get; private set; }

    public ApiOperationPolicy WithMessage(ApiErrorKind kind, string message)
    {
        _messages[kind] = _ => message;
        return this;
    }

    public ApiOperationPolicy WithMessage(ApiErrorKind kind, Func<ApiError, string> message)
    {
        _messages[kind] = message;
        return this;
    }

    public ApiOperationPolicy WithSuccessMessage(string message)
    {
        SuccessMessage = message;
        return this;
    }

    public ApiOperationPolicy SnackbarOn(params ApiErrorKind[] kinds)
    {
        _snackbarFailures.UnionWith(kinds);
        return this;
    }

    public ApiOperationPolicy RefreshOn(params ApiErrorKind[] kinds)
    {
        _refreshFailures.UnionWith(kinds);
        return this;
    }

    public ApiOperationPolicy CloseOn(params ApiErrorKind[] kinds)
    {
        _closeFailures.UnionWith(kinds);
        return this;
    }

    public ApiOperationPolicy MapValidationFor(params string[] fields)
    {
        _validationFields.UnionWith(fields);
        return this;
    }

    public bool ShouldRefresh<T>(ApiResult<T> result)
    {
        return result.Error is { } error && _refreshFailures.Contains(error.Kind);
    }

    public bool ShouldClose<T>(ApiResult<T> result)
    {
        return result.Error is { } error && _closeFailures.Contains(error.Kind);
    }

    internal string? GetMessage(ApiError error)
    {
        return _messages.TryGetValue(error.Kind, out Func<ApiError, string>? message)
            ? message(error)
            : null;
    }

    internal ApiFailureDisplay GetDisplay(ApiErrorKind kind)
    {
        return _snackbarFailures.Contains(kind)
            ? ApiFailureDisplay.Snackbar
            : Display;
    }

    internal bool HandlesValidation(ApiError error)
    {
        return error.Kind == ApiErrorKind.Validation
            && error.ValidationErrors?.Keys.All(_validationFields.Contains) == true
            && error.ValidationErrors.Count > 0;
    }
}

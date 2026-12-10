using System.Text.Json;
using Microsoft.Extensions.Localization;
using MudBlazor;
using RecipeManager.UI.Features.Account.Shared;

namespace RecipeManager.UI.Shared.Api;

public sealed class ApiRequestExecutor(
    ISnackbar snackbar,
    IStringLocalizer<ApiRequestExecutor> localizer,
    UiAuthenticationStateProvider authenticationState,
    ILogger<ApiRequestExecutor> logger)
{
    public async Task<ApiResult<T>> LoadAsync<T>(
        Func<Task<ApiResult<T>>> request,
        ApiLoadState<T> state,
        ApiOperationPolicy policy,
        CancellationToken cancellationToken = default)
        where T : class
    {
        return await ExecuteCoreAsync(
            request,
            state,
            policy,
            value =>
            {
                if (value is not null)
                {
                    state.SetValue(value);
                }
            },
            cancellationToken);
    }

    public Task<ApiResult<T>> RunAsync<T>(
        Func<Task<ApiResult<T>>> request,
        ApiRequestState state,
        ApiOperationPolicy policy,
        CancellationToken cancellationToken = default)
    {
        return ExecuteCoreAsync(request, state, policy, null, cancellationToken);
    }

    public Task<ApiResult<T>> RunAsync<T>(
        Func<Task<ApiResult<T>>> request,
        ApiOperationPolicy policy,
        CancellationToken cancellationToken = default)
    {
        return ExecuteCoreAsync(request, new ApiRequestState(), policy, null, cancellationToken);
    }

    private async Task<ApiResult<T>> ExecuteCoreAsync<T>(
        Func<Task<ApiResult<T>>> request,
        ApiRequestState state,
        ApiOperationPolicy policy,
        Action<T?>? onSuccess,
        CancellationToken cancellationToken)
    {
        state.Begin();
        try
        {
            ApiResult<T> result = await request();
            if (result.IsSuccess)
            {
                onSuccess?.Invoke(result.Value);
                if (!string.IsNullOrWhiteSpace(policy.SuccessMessage))
                {
                    snackbar.Add(policy.SuccessMessage, Severity.Success);
                }

                return result;
            }

            HandleFailure(result.Error ?? new ApiError(ApiErrorKind.Unexpected), state, policy);
            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return ApiResults.Failure<T>(ApiErrorKind.Cancelled);
        }
        catch (OperationCanceledException exception)
        {
            logger.LogWarning(exception, "API request timed out.");
            ApiResult<T> result = ApiResults.Failure<T>(ApiErrorKind.Network);
            HandleFailure(result.Error!, state, policy);
            return result;
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "API request failed.");
            ApiResult<T> result = ApiResults.Failure<T>(ApiErrorKind.Network);
            HandleFailure(result.Error!, state, policy);
            return result;
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "API response could not be read.");
            ApiResult<T> result = ApiResults.Failure<T>(ApiErrorKind.Unexpected);
            HandleFailure(result.Error!, state, policy);
            return result;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected failure during API request.");
            ApiResult<T> result = ApiResults.Failure<T>(ApiErrorKind.Unexpected);
            HandleFailure(result.Error!, state, policy);
            return result;
        }
        finally
        {
            state.End();
        }
    }

    private void HandleFailure(ApiError error, ApiRequestState state, ApiOperationPolicy policy)
    {
        if (error.Kind == ApiErrorKind.Unauthorized)
        {
            authenticationState.ClearSession();
        }

        if (error.Kind == ApiErrorKind.Cancelled || policy.HandlesValidation(error))
        {
            return;
        }

        string message = policy.GetMessage(error) ?? GetDefaultMessage(error.Kind);
        if (policy.GetDisplay(error.Kind) == ApiFailureDisplay.Inline)
        {
            state.SetError(message);
            return;
        }

        snackbar.Add(message, Severity.Error);
    }

    private string GetDefaultMessage(ApiErrorKind kind)
    {
        return kind switch
        {
            ApiErrorKind.Validation => localizer["ValidationFailed"],
            ApiErrorKind.Unauthorized => localizer["SessionExpired"],
            ApiErrorKind.Forbidden => localizer["AccessDenied"],
            ApiErrorKind.NotFound => localizer["ResourceNotFound"],
            ApiErrorKind.Conflict => localizer["StateChanged"],
            ApiErrorKind.Network => localizer["RequestFailed"],
            _ => localizer["UnexpectedError"]
        };
    }
}

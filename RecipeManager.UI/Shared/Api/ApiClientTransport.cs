using System.Net.Http.Headers;
using RecipeManager.UI.Features.Account.Shared;

namespace RecipeManager.UI.Shared.Api;

public sealed class ApiClientTransport(HttpClient httpClient, UiAuthenticationStateProvider authenticationState) : IDisposable
{
    public async Task<ApiResult<TResponse>> SendAsync<TResponse>(HttpRequestMessage request, CancellationToken cancellationToken = default)
           where TResponse : class
    {
        using (request)
        {
            if (!TrySetAuthorization(request))
            {
                return ApiResults.Failure<TResponse>(ApiErrorKind.Unauthorized);
            }

            using HttpResponseMessage response = await SendResponseAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return await ApiResponse.ReadFailureAsync<TResponse>(response, cancellationToken);
            }

            TResponse? content = await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken);
            return content is null
                ? ApiResults.Failure<TResponse>(ApiErrorKind.Unexpected)
                : ApiResults.Success(content);
        }
    }

    public async Task<ApiResult<bool>> SendForSuccessAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        using (request)
        {
            if (!TrySetAuthorization(request))
            {
                return ApiResults.Failure<bool>(ApiErrorKind.Unauthorized);
            }

            using HttpResponseMessage response = await SendResponseAsync(request, cancellationToken);
            return response.IsSuccessStatusCode
                ? ApiResults.Success(true)
                : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
        }
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }

    private bool TrySetAuthorization(HttpRequestMessage request)
    {
        string? accessToken = authenticationState.AccessToken;
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return false;
        }

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
        return true;
    }

    private Task<HttpResponseMessage> SendResponseAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    }
}

using System.Net.Http.Headers;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Account.Logout;

public sealed class LogoutApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<bool>> LogoutAsync(string accessToken)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "api/auth/logout");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage response = await httpClient.SendAsync(request);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response);
    }
}

using System.Net.Http.Headers;

namespace RecipeManager.UI.Features.Account.Logout;

public sealed class LogoutApiClient(HttpClient httpClient)
{
    public async Task LogoutAsync(string accessToken)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "api/auth/logout");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}

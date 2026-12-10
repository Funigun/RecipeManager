using System.Net.Http.Json;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Account.Login;

public sealed class SignInApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<SignInResponse>> SignInAsync(SignInRequest request)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<SignInResponse>(response);
        }

        SignInResponse? value = await response.Content.ReadFromJsonAsync<SignInResponse>();
        return value is null
            ? ApiResults.Failure<SignInResponse>(ApiErrorKind.Unexpected)
            : ApiResults.Success(value);
    }
}

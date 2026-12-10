using System.Net.Http.Json;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Account.Register;

public sealed class RegistrationApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<bool>> RegisterAsync(RegistrationRequest request)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/account/register", request);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response);
    }
}

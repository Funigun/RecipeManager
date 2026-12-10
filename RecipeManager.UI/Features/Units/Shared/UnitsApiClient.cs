using System.Net.Http.Headers;
using System.Net.Http.Json;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Units.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Units.Shared;

public sealed class UnitsApiClient(HttpClient httpClient, UiAuthenticationStateProvider authenticationState) : IDisposable
{
    public async Task<ApiResult<UnitsCatalog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(HttpMethod.Get, "api/units", null, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<UnitsCatalog>(response, cancellationToken);
        }

        UnitCollectionResponse? catalog = await response.Content.ReadFromJsonAsync<UnitCollectionResponse>(cancellationToken);
        return catalog is null
            ? ApiResults.Failure<UnitsCatalog>(ApiErrorKind.Unexpected)
            : ApiResults.Success(new UnitsCatalog(
                catalog.Actions.CanAdd,
                catalog.Units.Select(unit => new UnitListItemViewModel(
                    unit.UnitId,
                    unit.Name,
                    unit.Group,
                    unit.IsReferenceUnit,
                    unit.ConversionFactor,
                    unit.Actions.CanEdit,
                    unit.Actions.CanDelete)).ToArray()));
    }

    public async Task<ApiResult<UnitFormModel>> GetByIdAsync(
        Guid unitId,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            HttpMethod.Get,
            $"api/units/{unitId}",
            null,
            cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return await ApiResponse.ReadFailureAsync<UnitFormModel>(response, cancellationToken);
        }

        UnitResponse? unit = await response.Content.ReadFromJsonAsync<UnitResponse>(cancellationToken);
        return unit is null
            ? ApiResults.Failure<UnitFormModel>(ApiErrorKind.Unexpected)
            : ApiResults.Success(ToFormModel(unit));
    }

    public Task<ApiResult<bool>> CreateAsync(UnitFormModel model, CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(HttpMethod.Post, "api/units", ToRequest(model), cancellationToken);
    }

    public Task<ApiResult<bool>> UpdateAsync(
        Guid unitId,
        UnitFormModel model,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            HttpMethod.Put,
            $"api/units/{unitId}",
            ToRequest(model),
            cancellationToken);
    }

    public Task<ApiResult<bool>> DeleteAsync(Guid unitId, CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            HttpMethod.Delete,
            $"api/units/{unitId}",
            null,
            cancellationToken);
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }

    private static UnitRequest ToRequest(UnitFormModel model)
    {
        int group = model.Group switch
        {
            "Weight" => 0,
            "Volume" => 1,
            "Quantity" => 2,
            _ => throw new InvalidOperationException("The selected unit group is not supported.")
        };

        return new UnitRequest(
            model.Name,
            model.ShortName,
            model.PluralName,
            model.PluralShortName,
            group,
            model.IsReferenceUnit,
            model.ConversionFactor);
    }

    private static UnitFormModel ToFormModel(UnitResponse unit)
    {
        return new UnitFormModel
        {
            Name = unit.Name,
            ShortName = unit.ShortName,
            PluralName = unit.PluralName,
            PluralShortName = unit.PluralShortName,
            Group = unit.Group,
            IsReferenceUnit = unit.IsReferenceUnit,
            ConversionFactor = unit.ConversionFactor
        };
    }

    private async Task<ApiResult<bool>> SendMutationAsync(
        HttpMethod method,
        string requestUri,
        object? body,
        CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await SendAsync(method, requestUri, body, cancellationToken);
        return response.IsSuccessStatusCode
            ? ApiResults.Success(true)
            : await ApiResponse.ReadFailureAsync<bool>(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string requestUri,
        object? body,
        CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = new(method, requestUri);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (!string.IsNullOrWhiteSpace(authenticationState.AccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authenticationState.AccessToken);
        }

        return await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
    }

}

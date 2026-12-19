using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Units.Shared;

public sealed class UnitsApiClient(ApiClientTransport transport)
{
    public Task<ApiResult<UnitCollectionResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<UnitCollectionResponse>(
            new HttpRequestMessage(HttpMethod.Get, "api/units"),
            cancellationToken);
    }

    public Task<ApiResult<UnitResponse>> GetByIdAsync(
        Guid unitId,
        CancellationToken cancellationToken = default)
    {
        return transport.SendAsync<UnitResponse>(
            new HttpRequestMessage(HttpMethod.Get, $"api/units/{unitId}"),
            cancellationToken);
    }

    public Task<ApiResult<bool>> CreateAsync(UnitRequest request, CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(HttpMethod.Post, "api/units", request, cancellationToken);
    }

    public Task<ApiResult<bool>> UpdateAsync(
        Guid unitId,
        UnitRequest request,
        CancellationToken cancellationToken = default)
    {
        return SendMutationAsync(
            HttpMethod.Put,
            $"api/units/{unitId}",
            request,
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

    private async Task<ApiResult<bool>> SendMutationAsync(
        HttpMethod method,
        string requestUri,
        object? body,
        CancellationToken cancellationToken)
    {
        HttpRequestMessage request = new(method, requestUri);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await transport.SendForSuccessAsync(request, cancellationToken);
    }
}

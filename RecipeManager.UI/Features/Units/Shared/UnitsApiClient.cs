using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Units.Models;

namespace RecipeManager.UI.Features.Units.Shared;

public sealed class UnitsApiClient(HttpClient httpClient, UiAuthenticationStateProvider authenticationState) : IDisposable
{
    public async Task<UnitsCatalog> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(HttpMethod.Get, "api/units", null, cancellationToken);
        UnitCollectionResponse? catalog = await response.Content.ReadFromJsonAsync<UnitCollectionResponse>(cancellationToken);
        if (catalog is null)
        {
            throw new JsonException("The unit catalog response was empty.");
        }

        return new UnitsCatalog(
            catalog.Actions.CanAdd,
            catalog.Units.Select(unit => new UnitListItemViewModel(
                unit.UnitId,
                unit.Name,
                unit.Group,
                unit.IsReferenceUnit,
                unit.ConversionFactor,
                unit.Actions.CanEdit,
                unit.Actions.CanDelete)).ToArray());
    }

    public async Task<UnitFormModel> GetByIdAsync(Guid unitId, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            HttpMethod.Get,
            $"api/units/{unitId}",
            null,
            cancellationToken);
        UnitResponse? unit = await response.Content.ReadFromJsonAsync<UnitResponse>(cancellationToken);
        if (unit is null)
        {
            throw new JsonException("The unit response was empty.");
        }

        return ToFormModel(unit);
    }

    public async Task CreateAsync(UnitFormModel model, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            HttpMethod.Post,
            "api/units",
            ToRequest(model),
            cancellationToken);
    }

    public async Task UpdateAsync(Guid unitId, UnitFormModel model, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            HttpMethod.Put,
            $"api/units/{unitId}",
            ToRequest(model),
            cancellationToken);
    }

    public async Task DeleteAsync(Guid unitId, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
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

    private static async Task ThrowApiExceptionAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        IReadOnlyDictionary<string, string[]> errors = new Dictionary<string, string[]>();
        try
        {
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ValidationProblemResponse? problem =
                    await response.Content.ReadFromJsonAsync<ValidationProblemResponse>(cancellationToken);
                if (problem?.Errors is not null)
                {
                    errors = problem.Errors;
                }
            }
        }
        finally
        {
            response.Dispose();
        }

        throw new UnitsApiException(response.StatusCode, errors);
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

        HttpResponseMessage response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            await ThrowApiExceptionAsync(response, cancellationToken);
        }

        return response;
    }

    public sealed record UnitsCatalog(bool CanAdd, IReadOnlyList<UnitListItemViewModel> Units);

    public sealed class UnitsApiException(
        HttpStatusCode statusCode,
        IReadOnlyDictionary<string, string[]> validationErrors) : Exception
    {
        public HttpStatusCode StatusCode { get; } = statusCode;

        public IReadOnlyDictionary<string, string[]> ValidationErrors { get; } = validationErrors;
    }

    public sealed record UnitCollectionResponse(CollectionActionsResponse Actions, IReadOnlyList<UnitResponse> Units);

    public sealed record CollectionActionsResponse(bool CanAdd);

    public sealed record UnitResponse(
        Guid UnitId,
        string Name,
        string? ShortName,
        string PluralName,
        string? PluralShortName,
        string Group,
        bool IsReferenceUnit,
        decimal ConversionFactor,
        ItemActionsResponse Actions);

    public sealed record ItemActionsResponse(bool CanView, bool CanEdit, bool CanDelete);

    public sealed record UnitRequest(
        string Name,
        string? ShortName,
        string PluralName,
        string? PluralShortName,
        int Group,
        bool IsReferenceUnit,
        decimal ConversionFactor);

    public sealed record ValidationProblemResponse(Dictionary<string, string[]>? Errors);
}

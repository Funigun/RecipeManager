using System.Net;
using RecipeManager.UI.Features.Units.Models;

namespace RecipeManager.UI.Features.Units.Shared;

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

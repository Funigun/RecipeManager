using RecipeManager.UI.Features.Units.Shared;

namespace RecipeManager.UI.Features.Units.Models;

public sealed record UnitListItemViewModel(
    Guid Id,
    string Name,
    string Group,
    bool IsReferenceUnit,
    decimal ConversionFactor,
    bool CanEdit,
    bool CanDelete)
{
    public static UnitListItemViewModel FromApiResponse(UnitResponse response)
    {
        return new UnitListItemViewModel(
            response.UnitId,
            response.Name,
            response.Group,
            response.IsReferenceUnit,
            response.ConversionFactor,
            response.Actions.CanEdit,
            response.Actions.CanDelete);
    }
}

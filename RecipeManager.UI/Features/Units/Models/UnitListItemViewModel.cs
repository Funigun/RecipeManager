namespace RecipeManager.UI.Features.Units.Models;

public sealed record UnitListItemViewModel(
    Guid Id,
    string Name,
    string Group,
    bool IsReferenceUnit,
    decimal ConversionFactor,
    bool CanEdit,
    bool CanDelete);

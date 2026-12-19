using RecipeManager.UI.Features.Units.Shared;

namespace RecipeManager.UI.Features.Units.Models;

public sealed record UnitsCatalogViewModel(bool CanAdd, IReadOnlyList<UnitListItemViewModel> Units)
{
    public IReadOnlyList<UnitListItemViewModel> UnitsInGroup(string group)
    {
        return Units.Where(unit => string.Equals(unit.Group, group, StringComparison.Ordinal))
                    .ToArray();
    }

    public static UnitsCatalogViewModel FromApiResponse(UnitCollectionResponse response)
    {
        return new UnitsCatalogViewModel(
            response.Actions.CanAdd,
            response.Units.Select(UnitListItemViewModel.FromApiResponse).ToArray());
    }
}

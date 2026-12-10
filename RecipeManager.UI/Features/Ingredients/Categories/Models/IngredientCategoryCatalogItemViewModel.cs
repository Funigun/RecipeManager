using RecipeManager.UI.Features.Ingredients.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients.Categories.Models;

public sealed record IngredientCategoryCatalogItemViewModel(
    Guid Id,
    string Name,
    string Status,
    bool CanEdit,
    bool CanDelete,
    bool CanRestore,
    bool CanHardDelete)
{
    public bool IsInactive => string.Equals(Status, "Inactive", StringComparison.OrdinalIgnoreCase);

    public static IngredientCategoryCatalogItemViewModel FromApiResponse(IngredientCategoryItemResponse response)
    {
        return new(
            response.CategoryId,
            response.Name,
            response.Status,
            response.Actions.CanEdit,
            response.Actions.CanDelete,
            response.Actions.CanRestore,
            response.Actions.CanHardDelete);
    }
}

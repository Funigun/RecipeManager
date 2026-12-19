using RecipeManager.UI.Features.Ingredients.Shared;

namespace RecipeManager.UI.Features.Ingredients.Models;

public sealed record GlobalIngredientCatalogItemViewModel(
    Guid Id,
    string Name,
    string Status,
    Guid PrimaryUnitId,
    string PrimaryUnitName,
    Guid ShoppingListCategoryId,
    string ShoppingListCategoryName,
    string ShoppingListCategoryStatus,
    bool IsReferencedByRecipe,
    bool CanEdit,
    bool CanArchive,
    bool CanPermanentlyDelete)
{
    public bool IsArchived => string.Equals(Status, "Archived", StringComparison.OrdinalIgnoreCase);

    public static GlobalIngredientCatalogItemViewModel FromApiResponse(
        GlobalIngredientCatalogItemResponse response)
    {
        return new(
            response.IngredientId,
            response.Name,
            response.Status,
            response.PrimaryUnitId,
            response.PrimaryUnitName,
            response.ShoppingListCategoryId,
            response.ShoppingListCategoryName,
            response.ShoppingListCategoryStatus,
            response.IsReferencedByRecipe,
            response.Actions.CanEdit,
            response.Actions.CanArchive,
            response.Actions.CanPermanentlyDelete);
    }
}

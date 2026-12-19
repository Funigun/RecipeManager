using RecipeManager.UI.Features.Ingredients.Categories.Shared;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients.Models;

public sealed record GlobalIngredientFilterCategoryOptionViewModel(Guid Id, string Name, bool IsInactive)
{
    public static GlobalIngredientFilterCategoryOptionViewModel FromApiResponse(
        IngredientCategoryOptionResponse response)
    {
        return new GlobalIngredientFilterCategoryOptionViewModel(
            response.Id,
            response.Name,
            string.Equals(response.Status, "Inactive", StringComparison.Ordinal));
    }

    public static GlobalIngredientFilterCategoryOptionViewModel FromApiResponse(
        ShoppingListCategoryOptionResponse response)
    {
        return new GlobalIngredientFilterCategoryOptionViewModel(
            response.Id,
            response.Name,
            string.Equals(response.Status, "Inactive", StringComparison.Ordinal));
    }
}

using RecipeManager.UI.Features.Ingredients.Categories.Shared;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients.Models;

public sealed record GlobalIngredientFilterOptionsViewModel(
    IReadOnlyList<GlobalIngredientFilterCategoryOptionViewModel> ClassificationCategories,
    IReadOnlyList<GlobalIngredientFilterCategoryOptionViewModel> ShoppingListCategories)
{
    public static bool TryFromApiResponses(
        IReadOnlyCollection<IngredientCategoryOptionResponse> classificationResponses,
        IReadOnlyCollection<ShoppingListCategoryOptionResponse> shoppingListResponses,
        out GlobalIngredientFilterOptionsViewModel? viewModel)
    {
        viewModel = null;
        if (classificationResponses.Any(option =>
                option.Id == Guid.Empty ||
                string.IsNullOrWhiteSpace(option.Name) ||
                option.Status is not ("Active" or "Inactive")) ||
            shoppingListResponses.Any(option =>
                option.Id == Guid.Empty ||
                string.IsNullOrWhiteSpace(option.Name) ||
                option.Position < 0 ||
                option.Status is not ("Active" or "Inactive")))
        {
            return false;
        }

        viewModel = new GlobalIngredientFilterOptionsViewModel(
            classificationResponses
                .Select(GlobalIngredientFilterCategoryOptionViewModel.FromApiResponse)
                .ToArray(),
            shoppingListResponses
                .Select(GlobalIngredientFilterCategoryOptionViewModel.FromApiResponse)
                .ToArray());
        return true;
    }
}

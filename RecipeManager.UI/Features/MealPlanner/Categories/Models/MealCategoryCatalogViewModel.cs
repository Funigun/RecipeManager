using RecipeManager.UI.Features.MealPlanner.Categories.Shared;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Models;

public sealed record MealCategoryCatalogViewModel(bool CanAdd, IReadOnlyList<MealCategoryItemViewModel> Items)
{
    public static MealCategoryCatalogViewModel FromApiResponse(MealCategoryCatalogResponse response)
    {
        return new(
            response.Actions.CanAdd,
            response.Items.Select(MealCategoryItemViewModel.FromApiResponse).ToArray());
    }
}

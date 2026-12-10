using RecipeManager.UI.Features.MealPlanner.Categories.Shared;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Models;

public sealed record MealCategoryItemActionsViewModel(bool CanSoftDelete, bool CanRestore, bool CanHardDelete)
{
public static MealCategoryItemActionsViewModel FromApiResponse(MealCategoryItemActionsResponse response)
{
    return new(
        response.CanSoftDelete,
        response.CanRestore,
        response.CanHardDelete);
}
}

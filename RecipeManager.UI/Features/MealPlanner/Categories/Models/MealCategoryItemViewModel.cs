using RecipeManager.UI.Features.MealPlanner.Categories.Shared;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Models;

public sealed record MealCategoryItemViewModel(
    Guid Id,
    string Name,
    string Status,
    bool IsInUse,
    MealCategoryItemActionsViewModel Actions)
{
    public bool IsActive => string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);

    public static MealCategoryItemViewModel FromApiResponse(MealCategoryItemResponse response)
    {
        return new(
            response.Id,
            response.Name,
            response.Status,
            response.IsInUse,
            MealCategoryItemActionsViewModel.FromApiResponse(response.Actions));
    }
}

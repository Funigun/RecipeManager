using RecipeManager.UI.Features.MealPlanner.Categories.Shared;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Models;

public sealed class CreateMealCategoryFormModel
{
    public string Name { get; set; } = string.Empty;

    public CreateMealCategoryRequest ToApiRequest()
    {
        return new(Name);
    }
}

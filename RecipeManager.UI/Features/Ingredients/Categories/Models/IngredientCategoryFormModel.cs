using RecipeManager.UI.Features.Ingredients.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients.Categories.Models;

public sealed class IngredientCategoryFormModel
{
    public string Name { get; set; } = string.Empty;

    public IngredientCategoryRequest ToApiRequest()
    {
        return new(Name);
    }
}

using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed class CreateRecipeCategoryFormModel
{
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public CreateRecipeCategoryRequest ToApiRequest()
    {
        return new(Name.Trim(), Type);
    }
}

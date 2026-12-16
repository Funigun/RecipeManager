using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed class EditRecipeCategoryFormModel
{
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public void SetFromCategory(RecipeCategoryCatalogItemViewModel category)
    {
        Name = category.Name;
        Type = category.TypeId;
    }

    public UpdateRecipeCategoryRequest ToApiRequest()
    {
        return new(Name.Trim(), Type);
    }
}

using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed record RecipeCategoryTypeOptionViewModel(string Id, string Name)
{
    public static RecipeCategoryTypeOptionViewModel FromApiResponse(RecipeCategoryTypeOptionResponse response)
    {
        return new(response.Id, response.Name);
    }
}

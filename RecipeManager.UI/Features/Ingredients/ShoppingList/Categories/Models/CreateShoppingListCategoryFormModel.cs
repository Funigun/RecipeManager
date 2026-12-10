using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;

public sealed class CreateShoppingListCategoryFormModel
{
    public string Name { get; set; } = string.Empty;

    public CreateShoppingListCategoryRequest ToApiRequest()
    {
        return new CreateShoppingListCategoryRequest(Name);
    }
}

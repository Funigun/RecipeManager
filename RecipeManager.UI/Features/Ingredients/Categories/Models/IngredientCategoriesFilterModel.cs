namespace RecipeManager.UI.Features.Ingredients.Categories.Models;

public sealed record IngredientCategoriesFilterModel(
    string Name = "",
    string Status = "all",
    string Order = "asc")
{
    public IngredientCategoriesFilterModel ToggleOrder()
    {
        return this with { Order = Order == "asc" ? "desc" : "asc" };
    }
}

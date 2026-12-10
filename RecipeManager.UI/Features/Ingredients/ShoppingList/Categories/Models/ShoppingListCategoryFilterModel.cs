namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;

public sealed record ShoppingListCategoryFilterModel(string Status = "All")
{
    public string SortBy { get; init; } = "position";

    public string SortOrder { get; init; } = "asc";

    public ShoppingListCategoryFilterModel ToggleNameSort()
    {
        if (SortBy == "name")
        {
            return this with { SortOrder = SortOrder == "asc" ? "desc" : "asc" };
        }

        return this with { SortBy = "name", SortOrder = "asc" };
    }

    public ShoppingListCategoryFilterModel TogglePositionSort()
    {
        if (SortBy == "position")
        {
            return this with { SortOrder = SortOrder == "asc" ? "desc" : "asc" };
        }

        return this with { SortBy = "position", SortOrder = "asc" };
    }
}

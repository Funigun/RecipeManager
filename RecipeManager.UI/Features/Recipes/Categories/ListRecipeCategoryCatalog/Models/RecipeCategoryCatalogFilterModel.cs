namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed record RecipeCategoryCatalogFilterModel(
    string Name = "",
    string Status = "all",
    string SortDirection = "asc")
{
    public RecipeCategoryCatalogFilterModel ToggleSort()
    {
        return this with { SortDirection = SortDirection == "asc" ? "desc" : "asc" };
    }
}

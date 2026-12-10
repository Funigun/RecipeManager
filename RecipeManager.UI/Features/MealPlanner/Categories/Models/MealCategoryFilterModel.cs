namespace RecipeManager.UI.Features.MealPlanner.Categories.Models;

public sealed record MealCategoryFilterModel
{
    public string Name { get; set; } = string.Empty;

    public string Order { get; init; } = "asc";

    public MealCategoryFilterModel ToAppliedFilter()
    {
        return this with { Name = Name.Trim() };
    }

    public MealCategoryFilterModel ToggleOrder()
    {
        return this with { Order = Order == "asc" ? "desc" : "asc" };
    }
}

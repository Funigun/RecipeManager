namespace RecipeManager.UI.Features.Ingredients.Models;

public sealed class GlobalIngredientCatalogFilterModel
{
    public string Name { get; private set; } = string.Empty;

    public string Status { get; private set; } = "active";

    public IReadOnlyList<Guid> ShoppingListCategoryIds { get; private set; } = [];

    public IReadOnlyList<Guid> ClassificationCategoryIds { get; private set; } = [];

    public string SortBy { get; private set; } = "name";

    public string SortDirection { get; private set; } = "asc";

    public void SetName(string name) => Name = name;

    public void SetStatus(string status) => Status = status;

    public void SetShoppingListCategories(IEnumerable<Guid> categoryIds) => ShoppingListCategoryIds = categoryIds.Distinct().ToArray();

    public void SetClassificationCategories(IEnumerable<Guid> categoryIds) => ClassificationCategoryIds = categoryIds.Distinct().ToArray();

    public void ApplySort(string sortBy)
    {
        if (SortBy == sortBy)
        {
            SortDirection = SortDirection == "asc" ? "desc" : "asc";
            return;
        }

        SortBy = sortBy;
        SortDirection = "asc";
    }

    public GlobalIngredientCatalogFilterModel CreateAppliedFilter()
    {
        return new GlobalIngredientCatalogFilterModel
        {
            Name = Name.Trim(),
            Status = Status,
            ShoppingListCategoryIds = ShoppingListCategoryIds,
            ClassificationCategoryIds = ClassificationCategoryIds,
            SortBy = SortBy,
            SortDirection = SortDirection
        };
    }

    public void CopySortFrom(GlobalIngredientCatalogFilterModel source)
    {
        SortBy = source.SortBy;
        SortDirection = source.SortDirection;
    }
}

namespace RecipeManager.Api.Domain.Ingredients;

public static class ShoppingListCategoryCatalog
{
    public static ShoppingListCategory CreateActive(IReadOnlyCollection<ShoppingListCategory> categories, string name)
    {
        int nextPosition = checked(categories.Select(item => item.Position).DefaultIfEmpty(-1).Max() + 1);
        ShoppingListCategory category = ShoppingListCategory.Create(name, nextPosition);
        IEnumerable<ShoppingListCategory> active = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Active)
            .OrderBy(item => item.Position)
            .Append(category);
        IEnumerable<ShoppingListCategory> inactive = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Inactive)
            .OrderBy(item => item.Position);
        Reindex(active.Concat(inactive));
        return category;
    }

    public static void ReorderActive(
        IReadOnlyCollection<ShoppingListCategory> categories,
        ShoppingListCategory category,
        int targetPosition)
    {
        List<ShoppingListCategory> active = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Active)
            .OrderBy(item => item.Position)
            .ToList();
        List<ShoppingListCategory> inactive = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Inactive)
            .OrderBy(item => item.Position)
            .ToList();

        if (category.Status != ShoppingListCategoryStatus.Active || !active.Remove(category))
        {
            throw new InvalidOperationException("Only an active shopping-list category can be reordered.");
        }

        if (targetPosition < 0 || targetPosition > active.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(targetPosition));
        }

        active.Insert(targetPosition, category);
        Reindex(active.Concat(inactive));
    }

    public static void SoftDelete(IReadOnlyCollection<ShoppingListCategory> categories, ShoppingListCategory category)
    {
        category.SoftDelete();

        List<ShoppingListCategory> active = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Active)
            .OrderBy(item => item.Position)
            .ToList();
        List<ShoppingListCategory> inactive = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Inactive && item != category)
            .OrderBy(item => item.Position)
            .ToList();

        Reindex(active.Concat(inactive).Append(category));
    }

    public static void Restore(IReadOnlyCollection<ShoppingListCategory> categories, ShoppingListCategory category)
    {
        category.Restore();

        List<ShoppingListCategory> active = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Active && item != category)
            .OrderBy(item => item.Position)
            .ToList();
        List<ShoppingListCategory> inactive = categories
            .Where(item => item.Status == ShoppingListCategoryStatus.Inactive)
            .OrderBy(item => item.Position)
            .ToList();

        Reindex(active.Append(category).Concat(inactive));
    }

    private static void Reindex(IEnumerable<ShoppingListCategory> categories)
    {
        int position = 0;
        foreach (ShoppingListCategory category in categories)
        {
            category.MoveToPosition(position++);
        }
    }
}

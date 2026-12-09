using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class ShoppingListCategoryCatalogTests
{
    [Fact]
    public void CreateActive_AppendsAfterActiveCategoriesAndBeforeInactiveCategories()
    {
        ShoppingListCategory active = Create("Produce", 0);
        ShoppingListCategory inactive = Create("Dairy", 1, ShoppingListCategoryStatus.Inactive);
        ShoppingListCategory[] categories = [active, inactive];

        ShoppingListCategory created = ShoppingListCategoryCatalog.CreateActive(categories, "Bakery");

        Assert.Equal(1, created.Position);
        Assert.Equal(2, inactive.Position);
        Assert.Equal(ShoppingListCategoryStatus.Active, created.Status);
    }

    [Fact]
    public void ReorderActive_MovesCategoryAndKeepsInactiveRowsLast()
    {
        ShoppingListCategory first = Create("Produce", 0);
        ShoppingListCategory second = Create("Dairy", 1);
        ShoppingListCategory inactive = Create("Bakery", 2, ShoppingListCategoryStatus.Inactive);
        ShoppingListCategory[] categories = [first, second, inactive];

        ShoppingListCategoryCatalog.ReorderActive(categories, second, 0);

        Assert.Equal([second, first, inactive], categories.OrderBy(category => category.Position).ToArray());
        Assert.Equal([0, 1, 2], categories.Select(category => category.Position).Order().ToArray());
    }

    [Fact]
    public void SoftDeleteAndRestore_MoveCategoryBetweenEndOfCatalogGroups()
    {
        ShoppingListCategory active = Create("Produce", 0);
        ShoppingListCategory second = Create("Dairy", 1);
        ShoppingListCategory inactive = Create("Bakery", 2, ShoppingListCategoryStatus.Inactive);
        ShoppingListCategory[] categories = [active, second, inactive];

        ShoppingListCategoryCatalog.SoftDelete(categories, active);

        Assert.Equal([second, inactive, active], categories.OrderBy(category => category.Position).ToArray());
        Assert.Equal(ShoppingListCategoryStatus.Inactive, active.Status);

        ShoppingListCategoryCatalog.Restore(categories, active);

        Assert.Equal([second, active, inactive], categories.OrderBy(category => category.Position).ToArray());
        Assert.Equal(ShoppingListCategoryStatus.Active, active.Status);
        Assert.Equal([0, 1, 2], categories.Select(category => category.Position).Order().ToArray());
    }

    [Fact]
    public void LifecycleTransitions_RejectRepeatedChangesAndNegativePositions()
    {
        ShoppingListCategory category = Create("Produce", 0);

        Assert.Throws<InvalidOperationException>(category.Restore);
        category.SoftDelete();
        Assert.Throws<InvalidOperationException>(category.SoftDelete);
        Assert.Throws<ArgumentOutOfRangeException>(() => category.MoveToPosition(-1));
    }

    private static ShoppingListCategory Create(
        string name,
        int position,
        ShoppingListCategoryStatus status = ShoppingListCategoryStatus.Active)
    {
        ShoppingListCategory category = ShoppingListCategory.Create(name, position);
        if (status == ShoppingListCategoryStatus.Inactive)
        {
            category.SoftDelete();
        }

        return category;
    }
}

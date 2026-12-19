namespace RecipeManager.Api.Features.ShoppingListCategories;

public static class ShoppingListCategoriesGroup
{
    public const string Route = "/api/shopping-list-categories";
    public const string Tag = "Shopping-list Categories";
    public const string OptionsRoute = $"{Route}/options";
    public const string AllOptionsRoute = $"{OptionsRoute}/all";
    public const string ReorderRoute = $"{Route}/order";
    public const string CategoryRoute = $"{Route}/{{categoryId:guid}}";
    public const string RestoreRoute = $"{CategoryRoute}/restore";
    public const string PermanentlyDeleteRoute = $"{CategoryRoute}/permanent";

    public static string CategoryById(Guid categoryId) => $"{Route}/{categoryId}";

    public static string RestoreById(Guid categoryId) => $"{CategoryById(categoryId)}/restore";

    public static string PermanentlyDeleteById(Guid categoryId) => $"{CategoryById(categoryId)}/permanent";
}

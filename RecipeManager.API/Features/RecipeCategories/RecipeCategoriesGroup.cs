namespace RecipeManager.Api.Features.RecipeCategories;

public static class RecipeCategoriesGroup
{
    public const string Route = "/api/recipe-categories";
    public const string Tag = "Recipe Categories";
    public const string CategoryByIdRoute = $"{Route}/{{categoryId}}";
    public const string RestoreCategoryRoute = $"{Route}/{{categoryId}}/restore";
    public const string PermanentlyDeleteCategoryRoute = $"{Route}/{{categoryId}}/permanent";
    public const string OptionsRoute = $"{Route}/options";
    public const string TypesRoute = $"{Route}/types";

    public static string CategoryById(Guid categoryId) => $"{Route}/{categoryId}";

    public static string RestoreCategory(Guid categoryId) => $"{Route}/{categoryId}/restore";

    public static string PermanentlyDeleteCategory(Guid categoryId) => $"{Route}/{categoryId}/permanent";
}

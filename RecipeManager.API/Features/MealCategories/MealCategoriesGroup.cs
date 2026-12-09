namespace RecipeManager.Api.Features.MealCategories;

public static class MealCategoriesGroup
{
    public const string Route = "/api/meal-categories";
    public const string Tag = "Meal Categories";
    public const string MealCategoryByIdRoute = $"{Route}/{{mealCategoryId:guid}}";
    public const string DropdownRoute = $"{Route}/dropdown";
    public const string SoftDeleteRoute = $"{MealCategoryByIdRoute}/soft-delete";
    public const string RestoreRoute = $"{MealCategoryByIdRoute}/restore";

    public static string MealCategoryById(Guid mealCategoryId) => $"{Route}/{mealCategoryId}";

    public static string SoftDelete(Guid mealCategoryId) => $"{MealCategoryById(mealCategoryId)}/soft-delete";

    public static string Restore(Guid mealCategoryId) => $"{MealCategoryById(mealCategoryId)}/restore";
}

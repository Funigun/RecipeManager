namespace RecipeManager.Api.Features.Ingredients;

public static class IngredientsGroup
{
    public const string Route = "/api/ingredient-categories";
    public const string OptionsRoute = $"{Route}/options";
    public const string Tag = "Ingredient Categories";
    public const string CategoryByIdRoute = $"{Route}/{{categoryId}}";
    public const string PermanentCategoryRoute = $"{CategoryByIdRoute}/permanent";
    public const string RestoreCategoryRoute = $"{CategoryByIdRoute}/restore";

    public static string CategoryById(Guid categoryId) => $"{Route}/{categoryId}";
}

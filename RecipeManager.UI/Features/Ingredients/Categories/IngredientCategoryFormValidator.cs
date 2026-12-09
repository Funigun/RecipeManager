namespace RecipeManager.UI.Features.Ingredients.Categories;

internal static class IngredientCategoryFormValidator
{
    public static IngredientCategoryNameValidationError? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return IngredientCategoryNameValidationError.Required;
        }

        return name.Trim().Length > 100
            ? IngredientCategoryNameValidationError.TooLong
            : null;
    }
}

internal enum IngredientCategoryNameValidationError
{
    Required,
    TooLong
}

using Microsoft.Extensions.Localization;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;

public static class CreateShoppingListCategoryValidator
{
    private const int MaximumNameLength = 100;

    public static IReadOnlyList<string> Validate(string? name, IStringLocalizer localizer)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return [localizer["NameRequired"]];
        }

        return name.Length > MaximumNameLength
            ? [localizer["NameTooLong"]]
            : [];
    }
}

using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Ingredients.Categories.Models;

public sealed record IngredientCategoriesQuery(
    IngredientCategoriesFilterModel Filter,
    PageState PageState);

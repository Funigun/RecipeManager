using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Ingredients.Models;

public sealed record GlobalIngredientCatalogQuery(
    GlobalIngredientCatalogFilterModel Filter,
    PageState PageState);

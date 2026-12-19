using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed record RecipeCategoryCatalogQuery(
    RecipeCategoryCatalogFilterModel Filter,
    PageState PageState);

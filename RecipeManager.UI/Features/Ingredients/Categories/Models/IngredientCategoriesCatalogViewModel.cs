using RecipeManager.UI.Features.Ingredients.Categories.Shared;
using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Ingredients.Categories.Models;

public sealed record IngredientCategoriesCatalogViewModel(
    IReadOnlyList<IngredientCategoryCatalogItemViewModel> Categories,
    bool CanAdd,
    PageState PageState)
{
    public static IngredientCategoriesCatalogViewModel FromApiResponse(IngredientCategoriesResponse response)
    {
        return new(
            response.Categories.Select(IngredientCategoryCatalogItemViewModel.FromApiResponse).ToArray(),
            response.Actions.CanAdd,
            new PageState(response.Page, response.PageSize, response.TotalCount));
    }
}

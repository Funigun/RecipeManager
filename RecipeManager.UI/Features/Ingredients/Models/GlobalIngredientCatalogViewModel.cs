using RecipeManager.UI.Features.Ingredients.Shared;
using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Ingredients.Models;

public sealed record GlobalIngredientCatalogViewModel(
    IReadOnlyList<GlobalIngredientCatalogItemViewModel> Ingredients,
    bool CanAdd,
    PageState PageState)
{
    public static GlobalIngredientCatalogViewModel FromApiResponse(
        GlobalIngredientCatalogResponse response)
    {
        return new(
            response.Ingredients.Select(GlobalIngredientCatalogItemViewModel.FromApiResponse).ToArray(),
            response.Actions.CanAdd,
            new PageState(response.Page, response.PageSize, response.TotalCount));
    }
}

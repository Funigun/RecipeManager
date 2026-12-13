using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;
using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed record RecipeCategoryCatalogViewModel(
    IReadOnlyList<RecipeCategoryCatalogItemViewModel> Categories,
    IReadOnlyList<RecipeCategoryTypeOptionViewModel> TypeOptions,
    bool CanAdd,
    int TotalCount,
    PageState PageState)
{
    public static RecipeCategoryCatalogViewModel FromApiResponse(
        RecipeCategoryCatalogResponse response,
        IReadOnlyList<RecipeCategoryTypeOptionResponse> typeOptions)
    {
        Dictionary<string, string> typeNames = typeOptions.ToDictionary(
            option => option.Id,
            option => option.Name,
            StringComparer.OrdinalIgnoreCase);

        return new(
            response.Categories
                .Select(category => RecipeCategoryCatalogItemViewModel.FromApiResponse(category, typeNames))
                .ToArray(),
            typeOptions.Select(RecipeCategoryTypeOptionViewModel.FromApiResponse).ToArray(),
            response.Actions.CanAdd,
            response.TotalCount,
            new PageState(response.Page, response.PageSize, response.TotalCount));
    }
}

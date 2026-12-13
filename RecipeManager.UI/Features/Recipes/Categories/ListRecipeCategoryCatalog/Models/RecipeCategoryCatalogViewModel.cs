using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;
using RecipeManager.UI.Features.Shared.Models;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed class RecipeCategoryCatalogViewModel(
    IReadOnlyList<RecipeCategoryCatalogItemViewModel> categories,
    IReadOnlyList<RecipeCategoryTypeOptionViewModel> typeOptions,
    bool canAdd,
    int totalCount,
    PageState pageState)
{
    public IReadOnlyList<RecipeCategoryCatalogItemViewModel> Categories { get; private set; } = categories;

    public IReadOnlyList<RecipeCategoryTypeOptionViewModel> TypeOptions { get; } = typeOptions;

    public bool CanAdd { get; } = canAdd;

    public int TotalCount { get; } = totalCount;

    public PageState PageState { get; } = pageState;

    public static RecipeCategoryCatalogViewModel FromApiResponse(
        RecipeCategoryCatalogResponse response,
        IReadOnlyList<RecipeCategoryTypeOptionResponse> typeOptions)
    {
        RecipeCategoryTypeOptionViewModel[] typeOptionModels =
            typeOptions.Select(RecipeCategoryTypeOptionViewModel.FromApiResponse).ToArray();

        return new(
            response.Categories
                .Select(category => RecipeCategoryCatalogItemViewModel.FromApiResponse(category, typeOptionModels))
                .ToArray(),
            typeOptionModels,
            response.Actions.CanAdd,
            response.TotalCount,
            new PageState(response.Page, response.PageSize, response.TotalCount));
    }

    public void ReplaceCategory(RecipeCategoryCatalogItemViewModel category)
    {
        RecipeCategoryCatalogItemViewModel[] updatedCategories = Categories.ToArray();
        int index = Array.FindIndex(updatedCategories, item => item.Id == category.Id);
        if (index < 0)
        {
            return;
        }

        updatedCategories[index] = category;
        Categories = updatedCategories;
    }
}

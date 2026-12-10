using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;

public sealed record ShoppingListCategoryCatalogViewModel(
    string Status,
    bool CanAdd,
    bool CanReorder,
    IReadOnlyList<ShoppingListCategoryItemViewModel> Categories)
{
    public static bool TryFromApiResponse(
        IReadOnlyCollection<ShoppingListCategoryResponse> response,
        out IReadOnlyList<ShoppingListCategoryItemViewModel>? viewModels)
    {
        List<ShoppingListCategoryItemViewModel> categories = [];
        foreach (ShoppingListCategoryResponse category in response)
        {
            if (!ShoppingListCategoryItemViewModel.TryFromApiResponse(category, out ShoppingListCategoryItemViewModel? item) ||
                item is null)
            {
                viewModels = null;
                return false;
            }

            categories.Add(item);
        }

        viewModels = categories.OrderBy(category => category.Position).ToArray();
        return true;
    }

    public static bool TryFromApiResponse(
        ShoppingListCategoriesResponse response,
        out ShoppingListCategoryCatalogViewModel? viewModel)
    {
        viewModel = null;
        if (response.Status is not ("All" or "Active" or "Inactive") ||
            response.Actions is null ||
            response.Categories is null)
        {
            return false;
        }

        if (!TryFromApiResponse(response.Categories, out IReadOnlyList<ShoppingListCategoryItemViewModel>? categories) ||
            categories is null)
        {
            return false;
        }

        viewModel = new ShoppingListCategoryCatalogViewModel(
            response.Status,
            response.Actions.CanAdd,
            response.Actions.CanReorder,
            categories);
        return true;
    }
}

public sealed record ShoppingListCategoryItemViewModel(
    Guid Id,
    string Name,
    int Position,
    string Status,
    ShoppingListCategoryActionsViewModel Actions)
{
    public bool IsActive => string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);

    public static bool TryFromApiResponse(
        ShoppingListCategoryResponse response,
        out ShoppingListCategoryItemViewModel? viewModel)
    {
        viewModel = null;
        if (response.Status is not ("Active" or "Inactive") ||
            response.Actions is null ||
            response.Name is null ||
            response.Position < 0)
        {
            return false;
        }

        viewModel = new ShoppingListCategoryItemViewModel(
            response.Id,
            response.Name,
            response.Position,
            response.Status,
            new ShoppingListCategoryActionsViewModel(
                response.Actions.CanReorder,
                response.Actions.CanSoftDelete,
                response.Actions.CanRestore,
                response.Actions.CanPermanentlyDelete));
        return true;
    }
}

public sealed record ShoppingListCategoryActionsViewModel(
    bool CanReorder,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete);

namespace RecipeManager.Api.Features.ShoppingListCategories;

public sealed record ShoppingListCategoryItemActionDto(
    bool CanReorder,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete);

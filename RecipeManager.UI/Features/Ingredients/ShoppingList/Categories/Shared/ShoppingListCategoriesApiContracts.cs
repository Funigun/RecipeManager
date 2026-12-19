namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

public sealed record ShoppingListCategoriesResponse(
    string? Status,
    ShoppingListCategoryCollectionActionsResponse? Actions,
    IReadOnlyList<ShoppingListCategoryResponse>? Categories);

public sealed record ShoppingListCategoryCollectionActionsResponse(bool CanAdd, bool CanReorder);

public sealed record ShoppingListCategoryResponse(
    Guid Id,
    string? Name,
    int Position,
    string? Status,
    ShoppingListCategoryActionsResponse? Actions);

public sealed record ShoppingListCategoryActionsResponse(
    bool CanReorder,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete);

public sealed record ShoppingListCategoryOptionResponse(Guid Id, string Name, int Position, string Status);

public sealed record CreateShoppingListCategoryRequest(string Name);

public sealed record ReorderShoppingListCategoriesRequest(Guid CategoryId, int TargetPosition);

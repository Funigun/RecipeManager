namespace RecipeManager.UI.Features.Ingredients.Shared;

public sealed record GlobalIngredientCatalogResponse(
    GlobalIngredientCollectionActionsResponse Actions,
    IReadOnlyList<GlobalIngredientCatalogItemResponse> Ingredients,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record GlobalIngredientCollectionActionsResponse(bool CanAdd);

public sealed record GlobalIngredientCatalogItemResponse(
    Guid IngredientId,
    string Name,
    string Status,
    Guid PrimaryUnitId,
    string PrimaryUnitName,
    Guid ShoppingListCategoryId,
    string ShoppingListCategoryName,
    string ShoppingListCategoryStatus,
    bool IsReferencedByRecipe,
    GlobalIngredientCatalogItemActionsResponse Actions);

public sealed record GlobalIngredientCatalogItemActionsResponse(
    bool CanEdit,
    bool CanArchive,
    bool CanPermanentlyDelete);

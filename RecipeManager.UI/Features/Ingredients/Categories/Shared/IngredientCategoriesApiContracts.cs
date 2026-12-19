namespace RecipeManager.UI.Features.Ingredients.Categories.Shared;

public sealed record IngredientCategoriesResponse(
    CollectionActionsResponse Actions,
    IReadOnlyList<IngredientCategoryItemResponse> Categories,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record CollectionActionsResponse(bool CanAdd);

public sealed record IngredientCategoryItemResponse(
    Guid CategoryId,
    string Name,
    string Status,
    IngredientCategoryActionsResponse Actions);

public sealed record IngredientCategoryActionsResponse(
    bool CanEdit,
    bool CanDelete,
    bool CanRestore,
    bool CanHardDelete);

public sealed record IngredientCategoryOptionResponse(Guid Id, string Name, string Status);

public sealed record IngredientCategoryRequest(string Name);

namespace RecipeManager.UI.Features.MealPlanner.Categories.Shared;

public sealed record MealCategoryCatalogResponse(
    MealCategoryCollectionActionsResponse Actions,
    IReadOnlyList<MealCategoryItemResponse> Items);

public sealed record MealCategoryCollectionActionsResponse(bool CanAdd);

public sealed record MealCategoryItemResponse(
    Guid Id,
    string Name,
    string Status,
    bool IsInUse,
    MealCategoryItemActionsResponse Actions);

public sealed record MealCategoryItemActionsResponse(
    bool CanView,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanHardDelete);

public sealed record CreateMealCategoryRequest(string Name);

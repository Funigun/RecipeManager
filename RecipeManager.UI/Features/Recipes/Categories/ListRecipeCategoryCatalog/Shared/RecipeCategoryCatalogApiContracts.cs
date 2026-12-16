namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

public sealed record RecipeCategoryCatalogResponse(
    RecipeCategoryCatalogCollectionActionResponse Actions,
    IReadOnlyList<RecipeCategoryCatalogItemResponse> Categories,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record RecipeCategoryCatalogCollectionActionResponse(bool CanAdd);

public sealed record RecipeCategoryCatalogItemResponse(
    Guid Id,
    string Name,
    string Type,
    string Status,
    bool IsInUse,
    RecipeCategoryCatalogItemActionResponse Actions);

public sealed record RecipeCategoryCatalogItemActionResponse(
    bool CanView,
    bool CanEdit,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete);

public sealed record RecipeCategoryTypeOptionResponse(string Id, string Name);

public sealed record CreateRecipeCategoryRequest(string? Name, string? Type);

public sealed record UpdateRecipeCategoryRequest(string? Name, string? Type);

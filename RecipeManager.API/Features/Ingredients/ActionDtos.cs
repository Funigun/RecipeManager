namespace RecipeManager.Api.Features.Ingredients;

public sealed record CollectionActionDto(bool CanAdd);

public sealed record IngredientCategoryItemActionDto(
    bool CanView,
    bool CanEdit,
    bool CanDelete,
    bool CanRestore,
    bool CanHardDelete);

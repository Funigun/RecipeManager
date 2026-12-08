using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Features.MealCategories;

public sealed record MealCategoryCollectionActionDto(bool CanAdd);

public sealed record MealCategoryItemActionDto(bool CanView, bool CanSoftDelete, bool CanRestore, bool CanHardDelete);

public sealed record MealCategoryDto(Guid Id, string Name, string Status, bool IsInUse, MealCategoryItemActionDto Actions)
{
    internal static MealCategoryDto From(MealCategory category, bool isInUse)
    {
        return new MealCategoryDto(
            category.Id.Value,
            category.Name,
            category.Status.ToString(),
            isInUse,
            new MealCategoryItemActionDto(
                true,
                category.Status == MealCategoryStatus.Active,
                category.Status == MealCategoryStatus.SoftDeleted,
                !isInUse));
    }
}

public sealed record MealCategoryOptionDto(Guid Id, string Name);

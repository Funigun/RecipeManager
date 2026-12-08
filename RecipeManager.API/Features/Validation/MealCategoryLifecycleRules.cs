using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Features.Validation;

internal static class MealCategoryLifecycleRules
{
    public static ConflictError? GetSoftDeleteConflict(MealCategory category)
    {
        return category.Status == MealCategoryStatus.SoftDeleted
            ? new ConflictError("Meal category is already soft-deleted.")
            : null;
    }

    public static ConflictError? GetRestoreConflict(MealCategory category)
    {
        return category.Status == MealCategoryStatus.Active
            ? new ConflictError("Meal category is already active.")
            : null;
    }

    public static ConflictError? GetHardDeleteConflict(bool isInUse)
    {
        return isInUse
            ? new ConflictError("Meal category is in use and cannot be hard-deleted.")
            : null;
    }
}

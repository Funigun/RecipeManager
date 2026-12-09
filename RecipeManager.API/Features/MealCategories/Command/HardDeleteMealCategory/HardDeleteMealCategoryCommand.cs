using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.HardDeleteMealCategory;

public sealed record HardDeleteMealCategoryCommand(Guid MealCategoryId);

public sealed class HardDeleteMealCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<HardDeleteMealCategoryCommand> authorizationPolicy)
{
    public async Task<Result<MealCategoryId>> Handle(
        HardDeleteMealCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(command))
        {
            return new AuthorizationError();
        }

        MealCategoryId id = new(command.MealCategoryId);
        MealCategory? category = await dbContext.MealCategories.FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (category is null)
        {
            return new NotFoundError();
        }

        bool isInUse = await dbContext.MealPlans.SelectMany(plan => plan.Entries)
                                                .AnyAsync(entry => entry.MealCategory.Id == category.Id, cancellationToken);

        ConflictError? conflict = MealCategoryLifecycleRules.GetHardDeleteConflict(isInUse);
        if (conflict is not null)
        {
            return conflict;
        }

        dbContext.MealCategories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return category.Id;
    }
}

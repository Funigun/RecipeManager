using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.SoftDeleteMealCategory;

public sealed record SoftDeleteMealCategoryCommand(Guid MealCategoryId);

public sealed class SoftDeleteMealCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<SoftDeleteMealCategoryCommand> authorizationPolicy)
{
    public async Task<Result<MealCategoryDto>> Handle(
        SoftDeleteMealCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(command))
        {
            return new AuthorizationError();
        }

        MealCategoryId id = new(command.MealCategoryId);
        MealCategory? category = await dbContext.MealCategories
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        ConflictError? conflict = MealCategoryLifecycleRules.GetSoftDeleteConflict(category);
        if (conflict is not null)
        {
            return conflict;
        }

        bool isInUse = await dbContext.MealPlans
            .SelectMany(plan => plan.Entries)
            .AnyAsync(entry => entry.MealCategory.Id == category.Id, cancellationToken);

        category.SoftDelete();
        await dbContext.SaveChangesAsync(cancellationToken);

        return MealCategoryDto.From(category, isInUse);
    }
}

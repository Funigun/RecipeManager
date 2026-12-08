using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.SoftDeleteMealCategory;

public sealed class SoftDeleteMealCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<SoftDeleteMealCategoryCommand>
{
    public Task<bool> IsAuthorized(SoftDeleteMealCategoryCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

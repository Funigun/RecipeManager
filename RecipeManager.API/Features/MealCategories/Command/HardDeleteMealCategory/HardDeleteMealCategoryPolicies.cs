using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.HardDeleteMealCategory;

public sealed class HardDeleteMealCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<HardDeleteMealCategoryCommand>
{
    public Task<bool> IsAuthorized(HardDeleteMealCategoryCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

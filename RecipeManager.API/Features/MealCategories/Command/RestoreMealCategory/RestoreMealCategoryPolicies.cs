using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.RestoreMealCategory;

public sealed class RestoreMealCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<RestoreMealCategoryCommand>
{
    public Task<bool> IsAuthorized(RestoreMealCategoryCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

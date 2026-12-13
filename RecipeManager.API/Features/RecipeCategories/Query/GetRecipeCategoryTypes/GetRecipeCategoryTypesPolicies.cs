using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryTypes;

public sealed class GetRecipeCategoryTypesAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<GetRecipeCategoryTypesQuery>
{
    public Task<bool> IsAuthorized(GetRecipeCategoryTypesQuery query)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

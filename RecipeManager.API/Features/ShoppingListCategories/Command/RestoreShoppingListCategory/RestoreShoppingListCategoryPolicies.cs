using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.RestoreShoppingListCategory;

public sealed class RestoreShoppingListCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<RestoreShoppingListCategoryCommand>
{
    public Task<bool> IsAuthorized(RestoreShoppingListCategoryCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

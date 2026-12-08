using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.SoftDeleteShoppingListCategory;

public sealed class SoftDeleteShoppingListCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<SoftDeleteShoppingListCategoryCommand>
{
    public Task<bool> IsAuthorized(SoftDeleteShoppingListCategoryCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

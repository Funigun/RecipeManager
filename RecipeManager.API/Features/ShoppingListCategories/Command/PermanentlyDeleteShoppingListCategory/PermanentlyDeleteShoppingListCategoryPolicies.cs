using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.PermanentlyDeleteShoppingListCategory;

public sealed class PermanentlyDeleteShoppingListCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<PermanentlyDeleteShoppingListCategoryCommand>
{
    public Task<bool> IsAuthorized(PermanentlyDeleteShoppingListCategoryCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

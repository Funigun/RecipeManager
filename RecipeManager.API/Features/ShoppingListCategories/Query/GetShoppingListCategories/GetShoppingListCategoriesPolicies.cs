using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategories;

public sealed class GetShoppingListCategoriesAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<GetShoppingListCategoriesQuery>
{
    public Task<bool> IsAuthorized(GetShoppingListCategoriesQuery query)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class GetShoppingListCategoriesValidationPolicy : BaseValidator<GetShoppingListCategoriesQuery>
{
    private static readonly string[] AllowedStatuses = ["All", "Active", "Inactive"];

    public GetShoppingListCategoriesValidationPolicy()
    {
        RuleFor(query => query.Status)
            .Must(status => status is null || AllowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Status must be All, Active, or Inactive.")
            .WithName("Status");
    }
}

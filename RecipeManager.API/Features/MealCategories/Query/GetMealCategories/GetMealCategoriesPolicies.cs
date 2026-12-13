using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Query.GetMealCategories;

public sealed class GetMealCategoriesAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<GetMealCategoriesQuery>
{
    public Task<bool> IsAuthorized(GetMealCategoriesQuery query)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class GetMealCategoriesValidationPolicy : BaseValidator<GetMealCategoriesQuery>
{
    public GetMealCategoriesValidationPolicy()
    {
        this.ValidateOrdering(
            query => query.Parameters.SortBy,
            query => query.Parameters.SortDirection,
            "name");
    }
}

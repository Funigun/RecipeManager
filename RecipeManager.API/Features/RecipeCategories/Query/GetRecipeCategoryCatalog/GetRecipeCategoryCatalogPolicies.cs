using FluentValidation;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;

public sealed class GetRecipeCategoryCatalogAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<GetRecipeCategoryCatalogQuery>
{
    public Task<bool> IsAuthorized(GetRecipeCategoryCatalogQuery query)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class GetRecipeCategoryCatalogValidationPolicy : BaseValidator<GetRecipeCategoryCatalogQuery>
{
    public GetRecipeCategoryCatalogValidationPolicy()
    {
        RuleFor(query => query.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Status is required.")
            .Must(status => status.Equals("all", StringComparison.OrdinalIgnoreCase)
                 || status.Equals("active", StringComparison.OrdinalIgnoreCase)
                 || status.Equals("inactive", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Status must be all, active, or inactive.")
            .OverridePropertyName("status");

        this.ValidatePagination(
            query => query.Parameters.Page,
            query => query.Parameters.PageSize,
            5,
            10,
            20);
        this.ValidateOrdering(
            query => query.Parameters.SortBy,
            query => query.Parameters.SortDirection,
            "name");
    }
}

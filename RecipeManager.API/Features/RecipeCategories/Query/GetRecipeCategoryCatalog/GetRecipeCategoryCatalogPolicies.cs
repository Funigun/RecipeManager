using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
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

        RuleFor(query => query.Parameters.SortDirection)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort direction is required.")
            .Must(sortDirection => sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                 || sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be asc or desc.")
            .OverridePropertyName("sortDirection");

        RuleFor(query => query.Parameters.Page)
            .Must(page => page > 0)
            .WithMessage("Page must be a positive integer.")
            .OverridePropertyName("page");

        RuleFor(query => query.Parameters.PageSize)
            .Must(pageSize => pageSize is 5 or 10 or 20)
            .WithMessage("Page size must be 5, 10, or 20.")
            .OverridePropertyName("pageSize");

        RuleFor(query => query.Parameters.SortBy)
            .Must(sortBy => sortBy.Equals("name", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort by must be name.")
            .OverridePropertyName("sortBy");
    }
}

using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.GlobalIngredients.Query.GetGlobalIngredientCatalog;

public sealed class GetGlobalIngredientCatalogAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<GetGlobalIngredientCatalogRequest>
{
    public Task<bool> IsAuthorized(GetGlobalIngredientCatalogRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class GetGlobalIngredientCatalogValidationPolicy
    : BaseValidator<GetGlobalIngredientCatalogRequest>
{
    private static readonly string[] AllowedPageSizes = ["5", "10", "25", "50"];

    public GetGlobalIngredientCatalogValidationPolicy()
    {
        RuleFor(request => request.Status)
            .Must(status => status is null
                || status.Equals("all", StringComparison.OrdinalIgnoreCase)
                || status.Equals("active", StringComparison.OrdinalIgnoreCase)
                || status.Equals("archived", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Status must be all, active, or archived.")
            .OverridePropertyName("status");

        RuleFor(request => request.SortBy)
            .Must(sortBy => sortBy is null
                || sortBy.Equals("name", StringComparison.OrdinalIgnoreCase)
                || sortBy.Equals("primaryUnit", StringComparison.OrdinalIgnoreCase)
                || sortBy.Equals("shoppingListCategory", StringComparison.OrdinalIgnoreCase)
                || sortBy.Equals("status", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortBy must be name, primaryUnit, shoppingListCategory, or status.")
            .OverridePropertyName("sortBy");

        RuleFor(request => request.SortDirection)
            .Must(direction => direction is null
                || direction.Equals("asc", StringComparison.OrdinalIgnoreCase)
                || direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be asc or desc.")
            .OverridePropertyName("sortDirection");

        RuleFor(request => request.Page)
            .Must(page => page is null or > 0)
            .WithMessage("Page must be a positive number.")
            .OverridePropertyName("page");

        RuleFor(request => request.PageSize)
            .Must(pageSize => pageSize is null || AllowedPageSizes.Contains(pageSize.Value.ToString()))
            .WithMessage("PageSize must be 5, 10, 25, or 50.")
            .OverridePropertyName("pageSize");
    }
}

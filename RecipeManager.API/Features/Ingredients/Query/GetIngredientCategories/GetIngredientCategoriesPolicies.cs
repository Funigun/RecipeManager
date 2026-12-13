using FluentValidation;
using RecipeManager.Api.Features.Validation;

namespace RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;

public sealed class GetIngredientCategoriesValidationPolicy : BaseValidator<GetIngredientCategoriesRequest>
{
    public GetIngredientCategoriesValidationPolicy()
    {
        RuleFor(request => request.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Status is required.")
            .Must(status => status.Equals("all", StringComparison.OrdinalIgnoreCase)
                 || status.Equals("active", StringComparison.OrdinalIgnoreCase)
                 || status.Equals("inactive", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Status must be all, active, or inactive.")
            .OverridePropertyName("status");

        RuleFor(request => request.Parameters.Page)
            .Must(page => page > 0)
            .WithMessage("Page must be a positive integer.")
            .OverridePropertyName("page");

        RuleFor(request => request.Parameters.PageSize)
            .Must(pageSize => pageSize is 5 or 10 or 20)
            .WithMessage("Page size must be 5, 10, or 20.")
            .OverridePropertyName("pageSize");

        RuleFor(request => request.Parameters.SortDirection)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort direction is required.")
            .Must(sortDirection => sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                 || sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be asc or desc.")
            .OverridePropertyName("sortDirection");

        RuleFor(request => request.Parameters.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort by is required.")
            .Must(sortBy => sortBy.Equals("name", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort by must be name.")
            .OverridePropertyName("sortBy");
    }
}

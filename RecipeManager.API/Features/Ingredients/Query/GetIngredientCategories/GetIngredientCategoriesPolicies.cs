using System.Globalization;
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
            .Must(status => status is not null &&
                (status.Equals("all", StringComparison.OrdinalIgnoreCase)
                 || status.Equals("active", StringComparison.OrdinalIgnoreCase)
                 || status.Equals("inactive", StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Status must be all, active, or inactive.")
            .OverridePropertyName("status");

        RuleFor(request => request.Page)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Page is required.")
            .Must(page => int.TryParse(page, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) && value > 0)
            .WithMessage("Page must be a positive integer.")
            .OverridePropertyName("page");

        RuleFor(request => request.PageSize)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Page size is required.")
            .Must(pageSize =>
                int.TryParse(pageSize, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value is 5 or 10 or 20)
            .WithMessage("Page size must be 5, 10, or 20.")
            .OverridePropertyName("pageSize");

        RuleFor(request => request.SortDirection)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort direction is required.")
            .Must(sortDirection => sortDirection is not null &&
                (sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                 || sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Sort direction must be asc or desc.")
            .OverridePropertyName("sortDirection");
    }
}

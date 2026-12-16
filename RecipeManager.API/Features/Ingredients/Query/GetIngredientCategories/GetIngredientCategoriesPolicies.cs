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

        this.ValidatePagination(
            request => request.Parameters.Page,
            request => request.Parameters.PageSize,
            5,
            10,
            20);
        this.ValidateOrdering(
            request => request.Parameters.SortBy,
            request => request.Parameters.SortDirection,
            "name");
    }
}

using System.Linq.Expressions;
using FluentValidation;

namespace RecipeManager.Api.Features.Validation;

internal static class RequestParametersValidationExtensions
{
    public static void ValidatePagination<T>(
        this AbstractValidator<T> validator,
        Expression<Func<T, int>> pageSelector,
        Expression<Func<T, int>> pageSizeSelector,
        params int[] allowedPageSizes)
    {
        ArgumentNullException.ThrowIfNull(allowedPageSizes);
        if (allowedPageSizes.Length == 0 || allowedPageSizes.Any(pageSize => pageSize <= 0))
        {
            throw new ArgumentException("At least one positive page size is required.", nameof(allowedPageSizes));
        }

        validator.RuleFor(pageSelector)
            .GreaterThan(0)
            .WithMessage("Page must be a positive integer.")
            .OverridePropertyName("page");

        validator.RuleFor(pageSizeSelector)
            .Must(pageSize => allowedPageSizes.Contains(pageSize))
            .WithMessage($"Page size must be one of: {string.Join(", ", allowedPageSizes)}.")
            .OverridePropertyName("pageSize");
    }

    public static void ValidateOrdering<T>(
        this AbstractValidator<T> validator,
        Expression<Func<T, string>> sortBySelector,
        Expression<Func<T, string>> sortDirectionSelector,
        params string[] orderByValues)
    {
        ArgumentNullException.ThrowIfNull(orderByValues);
        if (orderByValues.Length == 0 || orderByValues.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("At least one non-empty order-by value is required.", nameof(orderByValues));
        }

        validator.RuleFor(sortDirectionSelector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort direction is required.")
            .Must(sortDirection => sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                || sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be asc or desc.")
            .OverridePropertyName("sortDirection");

        validator.RuleFor(sortBySelector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort by is required.")
            .Must(sortBy => orderByValues.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Sort by must be one of: {string.Join(", ", orderByValues)}.")
            .OverridePropertyName("sortBy");
    }
}

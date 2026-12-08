using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Features.Validation;

internal static class IngredientCategoryValidationExtensions
{
    public static IRuleBuilderOptions<T, string> ValidateIngredientCategoryName<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Must(name => !string.IsNullOrWhiteSpace(name?.Trim()))
            .WithMessage("Enter a category name.")
            .Must(name => string.IsNullOrWhiteSpace(name) || name.Trim().Length <= IngredientCategoryDomainValidator.CategoryNameMaxLength)
            .WithMessage("Category name must not exceed 100 characters.");
    }

    public static IRuleBuilderOptions<T, string> MustHaveUniqueIngredientCategoryName<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IAppDbContext dbContext,
        Func<T, IngredientCategoryId?> excludedIdSelector,
        string message)
    {
        return ruleBuilder.MustAsync(async (request, name, cancellationToken) =>
        {
            string trimmedName = name.Trim();
            IngredientCategoryId? excludedId = excludedIdSelector(request);

            return !await dbContext.IngredientCategories.AnyAsync(
                category => (excludedId == null || category.Id != excludedId.Value)
                    && EF.Functions.Collate(category.Name.Trim(), "Latin1_General_100_CI_AS") == trimmedName,
                cancellationToken);
        }).WithMessage(message);
    }
}

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Features.Validation;

internal static class MealCategoryValidationExtensions
{
    public static IRuleBuilderOptions<T, string> MustHaveUniqueMealCategoryName<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IAppDbContext dbContext)
    {
        return ruleBuilder
            .MustAsync(async (name, cancellationToken) =>
            {
                string normalizedName = name.Trim().ToLower();
                return !await dbContext.MealCategories.AnyAsync(
                    category => category.Name.ToLower() == normalizedName,
                    cancellationToken);
            })
            .WithMessage("Meal category name must be unique");
    }
}

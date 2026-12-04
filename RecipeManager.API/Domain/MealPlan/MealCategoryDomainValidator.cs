using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.MealPlan;

public sealed class MealCategoryDomainValidator : IDomainModelValidator<MealCategory>
{
    public const int NameMaxLength = 100;

    public void Validate(MealCategory entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > NameMaxLength)
        {
            throw new DomainValidationException("Meal category name is required and must not exceed 100 characters.");
        }
    }
}

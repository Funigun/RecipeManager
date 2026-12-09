using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class IngredientCategoryDomainValidator : IDomainModelValidator<IngredientCategory>
{
    public const int CategoryNameMaxLength = 100;

    public void Validate(IngredientCategory entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > CategoryNameMaxLength)
        {
            throw new DomainValidationException("Ingredient category name is required and must not exceed 100 characters.");
        }

        if (!Enum.IsDefined(entity.Status))
        {
            throw new DomainValidationException("Ingredient category status must be Active or Inactive.");
        }
    }
}

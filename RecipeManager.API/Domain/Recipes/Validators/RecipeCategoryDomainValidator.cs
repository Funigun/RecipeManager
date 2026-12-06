using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Recipes.Validators;

public sealed class RecipeCategoryDomainValidator : IDomainModelValidator<RecipeCategory>
{
    public const int RecipeCategoryNameMaxLength = 100;

    public void Validate(RecipeCategory entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > RecipeCategoryNameMaxLength)
        {
            throw new DomainValidationException("Recipe category name is required and must not exceed 100 characters.");
        }

        if (!Enum.IsDefined(entity.Type))
        {
            throw new DomainValidationException("Recipe category type is invalid.");
        }
    }
}

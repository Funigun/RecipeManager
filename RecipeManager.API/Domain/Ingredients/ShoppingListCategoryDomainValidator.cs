using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class ShoppingListCategoryDomainValidator : IDomainModelValidator<ShoppingListCategory>
{
    public void Validate(ShoppingListCategory entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > IngredientDomainConstraints.CategoryNameMaxLength)
        {
            throw new DomainValidationException("Shopping-list category name is required and must not exceed 100 characters.");
        }

        if (entity.Position < 0)
        {
            throw new DomainValidationException("Shopping-list category position cannot be negative.");
        }

        if (!Enum.IsDefined(entity.Status))
        {
            throw new DomainValidationException("Shopping-list category status is invalid.");
        }
    }
}

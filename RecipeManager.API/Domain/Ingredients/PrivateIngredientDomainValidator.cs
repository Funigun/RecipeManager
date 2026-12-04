using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class PrivateIngredientDomainValidator : IDomainModelValidator<PrivateIngredient>
{
    public void Validate(PrivateIngredient entity)
    {
        if (string.IsNullOrWhiteSpace(entity.OwnerId))
        {
            throw new DomainValidationException("A private ingredient requires an owner.");
        }

        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > IngredientDomainConstraints.NameMaxLength)
        {
            throw new DomainValidationException("Private ingredient name is required and must not exceed 100 characters.");
        }

        if (entity.PreparationRecipe is null && entity.ShoppingListCategory is null)
        {
            throw new DomainValidationException("An ingredient without a preparation recipe requires a shopping-list category.");
        }

        if (entity.MappedGlobalIngredient is not null &&
            entity.PrimaryUnit.Id != entity.MappedGlobalIngredient.PrimaryUnit.Id)
        {
            throw new DomainValidationException("A mapped private ingredient must use its global ingredient's primary unit.");
        }

        if (entity.PreparationRecipe is not null &&
            !string.Equals(entity.OwnerId, entity.PreparationRecipe.OwnerId, StringComparison.Ordinal))
        {
            throw new DomainValidationException("A private ingredient and its preparation recipe must have the same owner.");
        }
    }
}

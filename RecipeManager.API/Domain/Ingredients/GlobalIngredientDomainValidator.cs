using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class GlobalIngredientDomainValidator : IDomainModelValidator<GlobalIngredient>
{
    public void Validate(GlobalIngredient entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > IngredientDomainConstraints.NameMaxLength)
        {
            throw new DomainValidationException("Global ingredient name is required and must not exceed 100 characters.");
        }

        if (entity.PreparationRecipe is null && entity.ShoppingListCategory is null)
        {
            throw new DomainValidationException("An ingredient without a preparation recipe requires a shopping-list category.");
        }

        if (entity.Conversions.Any(conversion =>
            conversion.Ratio <= 0 ||
            conversion.AlternateUnit.Id == entity.PrimaryUnit.Id))
        {
            throw new DomainValidationException("Conversions must be positive and use a unit other than the primary unit.");
        }

        if (entity.Conversions.GroupBy(conversion => conversion.AlternateUnit.Id).Any(group => group.Count() > 1))
        {
            throw new DomainValidationException("Each alternate unit can have only one conversion.");
        }
    }
}

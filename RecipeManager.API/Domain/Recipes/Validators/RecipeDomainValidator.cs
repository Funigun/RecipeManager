using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Recipes.Validators;

public sealed class RecipeDomainValidator : IDomainModelValidator<Recipe>
{
    public const int RecipeTitleMaxLength = 100;

    public const int RecipeDescriptionMaxLength = 500;

    public const int MinimumIngredientsCount = 1;

    public const int MinimumNumberOfServings = 1;

    public const int RecipeStepDescriptionMaxLength = 1000;

    public void Validate(Recipe entity)
    {
        if (string.IsNullOrWhiteSpace(entity.OwnerId))
        {
            throw new DomainValidationException("A recipe requires an owner.");
        }

        if (string.IsNullOrWhiteSpace(entity.Title) || entity.Title.Length > RecipeTitleMaxLength)
        {
            throw new DomainValidationException("Recipe title is required and must not exceed 100 characters.");
        }

        if (entity.Description?.Length > RecipeDescriptionMaxLength)
        {
            throw new DomainValidationException("Recipe description must not exceed 500 characters.");
        }

        if (entity.NumberOfServings < MinimumNumberOfServings || entity.Ingredients.Count < MinimumIngredientsCount)
        {
            throw new DomainValidationException("A recipe requires at least one serving and one ingredient.");
        }

        if (entity.OutputAmount.Amount <= 0)
        {
            throw new DomainValidationException("Recipe output amount must be greater than zero.");
        }

        if (entity.Nutrition.BasisAmount <= 0 ||
            entity.Nutrition.Calories < 0 ||
            entity.Nutrition.Carbohydrates < 0 ||
            entity.Nutrition.Fats < 0 ||
            entity.Nutrition.Proteins < 0)
        {
            throw new DomainValidationException("Recipe nutrition must be complete and non-negative with a positive basis amount.");
        }

        if (entity.Ingredients.Any(ingredient =>
            ingredient.Amount <= 0 ||
            (ingredient.GlobalIngredient is null) == (ingredient.PrivateIngredient is null) ||
            (ingredient.PrivateIngredient is not null &&
             !string.Equals(ingredient.PrivateIngredient.OwnerId, entity.OwnerId, StringComparison.Ordinal))))
        {
            throw new DomainValidationException("Every recipe ingredient requires a positive amount and exactly one global or private ingredient.");
        }

        HashSet<(Guid? GlobalId, Guid? PrivateId)> ingredients = entity.Ingredients
            .Select(ingredient => (
                ingredient.GlobalIngredient?.Id.Value,
                ingredient.PrivateIngredient?.Id.Value))
            .ToHashSet();

        if (ingredients.Count != entity.Ingredients.Count)
        {
            throw new DomainValidationException("Recipe ingredients must be unique.");
        }

        if (!entity.Sections.Any(section => section.Type == Enums.RecipeSectionType.IngredientsPreparation) ||
            !entity.Sections.Any(section => section.Type == Enums.RecipeSectionType.Cooking))
        {
            throw new DomainValidationException("A recipe requires IngredientsPreparation and Cooking sections.");
        }

        if (entity.Sections.GroupBy(section => section.Type).Any(group => group.Count() > 1) ||
            entity.Sections.Any(section =>
                section.Steps.Count == 0 ||
                !section.Steps.Select(step => step.Order).Order().SequenceEqual(Enumerable.Range(1, section.Steps.Count)) ||
                section.Steps.Any(step =>
                    string.IsNullOrWhiteSpace(step.Description) ||
                    step.Description.Length > RecipeStepDescriptionMaxLength ||
                    step.ImageUrl?.Length > 2000)))
        {
            throw new DomainValidationException("Recipe sections and steps must be valid, unique, and consecutively ordered.");
        }

        if (entity.Ingredients.Any(ingredient =>
            entity.PreparedGlobalIngredients.Any(prepared =>
                ingredient.GlobalIngredient is not null && prepared.Id == ingredient.GlobalIngredient.Id) ||
            entity.PreparedPrivateIngredients.Any(prepared =>
                ingredient.PrivateIngredient is not null && prepared.Id == ingredient.PrivateIngredient.Id)))
        {
            throw new DomainValidationException("A preparation recipe cannot contain an ingredient it prepares.");
        }

        if (entity.OutputAmount.Unit.Group != entity.Nutrition.BasisUnit.Group)
        {
            throw new DomainValidationException("Recipe nutrition basis unit must be convertible to the output unit.");
        }

        if (entity.PreparedGlobalIngredients.Any(ingredient =>
            !IsConvertibleToPrimaryUnit(entity.OutputAmount.Unit, ingredient.PrimaryUnit, ingredient)))
        {
            throw new DomainValidationException("Recipe output unit must be convertible to each prepared global ingredient's primary unit.");
        }

        if (entity.PreparedPrivateIngredients.Any(ingredient =>
            !IsConvertibleToPrimaryUnit(
                entity.OutputAmount.Unit,
                ingredient.PrimaryUnit,
                ingredient.MappedGlobalIngredient)))
        {
            throw new DomainValidationException("Recipe output unit must be convertible to each prepared private ingredient's primary unit.");
        }

        if (entity.Dish is not null && !string.Equals(entity.Dish.OwnerId, entity.OwnerId, StringComparison.Ordinal))
        {
            throw new DomainValidationException("A recipe and its dish must have the same owner.");
        }
    }

    private static bool IsConvertibleToPrimaryUnit(
        Units.Unit sourceUnit,
        Units.Unit primaryUnit,
        Ingredients.GlobalIngredient? conversionOwner)
    {
        return sourceUnit.Id == primaryUnit.Id ||
               sourceUnit.Group == primaryUnit.Group ||
               conversionOwner?.Conversions.Any(conversion => conversion.AlternateUnit.Id == sourceUnit.Id) == true;
    }
}

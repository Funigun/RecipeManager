using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.MealPlan;

public sealed class MealPlanDomainValidator : IDomainModelValidator<MealPlan>
{
    public void Validate(MealPlan entity)
    {
        if (string.IsNullOrWhiteSpace(entity.OwnerId))
        {
            throw new DomainValidationException("A meal plan requires an owner.");
        }

        if (entity.Date == default)
        {
            throw new DomainValidationException("A meal plan requires a calendar date.");
        }

        if (entity.Entries.Any(entry =>
            !string.Equals(entry.Dish.OwnerId, entity.OwnerId, StringComparison.Ordinal) ||
            (entry.Recipe is not null && !string.Equals(entry.Recipe.OwnerId, entity.OwnerId, StringComparison.Ordinal)) ||
            (entry.Dish.Recipes.Count > 0 &&
             (entry.Recipe is null ||
              !entry.Dish.Recipes.Any(recipe =>
                  ReferenceEquals(recipe, entry.Recipe) ||
                  (recipe.Id.Value != Guid.Empty && recipe.Id == entry.Recipe.Id)))) ||
            (entry.Dish.Recipes.Count == 0 && entry.Recipe is not null)))
        {
            throw new DomainValidationException("Meal-plan entries must stay within the plan owner and select exactly one associated preparation when required.");
        }
    }
}

using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Recipes;

namespace RecipeManager.Api.Domain.MealPlan;

public sealed class MealPlanEntry
{
    public int Id { get; set; }

    public MealPlan MealPlan { get; set; } = default!;

    public Dish Dish { get; set; } = default!;

    public Recipe? Recipe { get; set; }

    public MealCategory MealCategory { get; set; } = default!;

    private MealPlanEntry()
    {
    }

    public static MealPlanEntry Create(MealPlan mealPlan, Dish dish, MealCategory mealCategory, Recipe? recipe = null)
    {
        if (!string.Equals(mealPlan.OwnerId, dish.OwnerId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A meal plan can only contain dishes owned by the same user.");
        }

        if (dish.Recipes.Count > 0 &&
            (recipe is null || !dish.Recipes.Any(candidate =>
                ReferenceEquals(candidate, recipe) ||
                (candidate.Id.Value != Guid.Empty && candidate.Id == recipe.Id))))
        {
            throw new InvalidOperationException("A dish with preparation recipes requires one associated recipe.");
        }

        if (dish.Recipes.Count == 0 && recipe is not null)
        {
            throw new InvalidOperationException("A standalone dish cannot select a preparation recipe.");
        }

        if (recipe is not null && !string.Equals(mealPlan.OwnerId, recipe.OwnerId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A meal plan can only select recipes owned by the same user.");
        }

        return new()
        {
            MealPlan = mealPlan,
            Dish = dish,
            MealCategory = mealCategory,
            Recipe = recipe
        };
    }
}

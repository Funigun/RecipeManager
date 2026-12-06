using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Domain.Recipes.ValueObjects;

public sealed class RecipeNutrition
{
    public int Calories { get; set; }

    public decimal Carbohydrates { get; set; }

    public decimal Fats { get; set; }

    public decimal Proteins { get; set; }

    public decimal BasisAmount { get; set; }

    public Unit BasisUnit { get; set; } = default!;
}

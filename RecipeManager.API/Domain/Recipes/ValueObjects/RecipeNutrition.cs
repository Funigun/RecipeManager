using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Domain.Recipes.ValueObjects;

public sealed class RecipeNutrition
{
    public int Calories { get; set; }

    public double Carbohydrates { get; set; }

    public double Fats { get; set; }

    public double Proteins { get; set; }

    public int BasisAmount { get; set; }

    public UnitId BasisUnit { get; set; } = default!;
}

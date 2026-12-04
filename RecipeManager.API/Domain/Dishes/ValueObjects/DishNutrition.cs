namespace RecipeManager.Api.Domain.Dishes.ValueObjects;

public sealed class DishNutrition
{
    public int Calories { get; set; }

    public double Carbohydrates { get; set; }

    public double Fats { get; set; }

    public double Proteins { get; set; }
}

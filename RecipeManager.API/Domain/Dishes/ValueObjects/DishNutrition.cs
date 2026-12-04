namespace RecipeManager.Api.Domain.Dishes.ValueObjects;

public sealed class DishNutrition
{
    public int Calories { get; set; }

    public decimal Carbohydrates { get; set; }

    public decimal Fats { get; set; }

    public decimal Proteins { get; set; }
}

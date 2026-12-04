using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class GlobalIngredientConversion
{
    public int Id { get; set; }

    public GlobalIngredient GlobalIngredient { get; set; } = default!;

    public Unit AlternateUnit { get; set; } = default!;

    public decimal Ratio { get; set; }

    private GlobalIngredientConversion()
    {
    }

    public static GlobalIngredientConversion Create(GlobalIngredient ingredient, Unit alternateUnit, decimal ratio)
    {
        return new()
        {
            GlobalIngredient = ingredient,
            AlternateUnit = alternateUnit,
            Ratio = ratio
        };
    }
}

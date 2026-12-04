using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Domain.Recipes;

public sealed class RecipeIngredient
{
    public int Id { get; set; }

    public Recipe Recipe { get; set; } = default!;

    public GlobalIngredient? GlobalIngredient { get; set; }

    public PrivateIngredient? PrivateIngredient { get; set; }

    public Unit Unit { get; set; } = default!;

    public decimal Amount { get; set; }

    private RecipeIngredient()
    {
    }

    public static RecipeIngredient ForGlobal(GlobalIngredient ingredient, Unit unit, decimal amount)
    {
        return new()
        {
            GlobalIngredient = ingredient,
            Unit = unit,
            Amount = amount
        };
    }

    public static RecipeIngredient ForPrivate(PrivateIngredient ingredient, Unit unit, decimal amount)
    {
        return new()
        {
            PrivateIngredient = ingredient,
            Unit = unit,
            Amount = amount
        };
    }
}

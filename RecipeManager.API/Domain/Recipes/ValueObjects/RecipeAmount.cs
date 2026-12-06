using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Recipes.ValueObjects;

public sealed record RecipeAmount
{
    public decimal Amount { get; init; }

    public Unit Unit { get; init; } = default!;

    private RecipeAmount()
    {
    }

    public static RecipeAmount Create(decimal amount, Unit unit)
    {
        return amount <= 0
            ? throw new DomainValidationException("Recipe output amount must be greater than zero.")
            : new()
            {
                Amount = amount,
                Unit = unit
            };
    }
}

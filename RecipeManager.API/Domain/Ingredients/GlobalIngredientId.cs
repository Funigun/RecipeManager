using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public readonly record struct GlobalIngredientId(Guid Value) : IEntityId
{
    public static implicit operator Guid(GlobalIngredientId id) => id.Value;

    public static implicit operator GlobalIngredientId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

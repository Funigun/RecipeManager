using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public readonly record struct PrivateIngredientId(Guid Value) : IEntityId
{
    public static implicit operator Guid(PrivateIngredientId id) => id.Value;

    public static implicit operator PrivateIngredientId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

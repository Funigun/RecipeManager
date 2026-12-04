using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Dishes;

public readonly record struct DishId(Guid Value) : IEntityId
{
    public static implicit operator Guid(DishId id) => id.Value;

    public static implicit operator DishId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

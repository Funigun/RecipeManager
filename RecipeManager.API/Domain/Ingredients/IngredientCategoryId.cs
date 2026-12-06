using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public readonly record struct IngredientCategoryId(Guid Value) : IEntityId
{
    public static implicit operator Guid(IngredientCategoryId id) => id.Value;

    public static implicit operator IngredientCategoryId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

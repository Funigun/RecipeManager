using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public readonly record struct ShoppingListCategoryId(Guid Value) : IEntityId
{
    public static implicit operator Guid(ShoppingListCategoryId id) => id.Value;

    public static implicit operator ShoppingListCategoryId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Recipes;

public readonly record struct RecipeCategoryId(Guid Value) : IEntityId
{
    public static implicit operator Guid(RecipeCategoryId id) => id.Value;

    public static implicit operator RecipeCategoryId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Cookbooks;

public readonly record struct CookbookId(Guid Value) : IEntityId
{
    public static implicit operator Guid(CookbookId id) => id.Value;

    public static implicit operator CookbookId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

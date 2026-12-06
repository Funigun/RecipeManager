using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class ShoppingListCategory : AuditableEntity, IEntity<ShoppingListCategoryId>
{
    public ShoppingListCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Position { get; set; }

    private ShoppingListCategory()
    {
    }

    public static ShoppingListCategory Create(string name, int position)
    {
        return new()
        {
            Name = name,
            Position = position
        };
    }
}

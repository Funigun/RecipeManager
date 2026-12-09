using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class ShoppingListCategory : AuditableEntity, IEntity<ShoppingListCategoryId>
{
    public ShoppingListCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Position { get; private set; }

    public ShoppingListCategoryStatus Status { get; private set; }

    private ShoppingListCategory()
    {
    }

    public static ShoppingListCategory Create(string name, int position)
    {
        return new()
        {
            Name = name,
            Position = position,
            Status = ShoppingListCategoryStatus.Active
        };
    }

    public void MoveToPosition(int position)
    {
        if (position < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(position), "Shopping-list category position cannot be negative.");
        }

        Position = position;
    }

    public void SoftDelete()
    {
        if (Status == ShoppingListCategoryStatus.Inactive)
        {
            throw new InvalidOperationException("Shopping-list category is already inactive.");
        }

        Status = ShoppingListCategoryStatus.Inactive;
    }

    public void Restore()
    {
        if (Status == ShoppingListCategoryStatus.Active)
        {
            throw new InvalidOperationException("Shopping-list category is already active.");
        }

        Status = ShoppingListCategoryStatus.Active;
    }
}

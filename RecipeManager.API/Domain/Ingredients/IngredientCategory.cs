using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class IngredientCategory : AuditableEntity, IEntity<IngredientCategoryId>
{
    public IngredientCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public IngredientCategoryStatus Status { get; private set; }

    private IngredientCategory()
    {
    }

    public static IngredientCategory Create(string name)
    {
        return new()
        {
            Name = name.Trim(),
            Status = IngredientCategoryStatus.Active
        };
    }

    public void Rename(string name)
    {
        Name = name.Trim();
    }

    public void Deactivate()
    {
        if (Status != IngredientCategoryStatus.Active)
        {
            throw new InvalidOperationException("Only an active ingredient category can be deactivated.");
        }

        Status = IngredientCategoryStatus.Inactive;
    }

    public void Restore()
    {
        if (Status != IngredientCategoryStatus.Inactive)
        {
            throw new InvalidOperationException("Only an inactive ingredient category can be restored.");
        }

        Status = IngredientCategoryStatus.Active;
    }
}

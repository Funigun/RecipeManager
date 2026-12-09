using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.MealPlan;

public sealed class MealCategory : AuditableEntity, IEntity<MealCategoryId>
{
    public MealCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public MealCategoryStatus Status { get; private set; }

    private MealCategory()
    {
    }

    public static MealCategory Create(string name)
    {
        return new()
        {
            Name = name.Trim(),
            Status = MealCategoryStatus.Active
        };
    }

    public void SoftDelete()
    {
        if (Status != MealCategoryStatus.Active)
        {
            throw new InvalidOperationException("Only an active meal category can be soft-deleted.");
        }

        Status = MealCategoryStatus.SoftDeleted;
    }

    public void Restore()
    {
        if (Status != MealCategoryStatus.SoftDeleted)
        {
            throw new InvalidOperationException("Only a soft-deleted meal category can be restored.");
        }

        Status = MealCategoryStatus.Active;
    }
}

using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.MealPlan;

public sealed class MealCategory : AuditableEntity, IEntity<MealCategoryId>
{
    public MealCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    private MealCategory()
    {
    }

    public static MealCategory Create(string name)
    {
        return new()
        {
            Name = name
        };
    }
}

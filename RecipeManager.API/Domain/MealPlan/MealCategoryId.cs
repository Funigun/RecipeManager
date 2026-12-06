using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.MealPlan;

public readonly record struct MealCategoryId(Guid Value) : IEntityId
{
    public static implicit operator Guid(MealCategoryId id) => id.Value;

    public static implicit operator MealCategoryId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

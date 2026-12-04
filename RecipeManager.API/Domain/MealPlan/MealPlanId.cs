using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.MealPlan;

public readonly record struct MealPlanId(Guid Value) : IEntityId
{
    public static implicit operator Guid(MealPlanId id) => id.Value;

    public static implicit operator MealPlanId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

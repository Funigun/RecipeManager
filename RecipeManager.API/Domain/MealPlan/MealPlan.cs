using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Dishes;

namespace RecipeManager.Api.Domain.MealPlan;

public sealed class MealPlan : AuditableEntity, IEntity<MealPlanId>
{
    private readonly List<MealPlanEntry> _entries = [];

    public MealPlanId Id { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public IReadOnlyList<MealPlanEntry> Entries => _entries;

    private MealPlan()
    {
    }

    public static MealPlan Create(string ownerId, DateOnly date)
    {
        return new()
        {
            OwnerId = ownerId,
            Date = date
        };
    }

    public void AddEntry(Dish dish, MealCategory mealCategory, Recipes.Recipe? recipe = null) => _entries.Add(MealPlanEntry.Create(this, dish, mealCategory, recipe));
}

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Persistance.Configuration.MealPlanner.Converters;

public sealed class MealCategoryIdConverter : ValueConverter<MealCategoryId, Guid>
{
    public MealCategoryIdConverter()
        : base(id => id.Value, value => new MealCategoryId(value))
    {
    }
}

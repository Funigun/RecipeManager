using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecipeManager.Api.Domain.Dishes;

namespace RecipeManager.Api.Persistance.Configuration.Dishes.Converters;

public sealed class DishIdConverter : ValueConverter<DishId, Guid>
{
    public DishIdConverter() : base(id => id.Value, value => new DishId(value))
    {
    }
}

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients.Converters;

public sealed class GlobalIngredientIdConverter : ValueConverter<GlobalIngredientId, Guid>
{
    public GlobalIngredientIdConverter()
        : base(id => id.Value, value => new GlobalIngredientId(value))
    {
    }
}

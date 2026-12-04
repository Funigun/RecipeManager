using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients.Converters;

public sealed class PrivateIngredientIdConverter : ValueConverter<PrivateIngredientId, Guid>
{
    public PrivateIngredientIdConverter()
        : base(id => id.Value, value => new PrivateIngredientId(value))
    {
    }
}

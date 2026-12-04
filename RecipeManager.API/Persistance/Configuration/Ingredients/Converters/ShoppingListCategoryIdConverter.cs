using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients.Converters;

public sealed class ShoppingListCategoryIdConverter : ValueConverter<ShoppingListCategoryId, Guid>
{
    public ShoppingListCategoryIdConverter()
        : base(id => id.Value, value => new ShoppingListCategoryId(value))
    {
    }
}

using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Persistance;

namespace RecipeManager.Integration.Tests.CoreApi.TestFixtures;

internal static class DatabaseSeeder
{
    public static async Task SeedAsync(this AppDbContext dbContext)
    {
        Unit[] units =
        [
            Unit.Create("Duplicated Name", "TU", "Duplicated Name", "TUs", UnitGroup.Weight, false, 1),
            Unit.Create("Test", "Duplicated Short Name", "Test", "Duplicated Short Name", UnitGroup.Weight, false, 1),
            Unit.Create("To Update", null, "To Update", null, UnitGroup.Weight, false, 1),
            Unit.Create("To Delete", null, "To Delete", null, UnitGroup.Weight, false, 1),
            Unit.Create("Existing Unit", "EU", "Existing Unit", "EU", UnitGroup.Weight, false, 1),
            Unit.Create("Gram", "g,", "Grams", "g", UnitGroup.Weight, true, 1),
            Unit.Create("Mililiter", "ml,", "Mililiters", "ml", UnitGroup.Volume, true, 1),
            Unit.Create("Can", "can,", "Cans", "cans", UnitGroup.Quantity, true, 1),
            Unit.Create("Kilogram", "kg", "Kilograms", "kgs", UnitGroup.Weight, false, 1000),
            Unit.Create("Teaspoon", "tsp", "Teaspoons", "tsps", UnitGroup.Volume, false, 5),
            Unit.Create("Tablespoon", "tbsp", "Tablepoons", "tbsps", UnitGroup.Volume, false, 15),
            Unit.Create("Liter", "l", "Liters", "l", UnitGroup.Volume, false, 1000),
            Unit.Create("Cup", "cup", "Cups", "cups", UnitGroup.Volume, false, 250)
        ];

        dbContext.Units.AddRange(units);
        dbContext.ShoppingListCategories.Add(
            ShoppingListCategory.Create("Test Shopping List Category", 0));
        await dbContext.SaveChangesAsync();
    }
}

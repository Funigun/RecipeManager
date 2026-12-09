using RecipeManager.Api.Domain.Cookbooks;
using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Dishes.ValueObjects;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.Validators;
using RecipeManager.Api.Domain.Recipes.ValueObjects;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class TargetDomainInvariantTests
{
    [Fact]
    public void Ingredient_Without_Preparation_Requires_Shopping_List_Category()
    {
        GlobalIngredient ingredient = GlobalIngredient.Create(
            "Flour",
            CreateUnit(UnitGroup.Weight),
            shoppingListCategory: null);

        Assert.Throws<DomainValidationException>(() => new GlobalIngredientDomainValidator().Validate(ingredient));
    }

    [Fact]
    public void Mapping_Private_Ingredient_Uses_Global_Primary_Unit()
    {
        RecipeManager.Api.Domain.Units.Unit mappedUnit = CreateUnit(UnitGroup.Weight);
        GlobalIngredient globalIngredient = GlobalIngredient.Create(
            "Flour",
            mappedUnit,
            ShoppingListCategory.Create("Produce", 1));
        PrivateIngredient privateIngredient = PrivateIngredient.Create(
            "owner",
            "Flour",
            CreateUnit(UnitGroup.Weight),
            ShoppingListCategory.Create("Produce", 1));

        privateIngredient.MapToGlobal(globalIngredient);

        Assert.Same(mappedUnit, privateIngredient.PrimaryUnit);
        Assert.Same(globalIngredient, privateIngredient.MappedGlobalIngredient);
        new PrivateIngredientDomainValidator().Validate(privateIngredient);
    }

    [Fact]
    public void Recipe_Rejects_Archived_Ingredient_For_New_Use()
    {
        Recipe recipe = CreateRecipe("owner");
        GlobalIngredient ingredient = GlobalIngredient.Create(
            "Flour",
            CreateUnit(UnitGroup.Weight),
            ShoppingListCategory.Create("Baking", 1));
        ingredient.Status = IngredientStatus.Archived;
        RecipeIngredient entry = RecipeIngredient.ForGlobal(ingredient, CreateUnit(UnitGroup.Weight), 1);

        Assert.Throws<InvalidOperationException>(() => recipe.AddIngredient(entry));
    }

    [Fact]
    public void Meal_Plan_Requires_Associated_Preparation_For_Dish_With_Recipes()
    {
        MealPlan mealPlan = MealPlan.Create("owner", new DateOnly(2026, 12, 4));
        Dish dish = Dish.Create("owner", "Soup", "https://example.com/soup.jpg");
        Recipe recipe = CreateRecipe("owner");
        dish.AddRecipe(recipe);

        Assert.Throws<InvalidOperationException>(() =>
            mealPlan.AddEntry(dish, MealCategory.Create("Lunch")));
    }

    [Fact]
    public void Meal_Plan_Rejects_Another_Users_Dish()
    {
        MealPlan mealPlan = MealPlan.Create("owner-a", new DateOnly(2026, 12, 4));
        Dish dish = Dish.Create(
            "owner-b",
            "Snack",
            "https://example.com/snack.jpg",
            new DishNutrition());

        Assert.Throws<InvalidOperationException>(() =>
            mealPlan.AddEntry(dish, MealCategory.Create("Snack")));
    }

    [Fact]
    public void Private_Ingredient_Rejects_Another_Users_Preparation_Recipe()
    {
        Recipe recipe = CreateRecipe("owner-b");

        Assert.Throws<DomainValidationException>(() => PrivateIngredient.Create(
            "owner-a",
            "Sauce",
            CreateUnit(UnitGroup.Volume),
            shoppingListCategory: null,
            preparationRecipe: recipe));
    }

    [Fact]
    public void Unit_Requires_Reference_Conversion_Factor_Of_One()
    {
        RecipeManager.Api.Domain.Units.Unit unit =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", "g", "Grams", "g", UnitGroup.Weight, true, 1000);

        Assert.Throws<DomainValidationException>(() => new UnitDomainValidator().Validate(unit));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Unit_Rejects_Blank_Optional_Short_Name(string shortName)
    {
        RecipeManager.Api.Domain.Units.Unit unit =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", shortName, "Grams", "g", UnitGroup.Weight, true, 1);

        DomainValidationException exception = Assert.Throws<DomainValidationException>(() => new UnitDomainValidator().Validate(unit));

        Assert.Equal(UnitDomainValidator.UnitShortNameValidationMessage, exception.Message);
    }

    [Fact]
    public void Unit_Accepts_Positive_NonReference_Conversion_Factor_With_Two_Decimal_Places()
    {
        RecipeManager.Api.Domain.Units.Unit unit =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", "g", "Grams", "g", UnitGroup.Weight, false, 0.25m);

        new UnitDomainValidator().Validate(unit);
    }

    [Fact]
    public void Unit_Rejects_NonPositive_NonReference_Conversion_Factor()
    {
        RecipeManager.Api.Domain.Units.Unit zeroFactor =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", "g", "Grams", "g", UnitGroup.Weight, false, 0);
        RecipeManager.Api.Domain.Units.Unit negativeFactor =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", "g", "Grams", "g", UnitGroup.Weight, false, -0.25m);

        Assert.Throws<DomainValidationException>(() => new UnitDomainValidator().Validate(zeroFactor));
        Assert.Throws<DomainValidationException>(() => new UnitDomainValidator().Validate(negativeFactor));
    }

    [Fact]
    public void Unit_Rejects_Conversion_Factor_With_More_Than_Two_Decimal_Places()
    {
        RecipeManager.Api.Domain.Units.Unit unit =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", "g", "Grams", "g", UnitGroup.Weight, false, 0.123m);

        Assert.Throws<DomainValidationException>(() => new UnitDomainValidator().Validate(unit));
    }

    [Fact]
    public void Recipe_Category_Rejects_Unknown_Type()
    {
        RecipeCategory category = RecipeCategory.Create("Cuisine", (RecipeCategoryType)99);

        Assert.Throws<DomainValidationException>(() => new RecipeCategoryDomainValidator().Validate(category));
    }

    [Fact]
    public void Ingredient_Category_Requires_A_Name()
    {
        IngredientCategory category = IngredientCategory.Create(string.Empty);

        Assert.Throws<DomainValidationException>(() => new IngredientCategoryDomainValidator().Validate(category));
    }

    [Fact]
    public void Ingredient_Category_Trims_Name_And_Tracks_Lifecycle()
    {
        IngredientCategory category = IngredientCategory.Create("  Vegetables  ");

        Assert.Equal("Vegetables", category.Name);
        Assert.Equal(IngredientCategoryStatus.Active, category.Status);

        category.Deactivate();
        Assert.Equal(IngredientCategoryStatus.Inactive, category.Status);
        category.Restore();
        Assert.Equal(IngredientCategoryStatus.Active, category.Status);
    }

    [Fact]
    public void Ingredient_Category_Rejects_Invalid_Lifecycle_Transitions()
    {
        IngredientCategory category = IngredientCategory.Create("Vegetables");

        Assert.Throws<InvalidOperationException>(category.Restore);
        category.Deactivate();
        Assert.Throws<InvalidOperationException>(category.Deactivate);
    }

    [Fact]
    public void Ingredients_Keep_Assignments_But_Reject_Inactive_Categories()
    {
        IngredientCategory activeCategory = IngredientCategory.Create("Vegetables");
        GlobalIngredient globalIngredient = GlobalIngredient.Create(
            "Carrot",
            CreateUnit(UnitGroup.Weight),
            ShoppingListCategory.Create("Produce", 1));
        PrivateIngredient privateIngredient = PrivateIngredient.Create(
            "owner",
            "Carrot",
            CreateUnit(UnitGroup.Weight),
            ShoppingListCategory.Create("Produce", 1));

        globalIngredient.AddCategory(activeCategory);
        privateIngredient.AddCategory(activeCategory);
        activeCategory.Deactivate();

        Assert.Single(globalIngredient.Categories);
        Assert.Single(privateIngredient.Categories);
        Assert.Throws<InvalidOperationException>(() => globalIngredient.AddCategory(activeCategory));
        Assert.Throws<InvalidOperationException>(() => privateIngredient.AddCategory(activeCategory));
    }

    [Fact]
    public void Cookbook_Category_Rejects_Nesting_Deeper_Than_Five_Levels()
    {
        Cookbook cookbook = Cookbook.Create("owner", "Cookbook", "Description", null, []);
        CookbookCategory? parent = null;
        CookbookCategory deepestCategory = default!;
        for (int level = 6; level >= 1; level--)
        {
            CookbookCategory category = CookbookCategory.Create(
                $"Level {level}",
                cookbook,
                parent is null ? [] : [parent],
                []);
            deepestCategory = parent is null ? category : deepestCategory;
            parent = category;
        }

        Assert.Throws<DomainValidationException>(() => new CookbookCategoryDomainValidator().Validate(deepestCategory));
    }

    private static Recipe CreateRecipe(string ownerId)
    {
        RecipeManager.Api.Domain.Units.Unit unit = CreateUnit(UnitGroup.Weight);
        return Recipe.Create(
            ownerId,
            "Recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            new RecipeNutrition
            {
                Calories = 1,
                Carbohydrates = 1,
                Fats = 1,
                Proteins = 1,
                BasisAmount = 1,
                BasisUnit = unit
            });
    }

    private static RecipeManager.Api.Domain.Units.Unit CreateUnit(UnitGroup group)
    {
        RecipeManager.Api.Domain.Units.Unit unit =
            RecipeManager.Api.Domain.Units.Unit.Create("Gram", "g", "Grams", "g", group, true, 1);
        unit.Id = UnitId();
        return unit;
    }

    private static UnitId UnitId() => Guid.CreateVersion7();
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Persistance;

namespace RecipeManager.Architecture.Tests.CoreApi;

[Trait("Core.Api", "Persistence")]
public sealed class DomainPersistenceModelTests
{
    [Fact]
    public void Target_Domain_Should_Be_Registered_With_Relational_Navigations()
    {
        using AppDbContext dbContext = CreateDbContext();
        IModel model = dbContext.Model;

        Assert.NotNull(model.FindEntityType(typeof(GlobalIngredient)));
        Assert.NotNull(model.FindEntityType(typeof(PrivateIngredient)));
        Assert.NotNull(model.FindEntityType(typeof(IngredientCategory)));
        Assert.NotNull(model.FindEntityType(typeof(ShoppingListCategory)));
        Assert.NotNull(model.FindEntityType(typeof(Recipe)));
        Assert.NotNull(model.FindEntityType(typeof(RecipeIngredient)));
        Assert.NotNull(model.FindEntityType(typeof(Dish)));
        Assert.NotNull(model.FindEntityType(typeof(MealPlan)));
        Assert.NotNull(model.FindEntityType(typeof(MealPlanEntry)));
        Assert.NotNull(model.FindEntityType(typeof(MealCategory)));

        IEntityType globalIngredient = model.FindEntityType(typeof(GlobalIngredient))!;
        Assert.NotNull(globalIngredient.FindNavigation(nameof(GlobalIngredient.PrimaryUnit)));
        Assert.NotNull(globalIngredient.FindSkipNavigation(nameof(GlobalIngredient.Categories)));
        Assert.NotNull(globalIngredient.FindNavigation(nameof(GlobalIngredient.Conversions)));
        Assert.DoesNotContain(globalIngredient.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(Recipe));
        Assert.Null(globalIngredient.FindProperty("PrimaryUnitId")!.PropertyInfo);

        IEntityType privateIngredient = model.FindEntityType(typeof(PrivateIngredient))!;
        Assert.NotNull(privateIngredient.FindNavigation(nameof(PrivateIngredient.PreparationRecipe)));

        IEntityType recipeIngredient = model.FindEntityType(typeof(RecipeIngredient))!;
        Assert.Contains(recipeIngredient.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(GlobalIngredient) &&
            foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
        Assert.Contains(recipeIngredient.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(PrivateIngredient) &&
            foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
        Assert.All(
            recipeIngredient.GetForeignKeys().SelectMany(foreignKey => foreignKey.Properties),
            property => Assert.Null(property.PropertyInfo));

        string script = dbContext.Database.GenerateCreateScript();
        Assert.Contains("CK_GlobalIngredient_ShoppingListCategory", script, StringComparison.Ordinal);
        Assert.Contains("[ShoppingListCategoryId] IS NOT NULL", script, StringComparison.Ordinal);
    }

    [Fact]
    public void Ingredient_Category_Status_And_Assignment_Relationships_Are_Persisted_Safely()
    {
        using AppDbContext dbContext = CreateDbContext();
        IEntityType category = dbContext.Model.FindEntityType(typeof(IngredientCategory))!;

        Assert.Equal(typeof(IngredientCategoryStatus), category.FindProperty(nameof(IngredientCategory.Status))!.ClrType);
        Assert.Contains(category.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(["NormalizedName"]));

        string script = dbContext.Database.GenerateCreateScript();
        Assert.Contains("Latin1_General_100_CI_AS", script, StringComparison.Ordinal);
        Assert.Contains("NormalizedName", script, StringComparison.Ordinal);
        Assert.Contains("CK_IngredientCategory_Status", script, StringComparison.Ordinal);

        IEntityType globalIngredient = dbContext.Model.FindEntityType(typeof(GlobalIngredient))!;
        IEntityType privateIngredient = dbContext.Model.FindEntityType(typeof(PrivateIngredient))!;
        ISkipNavigation globalCategories = globalIngredient.FindSkipNavigation(nameof(GlobalIngredient.Categories))!;
        ISkipNavigation privateCategories = privateIngredient.FindSkipNavigation(nameof(PrivateIngredient.Categories))!;
        Assert.Equal(typeof(IngredientCategory), globalCategories.TargetEntityType.ClrType);
        Assert.Equal(typeof(IngredientCategory), privateCategories.TargetEntityType.ClrType);
        Assert.Contains(globalCategories.JoinEntityType.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(IngredientCategory) &&
            foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
        Assert.Contains(privateCategories.JoinEntityType.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(IngredientCategory) &&
            foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
        Assert.DoesNotContain(category.GetReferencingForeignKeys(), foreignKey =>
            foreignKey.DeclaringEntityType.ClrType == typeof(GlobalIngredient) ||
            foreignKey.DeclaringEntityType.ClrType == typeof(PrivateIngredient));
    }

    [Fact]
    public void Planning_Model_Should_Use_Date_Only_Dishes_And_One_Plan_Per_User_Day()
    {
        using AppDbContext dbContext = CreateDbContext();
        IModel model = dbContext.Model;

        IEntityType mealPlan = model.FindEntityType(typeof(MealPlan))!;
        Assert.Equal(typeof(DateOnly), mealPlan.FindProperty(nameof(MealPlan.Date))!.ClrType);
        Assert.Contains(mealPlan.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(property => property.Name)
                 .SequenceEqual([nameof(MealPlan.OwnerId), nameof(MealPlan.Date)]));

        IEntityType entry = model.FindEntityType(typeof(MealPlanEntry))!;
        Assert.Contains(entry.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(Dish));
        Assert.Contains(entry.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(Recipe));
        Assert.Contains(entry.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(MealCategory));
    }

    [Fact]
    public void Obsolete_Ingredient_Shapes_Should_Not_Be_Persisted()
    {
        using AppDbContext dbContext = CreateDbContext();

        Type[] persistedTypes = dbContext.Model.GetEntityTypes()
                                         .Select(entity => entity.ClrType)
                                         .ToArray();

        Assert.DoesNotContain(persistedTypes, type =>
            type.Name is "Ingredient" or "IngredientPackage" or "IngredientUnitConvertion" or "NutritionalValue");
    }

    [Fact]
    public void Target_Domain_Should_Generate_Relational_Schema()
    {
        using AppDbContext dbContext = CreateDbContext();

        string script = dbContext.Database.GenerateCreateScript();

        Assert.Contains("[GlobalIngredient]", script, StringComparison.Ordinal);
        Assert.Contains("[PrivateIngredient]", script, StringComparison.Ordinal);
        Assert.Contains("[ShoppingListCategory]", script, StringComparison.Ordinal);
        Assert.Contains("[Dish]", script, StringComparison.Ordinal);
        Assert.Contains("[MealPlanEntry]", script, StringComparison.Ordinal);
        Assert.Contains("CK_RecipeIngredient_ExactlyOneIngredient", script, StringComparison.Ordinal);
    }

    [Fact]
    public void Strong_Ids_Should_Be_Record_Structs()
    {
        Type[] idTypes = typeof(GlobalIngredient).Assembly.GetTypes()
            .Where(type => type != typeof(IEntityId) && typeof(IEntityId).IsAssignableFrom(type))
            .ToArray();

        Assert.NotEmpty(idTypes);
        Assert.All(idTypes, type => Assert.True(type.IsValueType, $"{type.Name} must be a record struct."));

        Assert.True(HasKeyValueGenerator(typeof(GlobalIngredient)));
        Assert.True(HasKeyValueGenerator(typeof(Recipe)));
        Assert.True(HasKeyValueGenerator(typeof(Dish)));
    }

    private static AppDbContext CreateDbContext()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=localhost;Database=RecipeManagerModelTest;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new(options);
    }

    private static bool HasKeyValueGenerator(Type entityType)
    {
        using AppDbContext dbContext = CreateDbContext();
        IKey primaryKey = dbContext.Model.FindEntityType(entityType)!.FindPrimaryKey()!;
        return primaryKey.Properties[0].GetValueGeneratorFactory() is not null;
    }
}

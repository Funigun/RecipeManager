using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RecipeManager.Api.Domain.Cookbooks;
using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Unit> Units { get; set; }

    DbSet<RecipeCategory> RecipeCategories { get; set; }

    DbSet<Recipe> Recipes { get; set; }

    DbSet<IngredientCategory> IngredientCategories { get; set; }

    DbSet<GlobalIngredient> GlobalIngredients { get; set; }

    DbSet<PrivateIngredient> PrivateIngredients { get; set; }

    DbSet<ShoppingListCategory> ShoppingListCategories { get; set; }

    DbSet<CookbookCategory> CookbookCategories { get; set; }

    DbSet<Cookbook> Cookbooks { get; set; }

    DbSet<MealPlan> MealPlans { get; set; }

    DbSet<MealCategory> MealCategories { get; set; }

    DbSet<Dish> Dishes { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    Task<IDbContextTransaction> BeginTransaction(CancellationToken cancellationToken);

    Task CommitTransaction(CancellationToken cancellationToken);

    Task RollbackTransaction(CancellationToken cancellationToken);
}

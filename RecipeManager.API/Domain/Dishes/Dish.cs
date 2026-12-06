using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Dishes.ValueObjects;
using RecipeManager.Api.Domain.Recipes;

namespace RecipeManager.Api.Domain.Dishes;

public sealed class Dish : AuditableEntity, IEntity<DishId>
{
    private readonly List<Recipe> _recipes = [];

    public DishId Id { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public DishNutrition? Nutrition { get; set; }

    public IReadOnlyList<Recipe> Recipes => _recipes;

    private Dish()
    {
    }

    public static Dish Create(string ownerId, string name, string imageUrl, DishNutrition? nutrition = null)
    {
        return new()
        {
            OwnerId = ownerId,
            Name = name,
            ImageUrl = imageUrl,
            Nutrition = nutrition
        };
    }

    public void AddRecipe(Recipe recipe)
    {
        if (!string.Equals(OwnerId, recipe.OwnerId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A dish can only use recipes owned by the same user.");
        }

        if (recipe.Dish is not null && !ReferenceEquals(recipe.Dish, this))
        {
            throw new InvalidOperationException("A recipe can belong to only one dish.");
        }

        _recipes.Add(recipe);
        recipe.Dish = this;
    }
}

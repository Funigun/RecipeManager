using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.ValueObjects;

namespace RecipeManager.Api.Domain.Recipes;

public sealed class Recipe : AuditableEntity, IEntity<RecipeId>
{
    private readonly List<RecipeIngredient> _ingredients = [];
    private readonly List<RecipeSection> _sections = [];
    private readonly List<RecipeCategory> _categories = [];
    private readonly List<GlobalIngredient> _preparedGlobalIngredients = [];
    private readonly List<PrivateIngredient> _preparedPrivateIngredients = [];

    public RecipeId Id { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public string? VideoUrl { get; set; }

    public RecipeDifficulty Difficulty { get; set; }

    public byte NumberOfServings { get; set; }

    public RecipeAmount OutputAmount { get; set; } = default!;

    public RecipeNutrition Nutrition { get; set; } = default!;

    public Dish? Dish { get; set; }

    public IReadOnlyList<RecipeIngredient> Ingredients => _ingredients;

    public IReadOnlyList<RecipeSection> Sections => _sections;

    public IReadOnlyList<RecipeCategory> Categories => _categories;

    public IReadOnlyList<GlobalIngredient> PreparedGlobalIngredients => _preparedGlobalIngredients;

    public IReadOnlyList<PrivateIngredient> PreparedPrivateIngredients => _preparedPrivateIngredients;

    private Recipe()
    {
    }

    public static Recipe Create(
        string ownerId,
        string title,
        RecipeAmount outputAmount,
        byte numberOfServings,
        RecipeDifficulty difficulty,
        RecipeNutrition nutrition,
        string? description = null,
        string? imageUrl = null,
        string? videoUrl = null)
    {
        return new()
        {
            OwnerId = ownerId,
            Title = title,
            OutputAmount = outputAmount,
            NumberOfServings = numberOfServings,
            Difficulty = difficulty,
            Nutrition = nutrition,
            Description = description,
            ImageUrl = imageUrl,
            VideoUrl = videoUrl
        };
    }

    public void AddIngredient(RecipeIngredient ingredient)
    {
        if ((ingredient.GlobalIngredient is null) == (ingredient.PrivateIngredient is null))
        {
            throw new InvalidOperationException("A new recipe ingredient requires one loaded global or private ingredient.");
        }

        if (ingredient.GlobalIngredient?.Status == IngredientStatus.Archived ||
            ingredient.PrivateIngredient?.Status == IngredientStatus.Archived)
        {
            throw new InvalidOperationException("Archived ingredients cannot be added to recipes.");
        }

        if (ingredient.PrivateIngredient is not null &&
            !string.Equals(OwnerId, ingredient.PrivateIngredient.OwnerId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A recipe can only use its owner's private ingredients.");
        }

        ingredient.Recipe = this;
        _ingredients.Add(ingredient);
    }

    public void AddSection(RecipeSection section) => _sections.Add(section);

    public void AddCategory(RecipeCategory category) => _categories.Add(category);
}

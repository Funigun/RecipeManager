using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class GlobalIngredient : AuditableEntity, IEntity<GlobalIngredientId>
{
    private readonly List<IngredientCategory> _categories = [];
    private readonly List<GlobalIngredientConversion> _conversions = [];

    public GlobalIngredientId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public IngredientStatus Status { get; set; }

    public Unit PrimaryUnit { get; set; } = default!;

    public ShoppingListCategory? ShoppingListCategory { get; set; }

    public Recipe? PreparationRecipe { get; set; }

    public IReadOnlyList<IngredientCategory> Categories => _categories;

    public IReadOnlyList<GlobalIngredientConversion> Conversions => _conversions;

    private GlobalIngredient()
    {
    }

    public static GlobalIngredient Create(string name, Unit primaryUnit, ShoppingListCategory? shoppingListCategory, Recipe? preparationRecipe = null)
    {
        return new()
        {
            Name = name,
            PrimaryUnit = primaryUnit,
            ShoppingListCategory = shoppingListCategory,
            PreparationRecipe = preparationRecipe,
            Status = IngredientStatus.Active
        };
    }

    public void AddCategory(IngredientCategory category)
    {
        if (category.Status != IngredientCategoryStatus.Active)
        {
            throw new InvalidOperationException("Inactive ingredient categories cannot be assigned.");
        }

        _categories.Add(category);
    }

    public void AddConversion(Unit alternateUnit, decimal ratio) => _conversions.Add(GlobalIngredientConversion.Create(this, alternateUnit, ratio));

}

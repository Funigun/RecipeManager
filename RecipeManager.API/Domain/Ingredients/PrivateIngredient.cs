using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Ingredients;

public sealed class PrivateIngredient : AuditableEntity, IEntity<PrivateIngredientId>
{
    private readonly List<IngredientCategory> _categories = [];

    public PrivateIngredientId Id { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public IngredientStatus Status { get; set; }

    public Unit PrimaryUnit { get; set; } = default!;

    public GlobalIngredient? MappedGlobalIngredient { get; set; }

    public ShoppingListCategory? ShoppingListCategory { get; set; }

    public Recipe? PreparationRecipe { get; set; }

    public IReadOnlyList<IngredientCategory> Categories => _categories;

    private PrivateIngredient()
    {
    }

    public static PrivateIngredient Create(string ownerId, string name, Unit primaryUnit, ShoppingListCategory? shoppingListCategory, Recipe? preparationRecipe = null)
    {
        if (preparationRecipe is not null &&
            !string.Equals(ownerId, preparationRecipe.OwnerId, StringComparison.Ordinal))
        {
            throw new DomainValidationException("A private ingredient can only use its owner's preparation recipe.");
        }

        return new()
        {
            OwnerId = ownerId,
            Name = name,
            PrimaryUnit = primaryUnit,
            ShoppingListCategory = shoppingListCategory,
            PreparationRecipe = preparationRecipe,
            Status = IngredientStatus.Active
        };
    }

    public static PrivateIngredient Create(string ownerId, string name, GlobalIngredient mappedGlobalIngredient, ShoppingListCategory? shoppingListCategory, Recipe? preparationRecipe = null)
    {
        PrivateIngredient ingredient = Create(
            ownerId,
            name,
            mappedGlobalIngredient.PrimaryUnit,
            shoppingListCategory,
            preparationRecipe);

        ingredient.MappedGlobalIngredient = mappedGlobalIngredient;
        return ingredient;
    }

    public void MapToGlobal(GlobalIngredient globalIngredient)
    {
        MappedGlobalIngredient = globalIngredient;
        PrimaryUnit = globalIngredient.PrimaryUnit;
    }

    public void AddCategory(IngredientCategory category)
    {
        if (category.Status != IngredientCategoryStatus.Active)
        {
            throw new InvalidOperationException("Inactive ingredient categories cannot be assigned.");
        }

        _categories.Add(category);
    }
}

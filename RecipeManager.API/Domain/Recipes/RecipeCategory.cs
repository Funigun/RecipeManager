using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Recipes.Enums;

namespace RecipeManager.Api.Domain.Recipes;

public sealed class RecipeCategory : AuditableEntity, IEntity<RecipeCategoryId>
{
    public RecipeCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public RecipeCategoryType Type { get; set; }

    public RecipeCategoryStatus Status { get; set; } = RecipeCategoryStatus.Active;

    private RecipeCategory()
    {
    }

    public static RecipeCategory Create(string name, RecipeCategoryType type)
    {
        return new()
        {
            Name = name,
            Type = type
        };
    }

    public void Update(string name, RecipeCategoryType type)
    {
        Name = name;
        Type = type;
    }
}

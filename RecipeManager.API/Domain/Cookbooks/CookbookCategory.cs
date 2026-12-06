using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Recipes;

namespace RecipeManager.Api.Domain.Cookbooks;

public sealed class CookbookCategory : AuditableEntity, IEntity<CookbookCategoryId>
{
    private readonly List<CookbookCategory> _subcategories = [];
    private readonly List<Recipe> _recipes = [];

    public CookbookCategoryId Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Cookbook Cookbook { get; set; } = default!;

    public CookbookCategory? Parent { get; set; }

    public IReadOnlyList<CookbookCategory> Subcategories => _subcategories;

    public IReadOnlyList<Recipe> Recipes => _recipes;

    private CookbookCategory()
    {
    }

    public static CookbookCategory Create(string name, Cookbook cookbook, IEnumerable<CookbookCategory> subcategories, IEnumerable<Recipe> recipes)
    {
        CookbookCategory category = new()
        {
            Name = name,
            Cookbook = cookbook
        };
        foreach (CookbookCategory subcategory in subcategories)
        {
            subcategory.Parent = category;
            category._subcategories.Add(subcategory);
        }

        category._recipes.AddRange(recipes);
        return category;
    }
}

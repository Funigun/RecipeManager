using RecipeManager.UI.Features.Ingredients.Categories.Shared;
using RecipeManager.UI.Features.Ingredients.Shared;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

namespace RecipeManager.UI.Features.Ingredients;

public static class DependencyInjection
{
    public static IServiceCollection AddIngredients(this IServiceCollection services)
    {
        services.AddScoped<IngredientCategoriesApiClient>();
        services.AddScoped<ShoppingListCategoriesApiClient>();
        services.AddScoped<GlobalIngredientsApiClient>();
        services.AddScoped<IngredientCategoryApiPolicies>();
        services.AddScoped<ShoppingListCategoryApiPolicies>();
        services.AddScoped<GlobalIngredientCatalogApiPolicies>();

        return services;
    }
}

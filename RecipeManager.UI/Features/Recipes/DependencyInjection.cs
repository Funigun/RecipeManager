using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes;

public static class DependencyInjection
{
    public static IServiceCollection AddRecipes(this IServiceCollection services)
    {
        services.AddScoped<RecipeCategoryCatalogApiClient>();
        services.AddScoped<RecipeCategoryCatalogApiPolicies>();

        return services;
    }
}

using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes;

public static class DependencyInjection
{
    public static IServiceCollection AddRecipes(this IServiceCollection services, Uri appBaseAddress)
    {
        Uri coreApiBaseAddress = new(appBaseAddress, "_api/recipe-manager-api/");
        services.AddScoped(serviceProvider => new RecipeCategoryCatalogApiClient(
            new HttpClient { BaseAddress = coreApiBaseAddress },
            serviceProvider.GetRequiredService<UiAuthenticationStateProvider>()));
        services.AddScoped<RecipeCategoryCatalogApiPolicies>();

        return services;
    }
}

using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Ingredients.Categories;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories;

namespace RecipeManager.UI.Features.Ingredients;

public static class DependencyInjection
{
    public static IServiceCollection AddIngredients(this IServiceCollection services, Uri appBaseAddress)
    {
        Uri coreApiBaseAddress = new(appBaseAddress, "_api/recipe-manager-api/");
        services.AddScoped(serviceProvider => new IngredientCategoriesApiClient(
            new HttpClient { BaseAddress = coreApiBaseAddress },
            serviceProvider.GetRequiredService<UiAuthenticationStateProvider>()));
        services.AddScoped(serviceProvider => new ShoppingListCategoriesApiClient(
            new HttpClient { BaseAddress = coreApiBaseAddress },
            serviceProvider.GetRequiredService<UiAuthenticationStateProvider>()));

        return services;
    }
}

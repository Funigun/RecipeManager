using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.MealPlanner.Categories.Shared;

namespace RecipeManager.UI.Features.MealPlanner;

public static class DependencyInjection
{
    public static IServiceCollection AddMealPlanner(this IServiceCollection services, string appBaseAddress)
    {
        Uri appBaseUri = new(appBaseAddress, UriKind.Absolute);
        Uri coreApiBaseAddress = new(appBaseUri, "_api/recipe-manager-api/");

        services.AddScoped(serviceProvider => new MealCategoriesApiClient(
            new HttpClient { BaseAddress = coreApiBaseAddress },
            serviceProvider.GetRequiredService<UiAuthenticationStateProvider>()));
        services.AddScoped<MealCategoryApiPolicies>();

        return services;
    }
}

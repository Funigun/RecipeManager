using RecipeManager.UI.Features.MealPlanner.Categories.Shared;

namespace RecipeManager.UI.Features.MealPlanner;

public static class DependencyInjection
{
    public static IServiceCollection AddMealPlanner(this IServiceCollection services)
    {
        services.AddScoped<MealCategoriesApiClient>();
        services.AddScoped<MealCategoryApiPolicies>();

        return services;
    }
}

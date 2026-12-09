using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Dishes;
using RecipeManager.Api.Domain.Dishes.ValueObjects;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.MealCategories.Query.GetMealCategories;
using RecipeManager.Api.Features.MealCategories.Query.GetMealCategoriesForDropdown;
using RecipeManager.Api.Persistance;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class MealCategoryQueryTests
{
    [Fact]
    public async Task AdminListAndDropdown_RespectStatusAndUsage()
    {
        TestCurrentUser currentUser = new();
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using AppDbContext dbContext = new(options, currentUser);

        MealCategory alpha = MealCategory.Create("Catalog Alpha");
        MealCategory zulu = MealCategory.Create("Catalog Zulu");
        zulu.SoftDelete();
        Dish dish = Dish.Create(
            "meal-category-query-owner",
            "Meal category query dish",
            "https://example.com/meal-category-query.png",
            new DishNutrition { Calories = 100, Carbohydrates = 10, Fats = 5, Proteins = 3 });
        MealPlan mealPlan = MealPlan.Create("meal-category-query-owner", new DateOnly(2026, 12, 8));
        mealPlan.AddEntry(dish, zulu);

        dbContext.MealCategories.AddRange(alpha, zulu);
        dbContext.Dishes.Add(dish);
        dbContext.MealPlans.Add(mealPlan);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        GetMealCategoriesQueryHandler listHandler = new(
            dbContext,
            new GetMealCategoriesAuthorizationPolicy(currentUser),
            new GetMealCategoriesValidationPolicy());
        Result<GetMealCategoriesCollectionResponse> result = await listHandler.Handle(
            new GetMealCategoriesQuery("Catalog", "asc"),
            CancellationToken.None);
        GetMealCategoriesCollectionResponse? response = result switch
        {
            GetMealCategoriesCollectionResponse value => value,
            _ => null
        };
        Assert.NotNull(response);
        Assert.Equal([alpha.Id.Value, zulu.Id.Value], response.Items.Select(item => item.Id));
        Assert.False(response.Items[0].IsInUse);
        Assert.True(response.Items[0].Actions.CanHardDelete);
        Assert.True(response.Items[1].IsInUse);
        Assert.False(response.Items[1].Actions.CanHardDelete);
        Assert.True(response.Items[1].Actions.CanRestore);

        GetMealCategoriesForDropdownQueryHandler dropdownHandler = new(dbContext);
        MealCategoryOptionDto[] optionsForSelection = await dropdownHandler.Handle(CancellationToken.None);
        Assert.Equal([alpha.Id.Value], optionsForSelection.Select(option => option.Id));
    }

    private sealed class TestCurrentUser : ICurrentUser
    {
        public string Id { get; set; } = "unit-test-user";

        public IEnumerable<string> Roles { get; set; } = [UserRoles.Admin];

        public bool HasRole(string role) => Roles.Contains(role, StringComparer.Ordinal);
    }
}

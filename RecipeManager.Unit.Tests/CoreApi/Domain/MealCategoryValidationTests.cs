using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.MealCategories.Command.CreateMealCategory;
using RecipeManager.Api.Persistance;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class MealCategoryValidationTests
{
    [Fact]
    public async Task CreateHandler_StoresTrimmedName_AndRejectsDuplicateAcrossStatuses()
    {
        TestCurrentUser currentUser = new();
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using AppDbContext dbContext = new(options, currentUser);
        MealCategory deletedCategory = MealCategory.Create("Dinner");
        deletedCategory.SoftDelete();
        dbContext.MealCategories.Add(deletedCategory);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        CreateMealCategoryCommandHandler handler = new(
            dbContext,
            new CreateMealCategoryValidationPolicy(dbContext),
            new CreateMealCategoryAuthorizationPolicy(currentUser));

        Result<MealCategoryDto> created = await handler.Handle(
            new CreateMealCategoryCommand(new CreateMealCategoryRequest("  Lunch  ")),
            CancellationToken.None);
        MealCategoryDto? createdDto = created switch
        {
            MealCategoryDto value => value,
            _ => null
        };
        Assert.NotNull(createdDto);
        Assert.Equal("Lunch", createdDto.Name);

        Result<MealCategoryDto> duplicate = await handler.Handle(
            new CreateMealCategoryCommand(new CreateMealCategoryRequest("  dINNER  ")),
            CancellationToken.None);
        ValidationError? validationError = duplicate switch
        {
            ValidationError value => value,
            _ => null
        };
        Assert.NotNull(validationError);
        Assert.Equal(["Meal category name must be unique"], validationError.Errors["Name"]);
    }

    [Fact]
    public async Task CreateHandler_RejectsWhitespaceAndOverlongNames()
    {
        TestCurrentUser currentUser = new();
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using AppDbContext dbContext = new(options, currentUser);
        CreateMealCategoryCommandHandler handler = new(
            dbContext,
            new CreateMealCategoryValidationPolicy(dbContext),
            new CreateMealCategoryAuthorizationPolicy(currentUser));

        Result<MealCategoryDto> whitespace = await handler.Handle(
            new CreateMealCategoryCommand(new CreateMealCategoryRequest("   ")),
            CancellationToken.None);
        Result<MealCategoryDto> nullName = await handler.Handle(
            new CreateMealCategoryCommand(new CreateMealCategoryRequest(null!)),
            CancellationToken.None);
        Result<MealCategoryDto> overlong = await handler.Handle(
            new CreateMealCategoryCommand(new CreateMealCategoryRequest(new string('x', 101))),
            CancellationToken.None);

        Assert.True(whitespace is ValidationError);
        Assert.True(nullName is ValidationError);
        Assert.True(overlong is ValidationError);
        Assert.Empty(await dbContext.MealCategories.ToListAsync());
    }

    private sealed class TestCurrentUser : ICurrentUser
    {
        public string Id { get; set; } = "unit-test-user";

        public IEnumerable<string> Roles { get; set; } = [UserRoles.Admin];

        public bool HasRole(string role) => Roles.Contains(role, StringComparer.Ordinal);
    }
}

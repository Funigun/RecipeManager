using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Features.Ingredients.Command.CreateIngredientCategory;
using RecipeManager.Api.Persistance;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class CreateIngredientCategoryValidationPolicyTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Required_Name_Uses_Contract_Message(string name)
    {
        using AppDbContext dbContext = CreateDbContext();
        CreateIngredientCategoryValidationPolicy validator = new(dbContext);

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            new CreateIngredientCategoryRequest(name),
            TestContext.Current.CancellationToken);

        Assert.Equal("Enter a category name.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Trimmed_Name_Over_100_Characters_Uses_Contract_Message()
    {
        using AppDbContext dbContext = CreateDbContext();
        CreateIngredientCategoryValidationPolicy validator = new(dbContext);

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            new CreateIngredientCategoryRequest($" {new string('a', 101)} "),
            TestContext.Current.CancellationToken);

        Assert.Equal("Category name must not exceed 100 characters.", Assert.Single(result.Errors).ErrorMessage);
    }

    private static AppDbContext CreateDbContext()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.CreateVersion7().ToString())
            .Options;
        return new AppDbContext(options);
    }
}

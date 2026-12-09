using RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class GetIngredientCategoriesValidationPolicyTests
{
    [Theory]
    [InlineData(null, "1", "5", "asc", "status")]
    [InlineData("unknown", "1", "5", "asc", "status")]
    [InlineData("all", null, "5", "asc", "page")]
    [InlineData("all", "0", "5", "asc", "page")]
    [InlineData("all", "not-an-int", "5", "asc", "page")]
    [InlineData("all", "1", "15", "asc", "pageSize")]
    [InlineData("all", "1", "invalid", "asc", "pageSize")]
    [InlineData("all", "1", "5", "sideways", "sortDirection")]
    public async Task Invalid_Query_Value_Uses_Lowercase_Contract_Key(
        string? status,
        string? page,
        string? pageSize,
        string? sortDirection,
        string expectedKey)
    {
        GetIngredientCategoriesValidationPolicy validator = new();
        GetIngredientCategoriesRequest request = new(null, status, page, pageSize, sortDirection);

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            request,
            TestContext.Current.CancellationToken);

        Assert.Contains(result.Errors, error => error.PropertyName == expectedKey);
    }

    [Fact]
    public async Task Supported_Query_Values_Are_Valid_Case_Insensitively()
    {
        GetIngredientCategoriesValidationPolicy validator = new();
        GetIngredientCategoriesRequest request = new(null, "InAcTiVe", "1", "20", "DESC");

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            request,
            TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }
}

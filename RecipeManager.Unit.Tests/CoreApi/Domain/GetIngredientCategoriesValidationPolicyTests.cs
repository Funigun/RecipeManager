using RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;
using RecipeManager.Api.Shared.Contracts;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class GetIngredientCategoriesValidationPolicyTests
{
    [Theory]
    [InlineData("unknown", 1, 5, "name", "asc", "status")]
    [InlineData("all", 0, 5, "name", "asc", "page")]
    [InlineData("all", 1, 15, "name", "asc", "pageSize")]
    [InlineData("all", 1, 5, "name", "sideways", "sortDirection")]
    [InlineData("all", 1, 5, "unknown", "asc", "sortBy")]
    public async Task Invalid_Query_Value_Uses_Lowercase_Contract_Key(
        string status,
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string expectedKey)
    {
        GetIngredientCategoriesValidationPolicy validator = new();
        GetIngredientCategoriesRequest request = new(
            null,
            status,
            new RequestParametersDto(page, pageSize, sortBy, sortDirection));

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            request,
            TestContext.Current.CancellationToken);

        Assert.Contains(result.Errors, error => error.PropertyName == expectedKey);
    }

    [Fact]
    public async Task Supported_Query_Values_Are_Valid_Case_Insensitively()
    {
        GetIngredientCategoriesValidationPolicy validator = new();
        GetIngredientCategoriesRequest request = new(
            null,
            "InAcTiVe",
            new RequestParametersDto(1, 20, "NAME", "DESC"));

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            request,
            TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }
}

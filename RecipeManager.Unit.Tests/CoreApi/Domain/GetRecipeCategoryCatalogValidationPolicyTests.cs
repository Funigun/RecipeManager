using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;
using RecipeManager.Api.Shared.Contracts;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class GetRecipeCategoryCatalogValidationPolicyTests
{
    [Theory]
    [InlineData("unknown", "name", "asc", 1, 10, "status")]
    [InlineData("all", "unknown", "asc", 1, 10, "sortBy")]
    [InlineData("all", "name", "sideways", 1, 10, "sortDirection")]
    [InlineData("all", "name", "asc", 0, 10, "page")]
    [InlineData("all", "name", "asc", 1, 6, "pageSize")]
    public async Task Invalid_Query_Value_Uses_Contract_Key(
        string status,
        string sortBy,
        string sortDirection,
        int page,
        int pageSize,
        string expectedKey)
    {
        GetRecipeCategoryCatalogValidationPolicy validator = new();
        GetRecipeCategoryCatalogQuery query = new(
            status,
            null,
            new RequestParametersDto(page, pageSize, sortBy, sortDirection));

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            query,
            TestContext.Current.CancellationToken);

        Assert.Contains(result.Errors, error => error.PropertyName == expectedKey);
    }

    [Fact]
    public async Task Supported_Values_Are_Case_Insensitive_And_NameHasNoLengthLimit()
    {
        GetRecipeCategoryCatalogValidationPolicy validator = new();
        GetRecipeCategoryCatalogQuery query = new(
            "InAcTiVe",
            new string('a', 500),
            new RequestParametersDto(1, 20, "NAME", "DESC"));

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(
            query,
            TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }
}

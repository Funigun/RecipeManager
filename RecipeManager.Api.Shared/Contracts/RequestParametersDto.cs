namespace RecipeManager.Api.Shared.Contracts;

public sealed record RequestParametersDto(
    int Page = 1,
    int PageSize = 10,
    string SortBy = "name",
    string SortDirection = "asc");

namespace RecipeManager.Api.Shared.Contracts;

public sealed record RequestParametersDto(
    int Page,
    int PageSize,
    string SortBy,
    string SortDirection);

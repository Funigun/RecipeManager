using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;

public sealed record GetRecipeCategoryCatalogQuery(
    string Status,
    string? Name,
    RequestParametersDto Parameters);

public sealed record RecipeCategoryCatalogCollectionActionDto(bool CanAdd);

public sealed record RecipeCategoryCatalogItemActionDto(
    bool CanView,
    bool CanEdit,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete);

public sealed record RecipeCategoryCatalogItemDto(
    Guid Id,
    string Name,
    string Type,
    string Status,
    bool IsInUse,
    RecipeCategoryCatalogItemActionDto Actions);

public sealed record GetRecipeCategoryCatalogResponse(
    RecipeCategoryCatalogCollectionActionDto Actions,
    IReadOnlyList<RecipeCategoryCatalogItemDto> Categories,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed class GetRecipeCategoryCatalogQueryHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<GetRecipeCategoryCatalogQuery> authorizationPolicy,
    IValidator<GetRecipeCategoryCatalogQuery> validator)
{
    public async Task<Result<GetRecipeCategoryCatalogResponse>> Handle(
        GetRecipeCategoryCatalogQuery query,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(query))
        {
            return new AuthorizationError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<GetRecipeCategoryCatalogQuery>.ToValidationError(validationResult);
        }

        int page = query.Parameters.Page;
        int pageSize = query.Parameters.PageSize;

        IQueryable<RecipeCategory> categories = dbContext.RecipeCategories.AsNoTracking();
        if (query.Status.Equals("active", StringComparison.OrdinalIgnoreCase))
        {
            categories = categories.Where(category => category.Status == RecipeCategoryStatus.Active);
        }
        else if (query.Status.Equals("inactive", StringComparison.OrdinalIgnoreCase))
        {
            categories = categories.Where(category => category.Status == RecipeCategoryStatus.Inactive);
        }

        if (!string.IsNullOrEmpty(query.Name))
        {
            categories = categories.Where(category =>
                EF.Functions.Collate(category.Name, "Latin1_General_100_CI_AS")
                    .Contains(query.Name));
        }

        int totalCount = await categories.CountAsync(cancellationToken);
        int skip = (int)Math.Min(((long)page - 1) * pageSize, int.MaxValue);

        IOrderedQueryable<RecipeCategory> orderedCategories =
            query.Parameters.SortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                ? categories.OrderBy(category => category.Name)
                : categories.OrderByDescending(category => category.Name);

        List<RecipeCategoryCatalogProjection> rows = await orderedCategories
            .ThenBy(category => category.Id)
            .Skip(skip)
            .Take(pageSize)
            .Select(category => new RecipeCategoryCatalogProjection(
                category.Id.Value,
                category.Name,
                category.Type,
                category.Status,
                dbContext.Recipes.Any(recipe =>
                    recipe.Categories.Any(recipeCategory => recipeCategory.Id == category.Id))))
            .ToListAsync(cancellationToken);

        RecipeCategoryCatalogItemDto[] items = rows
            .Select(row => new RecipeCategoryCatalogItemDto(
                row.Id,
                row.Name,
                row.Type.ToString(),
                row.Status.ToString(),
                row.IsInUse,
                new RecipeCategoryCatalogItemActionDto(
                    CanView: true,
                    CanEdit: true,
                    CanSoftDelete: row.Status == RecipeCategoryStatus.Active,
                    CanRestore: row.Status == RecipeCategoryStatus.Inactive,
                    CanPermanentlyDelete: row.Status == RecipeCategoryStatus.Inactive && !row.IsInUse)))
            .ToArray();

        return new GetRecipeCategoryCatalogResponse(
            new RecipeCategoryCatalogCollectionActionDto(CanAdd: true),
            items,
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling((double)totalCount / pageSize));
    }

    private sealed record RecipeCategoryCatalogProjection(
        Guid Id,
        string Name,
        RecipeCategoryType Type,
        RecipeCategoryStatus Status,
        bool IsInUse);
}

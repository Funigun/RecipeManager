using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.GlobalIngredients.Query.GetGlobalIngredientCatalog;

public sealed record GetGlobalIngredientCatalogRequest(
    string? Status,
    string? Name,
    Guid[]? ShoppingListCategoryIds,
    Guid[]? ClassificationCategoryIds,
    string? SortBy,
    string? SortDirection,
    int? Page,
    int? PageSize);

public sealed record GlobalIngredientCatalogItemActionDto(
    bool CanEdit,
    bool CanArchive,
    bool CanPermanentlyDelete);

public sealed record GlobalIngredientCatalogItemDto(
    Guid IngredientId,
    string Name,
    string Status,
    Guid PrimaryUnitId,
    string PrimaryUnitName,
    Guid ShoppingListCategoryId,
    string ShoppingListCategoryName,
    string ShoppingListCategoryStatus,
    bool IsReferencedByRecipe,
    GlobalIngredientCatalogItemActionDto Actions);

public sealed record GetGlobalIngredientCatalogResponse(
    CollectionActionDto Actions,
    IReadOnlyList<GlobalIngredientCatalogItemDto> Ingredients,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

internal sealed record GlobalIngredientCatalogProjection(
    Guid IngredientId,
    string Name,
    IngredientStatus Status,
    Guid PrimaryUnitId,
    string PrimaryUnitName,
    Guid ShoppingListCategoryId,
    string ShoppingListCategoryName,
    ShoppingListCategoryStatus ShoppingListCategoryStatus,
    bool IsReferencedByRecipe);

public sealed class GetGlobalIngredientCatalogQueryHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<GetGlobalIngredientCatalogRequest> authorizationPolicy,
    IValidator<GetGlobalIngredientCatalogRequest> validator)
{
    public async Task<Result<GetGlobalIngredientCatalogResponse>> Handle(
        GetGlobalIngredientCatalogRequest request,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<GetGlobalIngredientCatalogRequest>.ToValidationError(validationResult);
        }

        string status = request.Status ?? "active";
        string sortBy = request.SortBy ?? "name";
        string sortDirection = request.SortDirection ?? "asc";
        int page = request.Page ?? 1;
        int pageSize = request.PageSize ?? 10;

        IQueryable<GlobalIngredient> ingredients = dbContext.GlobalIngredients.AsNoTracking();
        if (status.Equals("active", StringComparison.OrdinalIgnoreCase))
        {
            ingredients = ingredients.Where(ingredient => ingredient.Status == IngredientStatus.Active);
        }
        else if (status.Equals("archived", StringComparison.OrdinalIgnoreCase))
        {
            ingredients = ingredients.Where(ingredient => ingredient.Status == IngredientStatus.Archived);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            string name = request.Name.Trim();
            ingredients = ingredients.Where(ingredient =>
                EF.Functions.Collate(ingredient.Name, "Latin1_General_100_CI_AS").Contains(name));
        }

        if (request.ShoppingListCategoryIds is { Length: > 0 } shoppingListCategoryIds)
        {
            ShoppingListCategoryId[] selectedIds = shoppingListCategoryIds
                .Select(id => new ShoppingListCategoryId(id))
                .ToArray();
            ingredients = ingredients.Where(ingredient =>
                ingredient.ShoppingListCategory != null
                && selectedIds.Contains(ingredient.ShoppingListCategory.Id));
        }

        if (request.ClassificationCategoryIds is { Length: > 0 } classificationCategoryIds)
        {
            IngredientCategoryId[] selectedIds = classificationCategoryIds
                .Select(id => new IngredientCategoryId(id))
                .ToArray();
            ingredients = ingredients.Where(ingredient =>
                ingredient.Categories.Any(category => selectedIds.Contains(category.Id)));
        }

        int totalCount = await ingredients.CountAsync(cancellationToken);
        IOrderedQueryable<GlobalIngredient> orderedIngredients = Order(
            ingredients,
            sortBy,
            sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase));

        int skip = (int)Math.Min(((long)page - 1) * pageSize, int.MaxValue);
        List<GlobalIngredientCatalogProjection> rows = await orderedIngredients
            .Skip(skip)
            .Take(pageSize)
            .Select(ingredient => new GlobalIngredientCatalogProjection(
                ingredient.Id.Value,
                ingredient.Name,
                ingredient.Status,
                ingredient.PrimaryUnit.Id.Value,
                ingredient.PrimaryUnit.Name,
                ingredient.ShoppingListCategory!.Id.Value,
                ingredient.ShoppingListCategory!.Name,
                ingredient.ShoppingListCategory!.Status,
                dbContext.Recipes.Any(recipe =>
                    recipe.Ingredients.Any(recipeIngredient =>
                        recipeIngredient.GlobalIngredient != null
                        && recipeIngredient.GlobalIngredient.Id == ingredient.Id))))
            .ToListAsync(cancellationToken);

        IReadOnlyList<GlobalIngredientCatalogItemDto> items = rows
            .Select(row =>
            {
                bool isActive = row.Status == IngredientStatus.Active;
                return new GlobalIngredientCatalogItemDto(
                    row.IngredientId,
                    row.Name,
                    row.Status.ToString(),
                    row.PrimaryUnitId,
                    row.PrimaryUnitName,
                    row.ShoppingListCategoryId,
                    row.ShoppingListCategoryName,
                    row.ShoppingListCategoryStatus.ToString(),
                    row.IsReferencedByRecipe,
                    new GlobalIngredientCatalogItemActionDto(
                        CanEdit: isActive,
                        CanArchive: isActive,
                        CanPermanentlyDelete: !row.IsReferencedByRecipe));
            })
            .ToArray();

        return new GetGlobalIngredientCatalogResponse(
            new CollectionActionDto(CanAdd: true),
            items,
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling((double)totalCount / pageSize));
    }

    private static IOrderedQueryable<GlobalIngredient> Order(
        IQueryable<GlobalIngredient> ingredients,
        string sortBy,
        bool ascending)
    {
        IOrderedQueryable<GlobalIngredient> ordered = sortBy.ToLowerInvariant() switch
        {
            "primaryunit" => ascending
                ? ingredients.OrderBy(ingredient => ingredient.PrimaryUnit.Name)
                : ingredients.OrderByDescending(ingredient => ingredient.PrimaryUnit.Name),
            "shoppinglistcategory" => ascending
                ? ingredients.OrderBy(ingredient => ingredient.ShoppingListCategory!.Name)
                : ingredients.OrderByDescending(ingredient => ingredient.ShoppingListCategory!.Name),
            "status" => ascending
                ? ingredients.OrderBy(ingredient => ingredient.Status)
                : ingredients.OrderByDescending(ingredient => ingredient.Status),
            _ => ascending
                ? ingredients.OrderBy(ingredient => ingredient.Name)
                : ingredients.OrderByDescending(ingredient => ingredient.Name)
        };

        return ordered.ThenBy(ingredient => ingredient.Id);
    }
}

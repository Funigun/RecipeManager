using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategories;

public sealed record GetShoppingListCategoriesQuery(string? Status);

public sealed record GetShoppingListCategoriesCollectionActionDto(bool CanAdd, bool CanReorder);

public sealed record GetShoppingListCategoryDto(
    Guid Id,
    string Name,
    int Position,
    string Status,
    ShoppingListCategoryItemActionDto Actions)
{
    internal static GetShoppingListCategoryDto FromCategory(ShoppingListCategory category, bool isAssigned)
    {
        bool isActive = category.Status == ShoppingListCategoryStatus.Active;
        bool isInactive = category.Status == ShoppingListCategoryStatus.Inactive;
        return new GetShoppingListCategoryDto(
            category.Id.Value,
            category.Name,
            category.Position,
            category.Status.ToString(),
            new ShoppingListCategoryItemActionDto(
                isActive,
                isActive,
                isInactive,
                isInactive && !isAssigned));
    }
}

public sealed record GetShoppingListCategoriesResponse(
    string Status,
    GetShoppingListCategoriesCollectionActionDto Actions,
    IReadOnlyList<GetShoppingListCategoryDto> Categories);

public sealed class GetShoppingListCategoriesQueryHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<GetShoppingListCategoriesQuery> authorizationPolicy,
    IValidator<GetShoppingListCategoriesQuery> validator)
{
    public async Task<Result<GetShoppingListCategoriesResponse>> Handle(
        GetShoppingListCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(query))
        {
            return new AuthorizationError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<GetShoppingListCategoriesQuery>.ToValidationError(validationResult);
        }

        string status = query.Status ?? "All";
        int activeCount = await dbContext.ShoppingListCategories.AsNoTracking()
            .CountAsync(category => category.Status == ShoppingListCategoryStatus.Active, cancellationToken);
        IQueryable<ShoppingListCategory> categoryQuery = dbContext.ShoppingListCategories.AsNoTracking();
        if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
        {
            categoryQuery = categoryQuery.Where(category => category.Status == ShoppingListCategoryStatus.Active);
            status = "Active";
        }
        else if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
        {
            categoryQuery = categoryQuery.Where(category => category.Status == ShoppingListCategoryStatus.Inactive);
            status = "Inactive";
        }
        else
        {
            status = "All";
        }

        List<ShoppingListCategory> categories = await categoryQuery
            .OrderBy(category => category.Position)
            .ToListAsync(cancellationToken);
        Guid[] categoryIds = categories.Select(category => category.Id.Value).ToArray();
        List<Guid> globalAssignments = await dbContext.GlobalIngredients.AsNoTracking()
            .Where(ingredient => ingredient.ShoppingListCategory != null
                && categoryIds.Contains(ingredient.ShoppingListCategory.Id.Value))
            .Select(ingredient => ingredient.ShoppingListCategory!.Id.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        List<Guid> privateAssignments = await dbContext.PrivateIngredients.AsNoTracking()
            .Where(ingredient => ingredient.ShoppingListCategory != null
                && categoryIds.Contains(ingredient.ShoppingListCategory.Id.Value))
            .Select(ingredient => ingredient.ShoppingListCategory!.Id.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        HashSet<Guid> assignedIds = globalAssignments.Concat(privateAssignments).ToHashSet();
        IReadOnlyList<GetShoppingListCategoryDto> categoryDtos = categories
            .Select(category => GetShoppingListCategoryDto.FromCategory(
                category,
                assignedIds.Contains(category.Id.Value)))
            .ToArray();

        return new GetShoppingListCategoriesResponse(
            status,
            new GetShoppingListCategoriesCollectionActionDto(
                CanAdd: true,
                CanReorder: activeCount >= 2),
            categoryDtos);
    }
}

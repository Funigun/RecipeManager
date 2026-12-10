using System.Globalization;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;

public sealed record GetIngredientCategoriesRequest(
    string? Name,
    string? Status,
    string? Page,
    string? PageSize,
    string? SortDirection);

public sealed record IngredientCategoryItemDto(
    Guid CategoryId,
    string Name,
    string Status,
    IngredientCategoryItemActionDto Actions)
{
    internal static IngredientCategoryItemDto FromCategory(
        IngredientCategory category,
        bool isAdmin,
        bool hasAssignments)
    {
        return FromValues(category.Id.Value, category.Name, category.Status, isAdmin, hasAssignments);
    }

    internal static IngredientCategoryItemDto FromValues(
        Guid categoryId,
        string name,
        IngredientCategoryStatus status,
        bool isAdmin,
        bool hasAssignments)
    {
        bool isActive = status == IngredientCategoryStatus.Active;
        return new IngredientCategoryItemDto(
            categoryId,
            name,
            status.ToString(),
            new IngredientCategoryItemActionDto(
                CanView: true,
                CanEdit: isAdmin,
                CanDelete: isAdmin && isActive,
                CanRestore: isAdmin && !isActive,
                CanHardDelete: isAdmin && !isActive && !hasAssignments));
    }
}

public sealed record GetIngredientCategoriesResponse(
    CollectionActionDto Actions,
    IReadOnlyList<IngredientCategoryItemDto> Categories,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

internal sealed record IngredientCategoryListProjection(
    Guid CategoryId,
    string Name,
    IngredientCategoryStatus Status,
    bool HasGlobalAssignments,
    bool HasPrivateAssignments);

public sealed class GetIngredientCategoriesQueryHandler(
    IAppDbContext dbContext,
    ICurrentUser currentUser,
    IValidator<GetIngredientCategoriesRequest> validator)
{
    public async Task<Result<GetIngredientCategoriesResponse>> Handle(
        GetIngredientCategoriesRequest request,
        CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<GetIngredientCategoriesRequest>.ToValidationError(validationResult);
        }

        int page = int.Parse(request.Page!, CultureInfo.InvariantCulture);
        int pageSize = int.Parse(request.PageSize!, CultureInfo.InvariantCulture);
        string status = request.Status!;
        bool isAdmin = currentUser.HasRole(UserRoles.Admin);

        IQueryable<IngredientCategory> categories = dbContext.IngredientCategories.AsNoTracking();
        if (status.Equals("active", StringComparison.OrdinalIgnoreCase))
        {
            categories = categories.Where(category => category.Status == IngredientCategoryStatus.Active);
        }
        else if (status.Equals("inactive", StringComparison.OrdinalIgnoreCase))
        {
            categories = categories.Where(category => category.Status == IngredientCategoryStatus.Inactive);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            string name = request.Name.Trim();
            categories = categories.Where(category =>
                EF.Functions.Collate(category.Name, "Latin1_General_100_CI_AS").Contains(name));
        }

        int totalCount = await categories.CountAsync(cancellationToken);

        int skip = (int)Math.Min(((long)page - 1) * pageSize, int.MaxValue);
        IOrderedQueryable<IngredientCategory> orderedCategories =
            request.SortDirection!.Equals("asc", StringComparison.OrdinalIgnoreCase)
                ? categories.OrderBy(category => category.Name)
                : categories.OrderByDescending(category => category.Name);
        List<IngredientCategoryListProjection> pageRows = await orderedCategories
            .Skip(skip)
            .Take(pageSize)
            .Select(category => new IngredientCategoryListProjection(
                category.Id.Value,
                category.Name,
                category.Status,
                dbContext.GlobalIngredients.Any(ingredient =>
                    ingredient.Categories.Any(assignedCategory => assignedCategory.Id == category.Id)),
                dbContext.PrivateIngredients.Any(ingredient =>
                    ingredient.Categories.Any(assignedCategory => assignedCategory.Id == category.Id))))
            .ToListAsync(cancellationToken);

        IReadOnlyList<IngredientCategoryItemDto> items = pageRows
            .Select(row => IngredientCategoryItemDto.FromValues(
                row.CategoryId,
                row.Name,
                row.Status,
                isAdmin,
                row.HasGlobalAssignments || row.HasPrivateAssignments))
            .ToArray();

        return new GetIngredientCategoriesResponse(
            new CollectionActionDto(isAdmin),
            items,
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling((double)totalCount / pageSize));
    }
}

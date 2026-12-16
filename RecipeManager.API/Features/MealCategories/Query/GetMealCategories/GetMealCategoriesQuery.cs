using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Query.GetMealCategories;

public sealed record GetMealCategoriesQuery(string? Name, RequestParametersDto Parameters);

internal sealed record GetMealCategoriesProjection(
    Guid Id,
    string Name,
    MealCategoryStatus Status,
    bool IsInUse);

public sealed record GetMealCategoriesCollectionResponse(
    MealCategoryCollectionActionDto Actions,
    IReadOnlyList<MealCategoryDto> Items);

public sealed class GetMealCategoriesQueryHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<GetMealCategoriesQuery> authorizationPolicy,
    IValidator<GetMealCategoriesQuery> validator)
{
    public async Task<Result<GetMealCategoriesCollectionResponse>> Handle(
        GetMealCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(query))
        {
            return new AuthorizationError();
        }

        GetMealCategoriesQuery normalizedQuery = query with
        {
            Name = query.Name?.Trim(),
            Parameters = query.Parameters with
            {
                SortBy = query.Parameters.SortBy?.Trim().ToLowerInvariant() ?? string.Empty,
                SortDirection = query.Parameters.SortDirection?.Trim().ToLowerInvariant() ?? string.Empty
            }
        };
        ValidationResult validationResult = await validator.ValidateAsync(normalizedQuery, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<GetMealCategoriesQuery>.ToValidationError(validationResult);
        }

        IQueryable<MealCategory> categories = dbContext.MealCategories.AsNoTracking();
        if (!string.IsNullOrEmpty(normalizedQuery.Name))
        {
            string normalizedName = normalizedQuery.Name.ToLowerInvariant();
            categories = categories.Where(category => category.Name.ToLower().Contains(normalizedName));
        }

        IOrderedQueryable<MealCategory> orderedCategories = normalizedQuery.Parameters.SortDirection == "desc"
            ? categories.OrderByDescending(category => category.Name)
            : categories.OrderBy(category => category.Name);

        List<GetMealCategoriesProjection> projections = await orderedCategories
            .Select(category => new GetMealCategoriesProjection(
                category.Id.Value,
                category.Name,
                category.Status,
                dbContext.MealPlans
                    .SelectMany(plan => plan.Entries)
                    .Any(entry => entry.MealCategory.Id == category.Id)))
            .ToListAsync(cancellationToken);

        MealCategoryDto[] items = projections
            .Select(projection => new MealCategoryDto(
                projection.Id,
                projection.Name,
                projection.Status.ToString(),
                projection.IsInUse,
                new MealCategoryItemActionDto(
                    true,
                    projection.Status == MealCategoryStatus.Active,
                    projection.Status == MealCategoryStatus.SoftDeleted,
                    !projection.IsInUse)))
            .ToArray();

        return new GetMealCategoriesCollectionResponse(new MealCategoryCollectionActionDto(true), items);
    }
}

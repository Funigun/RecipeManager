using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.ReorderShoppingListCategories;

public sealed record ReorderShoppingListCategoriesRequest(Guid CategoryId, int TargetPosition);

public sealed record ReorderShoppingListCategoriesCommand(ReorderShoppingListCategoriesRequest Request);

public sealed record ReorderShoppingListCategoryResponse(
    Guid Id,
    string Name,
    int Position,
    string Status,
    ShoppingListCategoryItemActionDto Actions)
{
    internal static ReorderShoppingListCategoryResponse FromCategory(ShoppingListCategory category, bool isAssigned)
    {
        bool isActive = category.Status == ShoppingListCategoryStatus.Active;
        bool isInactive = category.Status == ShoppingListCategoryStatus.Inactive;
        return new ReorderShoppingListCategoryResponse(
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

public sealed class ReorderShoppingListCategoriesCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<ReorderShoppingListCategoriesRequest> authorizationPolicy,
    IValidator<ReorderShoppingListCategoriesRequest> validator)
{
    public async Task<Result<IReadOnlyList<ReorderShoppingListCategoryResponse>>> Handle(
        ReorderShoppingListCategoriesCommand command,
        CancellationToken cancellationToken)
    {
        ReorderShoppingListCategoriesRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        ShoppingListCategoryId categoryId = new(request.CategoryId);
        ShoppingListCategory? category = await dbContext.ShoppingListCategories
            .FirstOrDefaultAsync(item => item.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<ReorderShoppingListCategoriesRequest>.ToValidationError(validationResult);
        }

        List<ShoppingListCategory> categories = await dbContext.ShoppingListCategories
            .ToListAsync(cancellationToken);
        ShoppingListCategoryCatalog.ReorderActive(categories, category, request.TargetPosition);
        List<ShoppingListCategory> orderedCategories = categories.OrderBy(item => item.Position).ToList();
        await ShoppingListCategoryPersistence.ReindexAsync(dbContext, orderedCategories, cancellationToken);

        Guid[] categoryIds = orderedCategories.Select(item => item.Id.Value).ToArray();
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

        return orderedCategories
            .Select(item => ReorderShoppingListCategoryResponse.FromCategory(
                item,
                assignedIds.Contains(item.Id.Value)))
            .ToArray();
    }
}

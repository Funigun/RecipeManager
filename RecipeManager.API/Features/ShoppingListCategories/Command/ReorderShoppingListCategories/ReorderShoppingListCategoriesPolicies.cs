using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.ReorderShoppingListCategories;

public sealed class ReorderShoppingListCategoriesAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<ReorderShoppingListCategoriesRequest>
{
    public Task<bool> IsAuthorized(ReorderShoppingListCategoriesRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class ReorderShoppingListCategoriesValidationPolicy : BaseValidator<ReorderShoppingListCategoriesRequest>
{
    public ReorderShoppingListCategoriesValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.CategoryId)
            .MustAsync(async (categoryId, cancellationToken) =>
                await dbContext.ShoppingListCategories.AnyAsync(
                    category => category.Id == new ShoppingListCategoryId(categoryId)
                        && category.Status == ShoppingListCategoryStatus.Active,
                    cancellationToken))
            .WithMessage("Only active shopping-list categories can be reordered.")
            .WithName("CategoryId");

        RuleFor(request => request.TargetPosition)
            .MustAsync(async (request, targetPosition, cancellationToken) =>
            {
                int activeCount = await dbContext.ShoppingListCategories.CountAsync(
                    category => category.Status == ShoppingListCategoryStatus.Active,
                    cancellationToken);
                return targetPosition >= 0 && targetPosition < activeCount;
            })
            .WithMessage("Target position must be within the active category range.")
            .WithName("TargetPosition");
    }
}

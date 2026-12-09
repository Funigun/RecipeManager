using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.HardDeleteIngredientCategory;

public sealed class HardDeleteIngredientCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<HardDeleteIngredientCategoryRequest>
{
    public Task<bool> IsAuthorized(HardDeleteIngredientCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class HardDeleteIngredientCategoryValidationPolicy : BaseValidator<HardDeleteIngredientCategoryRequest>
{
    public HardDeleteIngredientCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.CategoryId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(async (categoryId, cancellationToken) =>
                await dbContext.IngredientCategories.AnyAsync(
                    category => category.Id == new IngredientCategoryId(categoryId)
                        && category.Status == IngredientCategoryStatus.Inactive,
                    cancellationToken))
            .WithMessage("The category is not in the required state for this operation.")
            .MustAsync(async (categoryId, cancellationToken) =>
                !await dbContext.IngredientCategories
                    .Where(category => category.Id == new IngredientCategoryId(categoryId))
                    .AnyAsync(
                        category => dbContext.GlobalIngredients.Any(ingredient =>
                            ingredient.Categories.Any(assignedCategory => assignedCategory.Id == category.Id))
                        || dbContext.PrivateIngredients.Any(ingredient =>
                            ingredient.Categories.Any(assignedCategory => assignedCategory.Id == category.Id)),
                        cancellationToken))
            .WithMessage("This category is assigned to ingredients and cannot be permanently deleted.");
    }
}

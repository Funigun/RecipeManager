using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.SoftDeleteIngredientCategory;

public sealed class SoftDeleteIngredientCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<SoftDeleteIngredientCategoryRequest>
{
    public Task<bool> IsAuthorized(SoftDeleteIngredientCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class SoftDeleteIngredientCategoryValidationPolicy : BaseValidator<SoftDeleteIngredientCategoryRequest>
{
    public SoftDeleteIngredientCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.CategoryId)
            .MustAsync(async (categoryId, cancellationToken) =>
                await dbContext.IngredientCategories.AnyAsync(
                    category => category.Id == new IngredientCategoryId(categoryId)
                        && category.Status == IngredientCategoryStatus.Active,
                    cancellationToken))
            .WithMessage("The category is not in the required state for this operation.");
    }
}

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.RestoreIngredientCategory;

public sealed class RestoreIngredientCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<RestoreIngredientCategoryRequest>
{
    public Task<bool> IsAuthorized(RestoreIngredientCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class RestoreIngredientCategoryValidationPolicy : BaseValidator<RestoreIngredientCategoryRequest>
{
    public RestoreIngredientCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.CategoryId)
            .MustAsync(async (categoryId, cancellationToken) =>
                await dbContext.IngredientCategories.AnyAsync(
                    category => category.Id == new IngredientCategoryId(categoryId)
                        && category.Status == IngredientCategoryStatus.Inactive,
                    cancellationToken))
            .WithMessage("The category is not in the required state for this operation.");
    }
}

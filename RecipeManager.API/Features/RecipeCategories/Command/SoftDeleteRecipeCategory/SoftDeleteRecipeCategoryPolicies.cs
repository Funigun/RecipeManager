using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.SoftDeleteRecipeCategory;

public sealed class SoftDeleteRecipeCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<SoftDeleteRecipeCategoryRequest>
{
    public Task<bool> IsAuthorized(SoftDeleteRecipeCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class SoftDeleteRecipeCategoryValidationPolicy : BaseValidator<SoftDeleteRecipeCategoryRequest>
{
    public SoftDeleteRecipeCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.CategoryId)
            .MustAsync(async (categoryId, cancellationToken) =>
                await dbContext.RecipeCategories.AnyAsync(
                    category => category.Id == new RecipeCategoryId(categoryId)
                        && category.Status == RecipeCategoryStatus.Active,
                    cancellationToken))
            .WithMessage("The category is not in the required state for this operation.");
    }
}

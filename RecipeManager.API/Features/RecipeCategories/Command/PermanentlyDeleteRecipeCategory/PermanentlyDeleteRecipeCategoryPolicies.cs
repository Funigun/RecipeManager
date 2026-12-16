using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.PermanentlyDeleteRecipeCategory;

public sealed class PermanentlyDeleteRecipeCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<PermanentlyDeleteRecipeCategoryRequest>
{
    public Task<bool> IsAuthorized(PermanentlyDeleteRecipeCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class PermanentlyDeleteRecipeCategoryValidationPolicy : BaseValidator<PermanentlyDeleteRecipeCategoryRequest>
{
    public PermanentlyDeleteRecipeCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.CategoryId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(async (categoryId, cancellationToken) =>
                await dbContext.RecipeCategories.AnyAsync(
                    category => category.Id == new RecipeCategoryId(categoryId)
                        && category.Status == RecipeCategoryStatus.Inactive,
                    cancellationToken))
            .WithMessage("Only inactive recipe categories can be permanently deleted.")
            .MustAsync(async (categoryId, cancellationToken) =>
                !await dbContext.Recipes.AsNoTracking().AnyAsync(
                    recipe => recipe.Categories.Any(category => category.Id == new RecipeCategoryId(categoryId)),
                    cancellationToken))
            .WithMessage("This category is assigned to one or more recipes and cannot be permanently deleted.");
    }
}

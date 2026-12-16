using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.SoftDeleteRecipeCategory;

public sealed record SoftDeleteRecipeCategoryRequest(Guid CategoryId);

public sealed record SoftDeleteRecipeCategoryCommand(SoftDeleteRecipeCategoryRequest Request);

public sealed class SoftDeleteRecipeCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<SoftDeleteRecipeCategoryRequest> authorizationPolicy,
    IValidator<SoftDeleteRecipeCategoryRequest> validator)
{
    public async Task<Result<RecipeCategoryId>> Handle(SoftDeleteRecipeCategoryCommand command, CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(command.Request))
        {
            return new AuthorizationError();
        }

        RecipeCategoryId id = new(command.Request.CategoryId);
        RecipeCategory? category = await dbContext.RecipeCategories.FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(command.Request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<SoftDeleteRecipeCategoryRequest>.ToValidationError(validationResult);
        }

        category.Deactivate();
        await dbContext.SaveChangesAsync(cancellationToken);
        return id;
    }
}

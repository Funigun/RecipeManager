using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.PermanentlyDeleteRecipeCategory;

public sealed record PermanentlyDeleteRecipeCategoryRequest(Guid CategoryId);

public sealed record PermanentlyDeleteRecipeCategoryCommand(PermanentlyDeleteRecipeCategoryRequest Request);

public sealed class PermanentlyDeleteRecipeCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<PermanentlyDeleteRecipeCategoryRequest> authorizationPolicy,
    IValidator<PermanentlyDeleteRecipeCategoryRequest> validator)
{
    public async Task<Result<RecipeCategoryId>> Handle(
        PermanentlyDeleteRecipeCategoryCommand command,
        CancellationToken cancellationToken)
    {
        PermanentlyDeleteRecipeCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        RecipeCategoryId id = new(request.CategoryId);
        RecipeCategory? category = await dbContext.RecipeCategories
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<PermanentlyDeleteRecipeCategoryRequest>.ToValidationError(validationResult);
        }

        dbContext.RecipeCategories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return id;
    }
}

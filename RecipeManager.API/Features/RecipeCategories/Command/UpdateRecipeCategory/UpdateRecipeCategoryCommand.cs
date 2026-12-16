using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.UpdateRecipeCategory;

public sealed record UpdateRecipeCategoryRequest(string? Name, string? Type);

public sealed record UpdateRecipeCategoryCommand(Guid CategoryId, UpdateRecipeCategoryRequest Request);

public sealed class UpdateRecipeCategoryCommandHandler(
    IAppDbContext dbContext,
    IValidator<UpdateRecipeCategoryRequest> validator,
    IAuthorizationPolicy<UpdateRecipeCategoryRequest> authorizationPolicy)
{
    public async Task<Result<RecipeCategoryCatalogItemDto>> Handle(
        UpdateRecipeCategoryCommand command,
        CancellationToken cancellationToken)
    {
        UpdateRecipeCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        RecipeCategoryId id = new(command.CategoryId);
        RecipeCategory? category = await dbContext.RecipeCategories
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<UpdateRecipeCategoryRequest>.ToValidationError(validationResult);
        }

        RecipeCategoryType type = Enum.Parse<RecipeCategoryType>(request.Type!, ignoreCase: false);
        category.Update(request.Name!.Trim(), type);
        await dbContext.SaveChangesAsync(cancellationToken);

        bool isInUse = await dbContext.Recipes.AnyAsync(
            recipe => recipe.Categories.Any(recipeCategory => recipeCategory.Id == id),
            cancellationToken);

        return new RecipeCategoryCatalogItemDto(
            id.Value,
            category.Name,
            category.Type.ToString(),
            category.Status.ToString(),
            isInUse,
            new RecipeCategoryCatalogItemActionDto(
                CanView: true,
                CanEdit: true,
                CanSoftDelete: category.Status == RecipeCategoryStatus.Active,
                CanRestore: category.Status == RecipeCategoryStatus.Inactive,
                CanPermanentlyDelete: category.Status == RecipeCategoryStatus.Inactive && !isInUse));
    }
}

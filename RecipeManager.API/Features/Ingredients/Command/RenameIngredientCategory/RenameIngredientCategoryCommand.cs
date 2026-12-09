using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.RenameIngredientCategory;

public sealed record RenameIngredientCategoryRequest(string Name);

public sealed record RenameIngredientCategoryCommand(Guid CategoryId, RenameIngredientCategoryRequest Request);

public sealed record RenameIngredientCategoryResponse(Guid CategoryId, string Name);

public sealed class RenameIngredientCategoryCommandHandler(
    IAppDbContext dbContext,
    IValidator<RenameIngredientCategoryRequest> validator,
    IAuthorizationPolicy<RenameIngredientCategoryRequest> authorizationPolicy)
{
    public async Task<Result<RenameIngredientCategoryResponse>> Handle(
        RenameIngredientCategoryCommand command,
        CancellationToken cancellationToken)
    {
        RenameIngredientCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        IngredientCategoryId id = new(command.CategoryId);
        IngredientCategory? category = await dbContext.IngredientCategories
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<RenameIngredientCategoryRequest>.ToValidationError(validationResult);
        }

        category.Rename(request.Name);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new RenameIngredientCategoryResponse(id.Value, category.Name);
    }
}

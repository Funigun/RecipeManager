using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.SoftDeleteIngredientCategory;

public sealed record SoftDeleteIngredientCategoryRequest(Guid CategoryId);

public sealed record SoftDeleteIngredientCategoryCommand(SoftDeleteIngredientCategoryRequest Request);

public sealed record SoftDeleteIngredientCategoryResponse(Guid CategoryId);

public sealed class SoftDeleteIngredientCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<SoftDeleteIngredientCategoryRequest> authorizationPolicy,
    IValidator<SoftDeleteIngredientCategoryRequest> validator)
{
    public async Task<Result<SoftDeleteIngredientCategoryResponse>> Handle(
        SoftDeleteIngredientCategoryCommand command,
        CancellationToken cancellationToken)
    {
        SoftDeleteIngredientCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        IngredientCategoryId id = new(request.CategoryId);
        IngredientCategory? category = await dbContext.IngredientCategories.FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<SoftDeleteIngredientCategoryRequest>.ToValidationError(validationResult);
        }

        category.Deactivate();
        await dbContext.SaveChangesAsync(cancellationToken);
        return new SoftDeleteIngredientCategoryResponse(id.Value);
    }
}

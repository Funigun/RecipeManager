using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.HardDeleteIngredientCategory;

public sealed record HardDeleteIngredientCategoryRequest(Guid CategoryId);

public sealed record HardDeleteIngredientCategoryCommand(HardDeleteIngredientCategoryRequest Request);

public sealed record HardDeleteIngredientCategoryResponse(Guid CategoryId);

public sealed class HardDeleteIngredientCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<HardDeleteIngredientCategoryRequest> authorizationPolicy,
    IValidator<HardDeleteIngredientCategoryRequest> validator)
{
    public async Task<Result<HardDeleteIngredientCategoryResponse>> Handle(
        HardDeleteIngredientCategoryCommand command,
        CancellationToken cancellationToken)
    {
        HardDeleteIngredientCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        IngredientCategoryId id = new(request.CategoryId);
        IngredientCategory? category = await dbContext.IngredientCategories
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<HardDeleteIngredientCategoryRequest>.ToValidationError(validationResult);
        }

        dbContext.IngredientCategories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new HardDeleteIngredientCategoryResponse(id.Value);
    }
}

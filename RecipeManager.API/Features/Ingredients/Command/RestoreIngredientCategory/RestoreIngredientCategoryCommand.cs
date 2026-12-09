using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.RestoreIngredientCategory;

public sealed record RestoreIngredientCategoryRequest(Guid CategoryId);

public sealed record RestoreIngredientCategoryCommand(RestoreIngredientCategoryRequest Request);

public sealed record RestoreIngredientCategoryResponse(
    Guid CategoryId,
    string Name,
    string Status,
    IngredientCategoryItemActionDto Actions)
{
    internal static RestoreIngredientCategoryResponse FromCategory(IngredientCategory category, bool isAdmin)
    {
        return new RestoreIngredientCategoryResponse(
            category.Id.Value,
            category.Name,
            category.Status.ToString(),
            new IngredientCategoryItemActionDto(
                CanView: true,
                CanEdit: isAdmin,
                CanDelete: isAdmin,
                CanRestore: false,
                CanHardDelete: false));
    }
}

public sealed class RestoreIngredientCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<RestoreIngredientCategoryRequest> authorizationPolicy,
    IValidator<RestoreIngredientCategoryRequest> validator,
    ICurrentUser currentUser)
{
    public async Task<Result<RestoreIngredientCategoryResponse>> Handle(
        RestoreIngredientCategoryCommand command,
        CancellationToken cancellationToken)
    {
        RestoreIngredientCategoryRequest request = command.Request;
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
            return BaseValidator<RestoreIngredientCategoryRequest>.ToValidationError(validationResult);
        }

        category.Restore();
        await dbContext.SaveChangesAsync(cancellationToken);
        return RestoreIngredientCategoryResponse.FromCategory(
            category,
            currentUser.HasRole(UserRoles.Admin));
    }
}

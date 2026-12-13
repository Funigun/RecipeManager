using FluentValidation;
using FluentValidation.Results;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.Validators;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.CreateRecipeCategory;

public sealed record CreateRecipeCategoryRequest(string? Name, string? Type);

public sealed record CreateRecipeCategoryCommand(CreateRecipeCategoryRequest Request);

public sealed class CreateRecipeCategoryCommandHandler(
    IAppDbContext dbContext,
    IValidator<CreateRecipeCategoryRequest> validator,
    IAuthorizationPolicy<CreateRecipeCategoryRequest> authorizationPolicy)
{
    public async Task<Result<bool>> Handle(
        CreateRecipeCategoryCommand command,
        CancellationToken cancellationToken)
    {
        CreateRecipeCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<CreateRecipeCategoryRequest>.ToValidationError(validationResult);
        }

        RecipeCategoryType type = Enum.Parse<RecipeCategoryType>(request.Type!, ignoreCase: false);
        RecipeCategory category = RecipeCategory.Create(
            request.Name!.Trim(),
            type);
        dbContext.RecipeCategories.Add(category);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

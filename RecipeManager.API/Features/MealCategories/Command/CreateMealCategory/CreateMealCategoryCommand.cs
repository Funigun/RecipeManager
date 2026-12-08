using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.CreateMealCategory;

public sealed record CreateMealCategoryRequest(string Name);

public sealed record CreateMealCategoryCommand(CreateMealCategoryRequest Request);

public sealed class CreateMealCategoryCommandHandler(
    IAppDbContext dbContext,
    IValidator<CreateMealCategoryRequest> validator,
    IAuthorizationPolicy<CreateMealCategoryRequest> authorizationPolicy)
{
    public async Task<Result<MealCategoryDto>> Handle(CreateMealCategoryCommand command, CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(command.Request))
        {
            return new AuthorizationError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(command.Request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<CreateMealCategoryRequest>.ToValidationError(validationResult);
        }

        MealCategory category = MealCategory.Create(command.Request.Name);
        dbContext.MealCategories.Add(category);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MealCategoryDto.From(category, isInUse: false);
    }
}

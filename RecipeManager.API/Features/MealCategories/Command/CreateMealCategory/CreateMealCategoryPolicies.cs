using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.MealCategories.Command.CreateMealCategory;

public sealed class CreateMealCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<CreateMealCategoryRequest>
{
    public Task<bool> IsAuthorized(CreateMealCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class CreateMealCategoryValidationPolicy : BaseValidator<CreateMealCategoryRequest>
{
    public CreateMealCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Meal category name is required")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Meal category name is required");

        RuleFor(request => request.Name)
            .Must(name =>
                string.IsNullOrWhiteSpace(name) ||
                name.Trim().Length <= MealCategoryDomainValidator.NameMaxLength)
            .WithMessage("Meal category name cannot exceed 100 characters");

        RuleFor(request => request.Name)
            .MustHaveUniqueMealCategoryName(dbContext)
            .When(request =>
                !string.IsNullOrWhiteSpace(request.Name) &&
                request.Name.Trim().Length <= MealCategoryDomainValidator.NameMaxLength);
    }
}

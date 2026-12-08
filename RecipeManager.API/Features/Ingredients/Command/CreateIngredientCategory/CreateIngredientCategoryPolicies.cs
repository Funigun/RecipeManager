using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.CreateIngredientCategory;

public sealed class CreateIngredientCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<CreateIngredientCategoryRequest>
{
    public Task<bool> IsAuthorized(CreateIngredientCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class CreateIngredientCategoryValidationPolicy : BaseValidator<CreateIngredientCategoryRequest>
{
    public CreateIngredientCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.Name)
            .Cascade(CascadeMode.Stop)
            .ValidateIngredientCategoryName()
            .MustHaveUniqueIngredientCategoryName(
                dbContext,
                _ => null,
                "A category with this name already exists.");
    }
}

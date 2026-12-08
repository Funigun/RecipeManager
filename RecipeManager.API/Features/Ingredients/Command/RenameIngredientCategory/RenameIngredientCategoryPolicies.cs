using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Ingredients.Command.RenameIngredientCategory;

public sealed class RenameIngredientCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<RenameIngredientCategoryRequest>
{
    public Task<bool> IsAuthorized(RenameIngredientCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class RenameIngredientCategoryValidationPolicy : BaseValidator<RenameIngredientCategoryRequest>
{
    public RenameIngredientCategoryValidationPolicy(IAppDbContext dbContext, IHttpContextAccessor context)
    {
        IngredientCategoryId GetExcludedId()
        {
            string routeCategoryId = context.HttpContext!.GetRouteData().Values["categoryId"]!.ToString()!;
            return new IngredientCategoryId(Guid.Parse(routeCategoryId));
        }

        RuleFor(request => request.Name)
            .Cascade(CascadeMode.Stop)
            .ValidateIngredientCategoryName()
            .MustHaveUniqueIngredientCategoryName(
                dbContext,
                _ => GetExcludedId(),
                "A category with this name already exists.");
    }
}

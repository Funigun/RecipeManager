using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.CreateShoppingListCategory;

public sealed class CreateShoppingListCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<CreateShoppingListCategoryRequest>
{
    public Task<bool> IsAuthorized(CreateShoppingListCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class CreateShoppingListCategoryValidationPolicy : BaseValidator<CreateShoppingListCategoryRequest>
{
    public CreateShoppingListCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Shopping-list category name is required.")
            .MaximumLength(100)
            .WithMessage("Shopping-list category name must not exceed 100 characters.");

        When(request => !string.IsNullOrWhiteSpace(request.Name), () =>
        {
            RuleFor(request => request.Name)
                .MustAsync(async (name, cancellationToken) =>
                    !await dbContext.ShoppingListCategories.AnyAsync(
                        category => category.Name == name,
                        cancellationToken))
                .WithMessage("Shopping-list category name must be unique.");
        });
    }
}

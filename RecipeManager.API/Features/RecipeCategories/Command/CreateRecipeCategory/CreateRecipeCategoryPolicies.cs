using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.Validators;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.CreateRecipeCategory;

public sealed class CreateRecipeCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<CreateRecipeCategoryRequest>
{
    public Task<bool> IsAuthorized(CreateRecipeCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class CreateRecipeCategoryValidationPolicy : BaseValidator<CreateRecipeCategoryRequest>
{
    public CreateRecipeCategoryValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(request => request.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name?.Trim()))
            .WithMessage("Recipe category name is required.")
            .Must(name =>
                string.IsNullOrWhiteSpace(name)
                || name.Trim().Length <= RecipeCategoryDomainValidator.RecipeCategoryNameMaxLength)
            .WithMessage("Recipe category name must not exceed 100 characters.");

        When(
            request =>
                !string.IsNullOrWhiteSpace(request.Name)
                && request.Name.Trim().Length <= RecipeCategoryDomainValidator.RecipeCategoryNameMaxLength,
            () =>
            {
                RuleFor(request => request.Name)
                    .MustAsync(async (name, cancellationToken) =>
                    {
                        string trimmedName = name!.Trim();
                        return !await dbContext.RecipeCategories.AnyAsync(
                            category => EF.Functions.Collate(category.Name.Trim(), "Latin1_General_100_CI_AS")
                                == trimmedName,
                            cancellationToken);
                    })
                    .WithMessage("Recipe category name must be unique.");
            });

        RuleFor(request => request.Type)
            .Must(type =>
                !string.IsNullOrWhiteSpace(type)
                && Enum.GetNames<RecipeCategoryType>().Contains(type, StringComparer.Ordinal))
            .WithMessage("Select a supported recipe category type.");
    }
}

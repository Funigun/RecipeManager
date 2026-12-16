using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.Validators;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.UpdateRecipeCategory;

public sealed class UpdateRecipeCategoryAuthorizationPolicy(ICurrentUser currentUser)
    : IAuthorizationPolicy<UpdateRecipeCategoryRequest>
{
    public Task<bool> IsAuthorized(UpdateRecipeCategoryRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class UpdateRecipeCategoryValidationPolicy : BaseValidator<UpdateRecipeCategoryRequest>
{
    public UpdateRecipeCategoryValidationPolicy(IAppDbContext dbContext, IHttpContextAccessor context)
    {
        RecipeCategoryId GetExcludedId()
        {
            string routeCategoryId = context.HttpContext!.GetRouteData().Values["categoryId"]!.ToString()!;
            return new RecipeCategoryId(Guid.Parse(routeCategoryId));
        }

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
                        RecipeCategoryId excludedId = GetExcludedId();
                        return !await dbContext.RecipeCategories.AnyAsync(
                            category => category.Id != excludedId
                                && EF.Functions.Collate(category.Name.Trim(), "Latin1_General_100_CI_AS")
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

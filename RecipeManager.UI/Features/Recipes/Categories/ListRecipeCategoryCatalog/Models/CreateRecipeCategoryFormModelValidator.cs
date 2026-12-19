using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;
using RecipeManager.UI.Features.Shared.Validation;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed class CreateRecipeCategoryFormModelValidator : BaseValidator<CreateRecipeCategoryFormModel>
{
    public CreateRecipeCategoryFormModelValidator(
        IStringLocalizer<RecipeCategoryCatalogResources> localizer,
        IReadOnlyCollection<string> supportedTypeIds)
    {
        RuleFor(model => model.Name)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name?.Trim()))
            .WithMessage(localizer["NameRequired"])
            .Must(name => string.IsNullOrWhiteSpace(name) || name.Trim().Length <= 100)
            .WithMessage(localizer["NameTooLong"]);

        RuleFor(model => model.Type)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(localizer["TypeRequired"])
            .Must(type => supportedTypeIds.Contains(type, StringComparer.OrdinalIgnoreCase))
            .WithMessage(localizer["TypeInvalid"]);
    }
}

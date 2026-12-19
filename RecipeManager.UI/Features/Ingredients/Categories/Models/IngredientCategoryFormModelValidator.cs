using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Ingredients.Categories.Shared;
using RecipeManager.UI.Features.Shared.Validation;

namespace RecipeManager.UI.Features.Ingredients.Categories.Models;

public sealed class IngredientCategoryFormModelValidator : BaseValidator<IngredientCategoryFormModel>
{
    public IngredientCategoryFormModelValidator(IStringLocalizer<IngredientCategoriesResources> localizer)
    {
        RuleFor(model => model.Name)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name?.Trim()))
            .WithMessage(localizer["NameRequired"])
            .Must(name => string.IsNullOrWhiteSpace(name) || name.Trim().Length <= 100)
            .WithMessage(localizer["NameTooLong"]);
    }
}

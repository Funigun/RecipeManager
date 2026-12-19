using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.MealPlanner.Categories.Shared;
using RecipeManager.UI.Features.Shared.Validation;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Models;

public sealed class CreateMealCategoryFormModelValidator : BaseValidator<CreateMealCategoryFormModel>
{
    public CreateMealCategoryFormModelValidator(IStringLocalizer<MealCategoriesResources> localizer)
    {
        RuleFor(model => model.Name)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage(localizer["NameRequired"])
            .Must(name => string.IsNullOrWhiteSpace(name) || name.Trim().Length <= 100)
            .WithMessage(localizer["NameTooLong"]);
    }
}

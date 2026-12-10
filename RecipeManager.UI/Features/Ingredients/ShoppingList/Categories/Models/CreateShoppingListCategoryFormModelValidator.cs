using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories;
using RecipeManager.UI.Features.Shared.Validation;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;

public sealed class CreateShoppingListCategoryFormModelValidator : BaseValidator<CreateShoppingListCategoryFormModel>
{
    public CreateShoppingListCategoryFormModelValidator(IStringLocalizer<ShoppingListCategoriesView> localizer)
    {
        RuleFor(model => model.Name)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage(localizer["NameRequired"])
            .MaximumLength(100)
            .WithMessage(localizer["NameTooLong"]);
    }
}

using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Shared.Validation;

namespace RecipeManager.UI.Features.Account.Login.Models;

public sealed class SignInFormModelValidator : BaseValidator<SignInFormModel>
{
    public SignInFormModelValidator(IStringLocalizer<AuthenticationDialog> localizer)
    {
        RuleFor(model => model.UserName)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage(localizer["UsernameRequired"])
            .MaximumLength(15)
            .WithMessage(localizer["UsernameTooLong"]);

        RuleFor(model => model.Password)
            .Must(password => !string.IsNullOrWhiteSpace(password))
            .WithMessage(localizer["PasswordRequired"]);
    }
}

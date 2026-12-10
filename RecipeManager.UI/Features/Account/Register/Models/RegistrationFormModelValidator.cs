using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Shared.Validation;

namespace RecipeManager.UI.Features.Account.Register.Models;

public sealed class RegistrationFormModelValidator : BaseValidator<RegistrationFormModel>
{
    private readonly EmailAddressAttribute _emailAddressValidator = new();

    public RegistrationFormModelValidator(IStringLocalizer<AuthenticationDialog> localizer)
    {
        RuleFor(model => model.UserName)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage(localizer["UsernameRequired"])
            .MaximumLength(15)
            .WithMessage(localizer["UsernameTooLong"]);

        RuleFor(model => model.Email)
            .Cascade(CascadeMode.Stop)
            .Must(email => !string.IsNullOrWhiteSpace(email))
            .WithMessage(localizer["EmailRequired"])
            .Must(email => _emailAddressValidator.IsValid(email))
            .WithMessage(localizer["EmailInvalid"]);

        RuleFor(model => model.Password)
            .Must(password => !string.IsNullOrEmpty(password))
            .WithMessage(localizer["PasswordRequired"]);

        When(model => !string.IsNullOrEmpty(model.Password), () =>
        {
            RuleFor(model => model.Password)
                .MinimumLength(10)
                .WithMessage(localizer["PasswordTooShort"]);

            RuleFor(model => model.Password)
                .Must(password => password.Any(character => character is >= 'a' and <= 'z'))
                .WithMessage(localizer["PasswordLowercase"]);

            RuleFor(model => model.Password)
                .Must(password => password.Any(character => character is >= 'A' and <= 'Z'))
                .WithMessage(localizer["PasswordUppercase"]);

            RuleFor(model => model.Password)
                .Must(password => password.Any(character => character is >= '0' and <= '9'))
                .WithMessage(localizer["PasswordDigit"]);

            RuleFor(model => model.Password)
                .Must(password => password.Any(character =>
                    character is not (>= 'a' and <= 'z') and
                    not (>= 'A' and <= 'Z') and
                    not (>= '0' and <= '9')))
                .WithMessage(localizer["PasswordSpecial"]);
        });

        RuleFor(model => model.ConfirmPassword)
            .Must(password => !string.IsNullOrEmpty(password))
            .WithMessage(localizer["ConfirmPasswordRequired"]);

        RuleFor(model => model.ConfirmPassword)
            .Equal(model => model.Password)
            .WithMessage(localizer["PasswordMismatch"])
            .When(model => !string.IsNullOrEmpty(model.ConfirmPassword));
    }
}

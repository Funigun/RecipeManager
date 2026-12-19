using FluentValidation;
using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Shared.Validation;
using RecipeManager.UI.Features.Units.Shared;

namespace RecipeManager.UI.Features.Units.Models;

public sealed class UnitFormModelValidator : BaseValidator<UnitFormModel>
{
    public UnitFormModelValidator(IStringLocalizer<UnitsResources> localizer)
    {
        RuleFor(model => model.Name)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage(localizer["UnitNameRequired"])
            .MaximumLength(50)
            .WithMessage(localizer["UnitNameTooLong"]);

        When(model => model.ShortName is not null, () =>
        {
            RuleFor(model => model.ShortName)
                .Cascade(CascadeMode.Stop)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage(localizer["UnitShortNameInvalid"])
                .MaximumLength(25)
                .WithMessage(localizer["UnitShortNameTooLong"]);
        });

        RuleFor(model => model.PluralName)
            .Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage(localizer["UnitPluralNameRequired"])
            .MaximumLength(55)
            .WithMessage(localizer["UnitPluralNameTooLong"]);

        RuleFor(model => model.PluralShortName)
            .MaximumLength(30)
            .When(model => model.PluralShortName is not null)
            .WithMessage(localizer["UnitPluralShortNameTooLong"]);

        RuleFor(model => model.Group)
            .Must(group => group is "Weight" or "Volume" or "Quantity")
            .WithMessage(localizer["UnitGroupRequired"]);

        RuleFor(model => model.ConversionFactor)
            .Must((model, factor) =>
                factor > 0 &&
                decimal.Round(factor, 2) == factor &&
                (!model.IsReferenceUnit || factor == 1m))
            .WithMessage(localizer["UnitConversionFactorInvalid"]);
    }
}

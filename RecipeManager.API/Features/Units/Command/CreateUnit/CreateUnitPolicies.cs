using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Units.Command.CreateUnit;

public sealed class CreateUnitAuthorizationPolicy(ICurrentUser currentUser) : IAuthorizationPolicy<CreateUnitRequest>
{
    public Task<bool> IsAuthorized(CreateUnitRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class CreateUnitValidationPolicy : BaseValidator<CreateUnitRequest>
{
    public CreateUnitValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(x => x.Name)
            .ValidateUnitName()
            .MustHaveUniqueUnitName(dbContext, "Unit Name must be unique");

        When(x => x.ShortName is not null, () =>
        {
            RuleFor(x => x.ShortName)
                .ValidateUnitShortName()
                .MustHaveUniqueUnitShortName(dbContext, "Unit Short Name must be unique");
        });

        RuleFor(x => x.PluralName)
            .ValidateUnitPluralName();

        When(x => x.PluralShortName is not null, () =>
        {
            RuleFor(x => x.PluralShortName)
                .ValidateUnitPluralShortName();
        });

        RuleFor(x => x.IsReferenceUnit)
            .MustBeOnlyReferenceUnitInGroup(
                dbContext,
                request => (UnitGroup)request.Group,
                _ => null,
                "Group already has a reference unit");

        RuleFor(x => x.Group)
            .Must(group => group.IsUnitGroup())
            .WithMessage(UnitDomainValidator.UnitGroupValidationMessage)
            .WithName("Unit Group");

        RuleFor(x => x.ConversionFactor)
            .ValidateUnitConversionFactor(request => request.IsReferenceUnit);
    }
}

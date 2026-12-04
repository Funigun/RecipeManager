using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Units.Command.UpdateUnit;

public sealed class UpdateUnitAuthorizationPolicy(ICurrentUser currentUser) : IAuthorizationPolicy<UpdateUnitRequest>
{
    public Task<bool> IsAuthorized(UpdateUnitRequest request)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class UpdateUnitValidationPolicy : BaseValidator<UpdateUnitRequest>
{
    public UpdateUnitValidationPolicy(IAppDbContext dbContext, IHttpContextAccessor context)
    {
        UnitId GetExcludedId()
        {
            string routeUnitId = context.HttpContext!.GetRouteData().Values["unitId"]!.ToString()!;
            return new UnitId(Guid.Parse(routeUnitId));
        }

        RuleFor(x => x.Name)
            .ValidateUnitName()
            .MustHaveUniqueUnitName(dbContext, GetExcludedId, "Unit Name must be unique");

        When(x => x.ShortName is not null, () =>
        {
            RuleFor(x => x.ShortName)
                .ValidateUnitShortName()
                .MustHaveUniqueUnitShortName(dbContext, GetExcludedId, "Unit Short Name must be unique");
        });

        RuleFor(x => x.PluralName)
            .ValidateUnitPluralName();

        When(x => x.PluralShortName is not null, () =>
        {
            RuleFor(x => x.PluralShortName)
                .ValidateUnitPluralShortName();
        });

        RuleFor(x => x.IsBaseUnit)
            .ValidateUnitIsReferenceUnit()
            .MustBeOnlyReferenceUnitInGroup(
                dbContext,
                request => (UnitGroup)request.Group,
                _ => GetExcludedId(),
                "Group already has a reference unit");

        RuleFor(x => x.Group)
            .Must(group => group.IsUnitGroup())
            .WithMessage("Invalid unit group")
            .WithName("Unit Group");

        RuleFor(x => x.Group)
            .MustAsync(async (request, group, cancellationToken) =>
                request.IsBaseUnit || await dbContext.Units.AnyAsync(
                    unit => unit.Group == (UnitGroup)group && unit.IsReferenceUnit,
                    cancellationToken))
            .WithMessage("The unit group must have a reference unit");

        RuleFor(x => x.Group)
            .MustAsync(async (_, group, cancellationToken) =>
            {
                UnitId excludedId = GetExcludedId();
                return !await dbContext.Units.AnyAsync(
                    unit => unit.Id == excludedId
                        && unit.IsReferenceUnit
                        && unit.Group != (UnitGroup)group,
                    cancellationToken);
            })
            .WithMessage("A group's reference unit cannot change groups");

        When(x => x.PrimaryUnit is not null, () =>
        {
            RuleFor(x => x.PrimaryUnit)
                .MustAsync(async (request, id, cancellationToken) =>
                    id is null || await dbContext.Units.AnyAsync(
                        unit => unit.Id == new UnitId(id.Value)
                            && unit.Group == (UnitGroup)request.Group
                            && unit.IsReferenceUnit,
                        cancellationToken))
                .WithMessage("Primary Unit must reference a reference unit in the same group");
        });

        RuleFor(x => x.ConversionFactor)
            .ValidateUnitConversionFactor(request => request.IsBaseUnit);

        When(request => !request.IsBaseUnit, () =>
        {
            RuleFor(x => x.IsBaseUnit)
                .MustAsync(async (_, _, cancellationToken) =>
                {
                    UnitId excludedId = GetExcludedId();
                    return !await dbContext.Units.AnyAsync(
                        unit => unit.Id == excludedId && unit.IsReferenceUnit,
                        cancellationToken);
                })
                .WithMessage("Use the replace-reference operation to change a group's reference unit");
        });
    }
}

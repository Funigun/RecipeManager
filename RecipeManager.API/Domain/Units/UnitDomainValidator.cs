using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Units;

public sealed class UnitDomainValidator : IDomainModelValidator<Unit>
{
    public const int UnitNameMaxLength = 50;
    public const int UnitShortNameMaxLength = 25;
    public const int UnitPluralNameMaxLength = 55;
    public const int UnitPluralShortNameMaxLength = 30;

    public void Validate(Unit entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > UnitNameMaxLength)
        {
            throw new DomainValidationException("Unit name is required and must not exceed 50 characters.");
        }

        if (entity.ShortName?.Length > UnitShortNameMaxLength)
        {
            throw new DomainValidationException("Unit short name must not exceed 25 characters.");
        }

        if (string.IsNullOrWhiteSpace(entity.PluralName) || entity.PluralName.Length > UnitPluralNameMaxLength)
        {
            throw new DomainValidationException("Unit plural name is required and must not exceed 55 characters.");
        }

        if (entity.PluralShortName?.Length > UnitPluralShortNameMaxLength)
        {
            throw new DomainValidationException("Unit plural short name must not exceed 30 characters.");
        }

        if (!Enum.IsDefined(entity.Group))
        {
            throw new DomainValidationException("Unit group must be Weight, Volume, or Quantity.");
        }

        if (entity.ConversionFactor <= 0 ||
            decimal.Round(entity.ConversionFactor, 2) != entity.ConversionFactor ||
            (entity.IsReferenceUnit && entity.ConversionFactor != 1))
        {
            throw new DomainValidationException("Unit conversion factor must be positive, have at most 2 decimal places, and equal 1 for a reference unit.");
        }
    }
}

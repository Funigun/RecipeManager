using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Domain.Units.Enums;

namespace RecipeManager.Api.Domain.Units;

public sealed class Unit : AuditableEntity, IEntity<UnitId>
{
    public UnitId Id { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string? ShortName { get; set; }

    public string PluralName { get; set; }

    public string? PluralShortName { get; set; }

    public UnitGroup Group { get; set; }

    public bool IsReferenceUnit { get; set; }

    public decimal ConversionFactor { get; set; }

    public Unit()
    {
    }

    public static Unit Create(string name, string? shortName, string pluralName, string? pluralShortName, UnitGroup group, bool isReferenceUnit, decimal conversionFactor)
    {
        return new()
        {
            Name = name,
            ShortName = shortName,
            PluralName = pluralName,
            PluralShortName = pluralShortName,
            Group = group,
            IsReferenceUnit = isReferenceUnit,
            ConversionFactor = conversionFactor
        };
    }

    public void Update(string name, string? shortName, string pluralName, string? pluralShortName, UnitGroup group, bool isReferenceUnit, decimal conversionFactor)
    {
        Name = name;
        ShortName = shortName;
        PluralName = pluralName;
        PluralShortName = pluralShortName;
        Group = group;
        IsReferenceUnit = isReferenceUnit;
        ConversionFactor = conversionFactor;
    }
}

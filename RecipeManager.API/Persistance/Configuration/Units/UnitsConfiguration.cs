using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Persistance.Configuration.Units;

public class UnitsConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Unit", table =>
        {
            table.HasCheckConstraint(
                "CK_Unit_Group",
                "[Group] IN (0, 1, 2)");
            table.HasCheckConstraint(
                "CK_Unit_ConversionFactor",
                "[ConversionFactor] > 0 AND ([IsReferenceUnit] = 0 OR [ConversionFactor] = 1)");
        });

        builder.Property(unit => unit.Id)
               .ValueGeneratedOnAdd();

        builder.Property(unit => unit.Name)
               .HasMaxLength(UnitDomainValidator.UnitNameMaxLength)
               .IsRequired(true);

        builder.Property(unit => unit.ShortName)
               .HasMaxLength(UnitDomainValidator.UnitShortNameMaxLength)
               .IsRequired(false);

        builder.Property(unit => unit.PluralName)
               .HasMaxLength(UnitDomainValidator.UnitPluralNameMaxLength)
               .IsRequired(true);

        builder.Property(unit => unit.PluralShortName)
               .HasMaxLength(UnitDomainValidator.UnitPluralShortNameMaxLength)
               .IsRequired(false);

        builder.Property(unit => unit.IsReferenceUnit)
               .IsRequired(true);

        builder.Property(unit => unit.ConversionFactor)
               .HasPrecision(18, 2)
               .IsRequired();

        builder.HasIndex(unit => unit.Name)
               .IsUnique();

        builder.HasIndex(unit => unit.ShortName)
               .IsUnique()
               .HasFilter("[ShortName] IS NOT NULL");

        builder.HasIndex(unit => unit.Group)
               .IsUnique()
               .HasFilter("[IsReferenceUnit] = 1");
    }
}

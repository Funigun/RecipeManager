using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Persistance.Configuration.Units;

public class UnitsConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Unit");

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

        builder.HasIndex(unit => unit.Group)
               .IsUnique()
               .HasFilter("[IsReferenceUnit] = 1");
    }
}

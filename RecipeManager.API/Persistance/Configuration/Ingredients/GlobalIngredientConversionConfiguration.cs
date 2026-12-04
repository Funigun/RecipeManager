using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients;

public sealed class GlobalIngredientConversionConfiguration : IEntityTypeConfiguration<GlobalIngredientConversion>
{
    public void Configure(EntityTypeBuilder<GlobalIngredientConversion> builder)
    {
        builder.ToTable("GlobalIngredientConversion", table =>
        {
            table.HasCheckConstraint(
                "CK_GlobalIngredientConversion_Ratio",
                "[Ratio] > 0");
        });

        builder.Property(conversion => conversion.Ratio)
               .HasPrecision(18, 6)
               .IsRequired();

        builder.HasOne(conversion => conversion.AlternateUnit)
               .WithMany()
               .HasForeignKey("AlternateUnitId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("GlobalIngredientId", "AlternateUnitId")
               .IsUnique();
    }
}

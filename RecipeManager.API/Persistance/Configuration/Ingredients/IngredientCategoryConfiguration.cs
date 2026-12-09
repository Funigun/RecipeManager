using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients;

public sealed class IngredientCategoryConfiguration : IEntityTypeConfiguration<IngredientCategory>
{
    public void Configure(EntityTypeBuilder<IngredientCategory> builder)
    {
        builder.ToTable("IngredientCategory", table =>
        {
            table.HasCheckConstraint(
                "CK_IngredientCategory_Status",
                "[Status] IN (0, 1)");
        });

        builder.Property(category => category.Id)
               .ValueGeneratedOnAdd();

        builder.Property(category => category.Name)
               .HasMaxLength(IngredientCategoryDomainValidator.CategoryNameMaxLength)
               .UseCollation("Latin1_General_100_CI_AS")
               .IsRequired(true);

        builder.Property(category => category.Status)
               .IsRequired();

        builder.HasIndex(category => category.Name)
               .IsUnique();
    }
}

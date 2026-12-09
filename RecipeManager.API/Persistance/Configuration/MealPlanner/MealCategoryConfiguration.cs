using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Persistance.Configuration.MealPlanner;

public sealed class MealCategoryConfiguration : IEntityTypeConfiguration<MealCategory>
{
    public void Configure(EntityTypeBuilder<MealCategory> builder)
    {
        builder.ToTable("MealCategory", table =>
        {
            table.HasCheckConstraint("CK_MealCategory_Status", "[Status] IN (0, 1)");
        });

        builder.Property(category => category.Id)
               .ValueGeneratedOnAdd();

        builder.Property(category => category.Name)
               .HasMaxLength(MealCategoryDomainValidator.NameMaxLength)
               .UseCollation("Latin1_General_100_CI_AS")
               .IsRequired();

        builder.Property(category => category.Status)
               .HasDefaultValue(MealCategoryStatus.Active)
               .IsRequired();

        builder.HasIndex(category => category.Name)
               .IsUnique();
    }
}

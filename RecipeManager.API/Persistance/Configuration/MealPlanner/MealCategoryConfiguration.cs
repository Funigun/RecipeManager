using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Persistance.Configuration.MealPlanner;

public sealed class MealCategoryConfiguration : IEntityTypeConfiguration<MealCategory>
{
    public void Configure(EntityTypeBuilder<MealCategory> builder)
    {
        builder.ToTable("MealCategory");

        builder.Property(category => category.Id)
               .ValueGeneratedOnAdd();

        builder.Property(category => category.Name)
               .HasMaxLength(MealCategoryDomainValidator.NameMaxLength)
               .IsRequired();

        builder.HasIndex(category => category.Name)
               .IsUnique();
    }
}

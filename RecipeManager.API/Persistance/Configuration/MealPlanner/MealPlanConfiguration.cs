using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Persistance.Configuration.MealPlanner;

public sealed class MealPlanConfiguration : IEntityTypeConfiguration<MealPlan>
{
    public void Configure(EntityTypeBuilder<MealPlan> builder)
    {
        builder.ToTable("MealPlan");

        builder.Property(plan => plan.Id)
               .ValueGeneratedOnAdd();

        builder.Property(plan => plan.OwnerId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(plan => plan.Date)
               .IsRequired();

        builder.HasIndex(plan => new { plan.OwnerId, plan.Date })
               .IsUnique();

        builder.HasMany(plan => plan.Entries)
               .WithOne(entry => entry.MealPlan)
               .HasForeignKey("MealPlanId")
               .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(plan => plan.Entries)
               .HasField("_entries")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

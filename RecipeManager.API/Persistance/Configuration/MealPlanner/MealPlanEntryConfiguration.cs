using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.MealPlan;

namespace RecipeManager.Api.Persistance.Configuration.MealPlanner;

public sealed class MealPlanEntryConfiguration : IEntityTypeConfiguration<MealPlanEntry>
{
    public void Configure(EntityTypeBuilder<MealPlanEntry> builder)
    {
        builder.ToTable("MealPlanEntry");

        builder.HasKey(entry => entry.Id);

        builder.HasOne(entry => entry.Dish)
               .WithMany()
               .HasForeignKey("DishId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entry => entry.Recipe)
               .WithMany()
               .HasForeignKey("RecipeId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entry => entry.MealCategory)
               .WithMany()
               .HasForeignKey("MealCategoryId")
               .OnDelete(DeleteBehavior.Restrict);
    }
}

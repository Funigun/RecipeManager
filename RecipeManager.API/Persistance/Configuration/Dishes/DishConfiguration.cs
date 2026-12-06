using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Dishes;

namespace RecipeManager.Api.Persistance.Configuration.Dishes;

public sealed class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.ToTable("Dish", table =>
        {
            table.HasCheckConstraint(
                "CK_Dish_Nutrition",
                "[NutritionCalories] IS NULL OR ([NutritionCalories] >= 0 AND [NutritionCarbohydrates] >= 0 AND [NutritionFats] >= 0 AND [NutritionProteins] >= 0)");
        });

        builder.Property(dish => dish.Id)
               .ValueGeneratedOnAdd();

        builder.Property(dish => dish.OwnerId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(dish => dish.Name)
               .HasMaxLength(DishDomainValidator.NameMaxLength)
               .IsRequired();

        builder.Property(dish => dish.ImageUrl)
               .HasMaxLength(DishDomainValidator.ImageUrlMaxLength)
               .IsRequired();

        builder.OwnsOne(dish => dish.Nutrition, nutrition =>
        {
            nutrition.Property(value => value.Calories)
                     .HasColumnName("NutritionCalories");
            nutrition.Property(value => value.Carbohydrates)
                     .HasColumnName("NutritionCarbohydrates")
                     .HasPrecision(18, 6);
            nutrition.Property(value => value.Fats)
                     .HasColumnName("NutritionFats")
                     .HasPrecision(18, 6);
            nutrition.Property(value => value.Proteins)
                     .HasColumnName("NutritionProteins")
                     .HasPrecision(18, 6);
        });

        builder.Navigation(dish => dish.Recipes)
               .HasField("_recipes")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

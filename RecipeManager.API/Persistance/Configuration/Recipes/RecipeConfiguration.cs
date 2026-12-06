using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Validators;

namespace RecipeManager.Api.Persistance.Configuration.Recipes;

public sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipe", table =>
        {
            table.HasCheckConstraint(
                "CK_Recipe_NumberOfServings",
                "[NumberOfServings] >= 1");
            table.HasCheckConstraint(
                "CK_Recipe_OutputAmount",
                "[OutputAmount] > 0");
            table.HasCheckConstraint(
                "CK_Recipe_Nutrition",
                "[NutritionCalories] >= 0 AND [NutritionCarbohydrates] >= 0 AND [NutritionFats] >= 0 AND [NutritionProteins] >= 0 AND [NutritionBasisAmount] > 0");
            table.HasCheckConstraint(
                "CK_Recipe_Difficulty",
                "[Difficulty] IN (0, 1, 2, 3)");
        });

        builder.Property(recipe => recipe.Id)
               .ValueGeneratedOnAdd();

        builder.Property(recipe => recipe.OwnerId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(recipe => recipe.Title)
               .HasMaxLength(RecipeDomainValidator.RecipeTitleMaxLength)
               .IsRequired();

        builder.Property(recipe => recipe.Description)
               .HasMaxLength(RecipeDomainValidator.RecipeDescriptionMaxLength);

        builder.Property(recipe => recipe.ImageUrl)
               .HasMaxLength(2000);

        builder.Property(recipe => recipe.VideoUrl)
               .HasMaxLength(2000);

        builder.Property(recipe => recipe.NumberOfServings)
               .IsRequired();

        builder.OwnsOne(recipe => recipe.OutputAmount, output =>
        {
            output.Property(amount => amount.Amount)
                  .HasColumnName("OutputAmount")
                  .HasPrecision(18, 6)
                  .IsRequired();

            output.Property<Domain.Units.UnitId>("UnitId")
                  .HasColumnName("OutputUnitId")
                  .IsRequired();

            output.HasOne(amount => amount.Unit)
                  .WithMany()
                  .HasForeignKey("UnitId")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.OwnsOne(recipe => recipe.Nutrition, nutrition =>
        {
            nutrition.Property(value => value.Calories)
                     .HasColumnName("NutritionCalories")
                     .IsRequired();

            nutrition.Property(value => value.Carbohydrates)
                     .HasColumnName("NutritionCarbohydrates")
                     .HasPrecision(18, 6)
                     .IsRequired();

            nutrition.Property(value => value.Fats)
                     .HasColumnName("NutritionFats")
                     .HasPrecision(18, 6)
                     .IsRequired();

            nutrition.Property(value => value.Proteins)
                     .HasColumnName("NutritionProteins")
                     .HasPrecision(18, 6)
                     .IsRequired();

            nutrition.Property(value => value.BasisAmount)
                     .HasColumnName("NutritionBasisAmount")
                     .HasPrecision(18, 6)
                     .IsRequired();

            nutrition.Property<Domain.Units.UnitId>("BasisUnitId")
                     .HasColumnName("NutritionBasisUnitId")
                     .IsRequired();

            nutrition.HasOne(value => value.BasisUnit)
                     .WithMany()
                     .HasForeignKey("BasisUnitId")
                     .OnDelete(DeleteBehavior.Restrict);
        });

        builder.HasMany(recipe => recipe.Ingredients)
               .WithOne(ingredient => ingredient.Recipe)
               .HasForeignKey("RecipeId")
               .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsMany(recipe => recipe.Sections, section =>
        {
            section.ToTable("RecipeSection", table =>
            {
                table.HasCheckConstraint(
                    "CK_RecipeSection_Type",
                    "[Type] IN (0, 1, 2, 3)");
            });
            section.WithOwner()
                   .HasForeignKey("RecipeId");
            section.Property<int>("Id");
            section.HasKey("Id");
            section.Property(value => value.Type)
                   .IsRequired();
            section.HasIndex("RecipeId", nameof(Domain.Recipes.ValueObjects.RecipeSection.Type))
                   .IsUnique();

            section.OwnsMany(value => value.Steps, step =>
            {
                step.ToTable("RecipeStep", table =>
                {
                    table.HasCheckConstraint(
                        "CK_RecipeStep_Order",
                        "[StepOrder] >= 1");
                });
                step.WithOwner()
                    .HasForeignKey("RecipeSectionId");
                step.Property<int>("RecipeSectionId");
                step.HasKey("RecipeSectionId", nameof(Domain.Recipes.ValueObjects.RecipeStep.Order));
                step.Property(value => value.Order)
                    .HasColumnName("StepOrder")
                    .IsRequired();
                step.Property(value => value.Description)
                    .HasMaxLength(RecipeDomainValidator.RecipeStepDescriptionMaxLength)
                    .IsRequired();
                step.Property(value => value.ImageUrl)
                    .HasMaxLength(2000);
            });

            section.Navigation(value => value.Steps)
                   .HasField("_steps")
                   .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        builder.HasMany(recipe => recipe.Categories)
               .WithMany()
               .UsingEntity(join => join.ToTable("RecipeToRecipeCategory"));

        builder.HasOne(recipe => recipe.Dish)
               .WithMany(dish => dish.Recipes)
               .HasForeignKey("DishId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(recipe => recipe.Ingredients)
               .HasField("_ingredients")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(recipe => recipe.Sections)
               .HasField("_sections")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(recipe => recipe.Categories)
               .HasField("_categories")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(recipe => recipe.PreparedGlobalIngredients)
               .HasField("_preparedGlobalIngredients")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(recipe => recipe.PreparedPrivateIngredients)
               .HasField("_preparedPrivateIngredients")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

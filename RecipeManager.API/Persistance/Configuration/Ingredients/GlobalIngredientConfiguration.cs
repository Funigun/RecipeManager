using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients;

public sealed class GlobalIngredientConfiguration : IEntityTypeConfiguration<GlobalIngredient>
{
    public void Configure(EntityTypeBuilder<GlobalIngredient> builder)
    {
        builder.ToTable("GlobalIngredient", table =>
        {
            table.HasCheckConstraint(
                "CK_GlobalIngredient_ShoppingListCategory",
                "[PreparationRecipeId] IS NOT NULL OR [ShoppingListCategoryId] IS NOT NULL");
            table.HasCheckConstraint(
                "CK_GlobalIngredient_Status",
                "[Status] IN (0, 1)");
        });

        builder.Property(ingredient => ingredient.Id)
               .ValueGeneratedOnAdd();

        builder.Property(ingredient => ingredient.Name)
               .HasMaxLength(IngredientDomainConstraints.NameMaxLength)
               .IsRequired();

        builder.Property(ingredient => ingredient.Status)
               .IsRequired();

        builder.HasOne(ingredient => ingredient.PrimaryUnit)
               .WithMany()
               .HasForeignKey("PrimaryUnitId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.ShoppingListCategory)
               .WithMany()
               .HasForeignKey("ShoppingListCategoryId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.PreparationRecipe)
               .WithMany(recipe => recipe.PreparedGlobalIngredients)
               .HasForeignKey("PreparationRecipeId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("PreparationRecipeId")
               .IsUnique()
               .HasFilter("[PreparationRecipeId] IS NOT NULL");

        builder.HasMany(ingredient => ingredient.Categories)
               .WithMany()
               .UsingEntity(join =>
               {
                   join.ToTable("GlobalIngredientToIngredientCategory");
                   join.HasOne(typeof(IngredientCategory))
                       .WithMany()
                       .HasForeignKey("CategoriesId")
                       .OnDelete(DeleteBehavior.Restrict);
               });

        builder.HasMany(ingredient => ingredient.Conversions)
               .WithOne(conversion => conversion.GlobalIngredient)
               .HasForeignKey("GlobalIngredientId")
               .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(ingredient => ingredient.Categories)
               .HasField("_categories")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(ingredient => ingredient.Conversions)
               .HasField("_conversions")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

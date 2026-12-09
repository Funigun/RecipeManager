using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients;

public sealed class PrivateIngredientConfiguration : IEntityTypeConfiguration<PrivateIngredient>
{
    public void Configure(EntityTypeBuilder<PrivateIngredient> builder)
    {
        builder.ToTable("PrivateIngredient", table =>
        {
            table.HasCheckConstraint(
                "CK_PrivateIngredient_ShoppingListCategory",
                "[PreparationRecipeId] IS NOT NULL OR [ShoppingListCategoryId] IS NOT NULL");
            table.HasCheckConstraint(
                "CK_PrivateIngredient_Status",
                "[Status] IN (0, 1)");
        });

        builder.Property(ingredient => ingredient.Id)
               .ValueGeneratedOnAdd();

        builder.Property(ingredient => ingredient.OwnerId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(ingredient => ingredient.Name)
               .HasMaxLength(IngredientDomainConstraints.NameMaxLength)
               .IsRequired();

        builder.Property(ingredient => ingredient.Status)
               .IsRequired();

        builder.HasOne(ingredient => ingredient.PrimaryUnit)
               .WithMany()
               .HasForeignKey("PrimaryUnitId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.MappedGlobalIngredient)
               .WithMany()
               .HasForeignKey("MappedGlobalIngredientId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.ShoppingListCategory)
               .WithMany()
               .HasForeignKey("ShoppingListCategoryId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.PreparationRecipe)
               .WithMany(recipe => recipe.PreparedPrivateIngredients)
               .HasForeignKey("PreparationRecipeId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("PreparationRecipeId")
               .IsUnique()
               .HasFilter("[PreparationRecipeId] IS NOT NULL");

        builder.HasMany(ingredient => ingredient.Categories)
               .WithMany()
               .UsingEntity(join =>
               {
                   join.ToTable("PrivateIngredientToIngredientCategory");
                   join.HasOne(typeof(IngredientCategory))
                       .WithMany()
                       .HasForeignKey("CategoriesId")
                       .OnDelete(DeleteBehavior.Restrict);
               });

        builder.Navigation(ingredient => ingredient.Categories)
               .HasField("_categories")
               .UsePropertyAccessMode(PropertyAccessMode.Field);

    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Recipes;

namespace RecipeManager.Api.Persistance.Configuration.Recipes;

public sealed class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.ToTable("RecipeIngredient", table =>
        {
            table.HasCheckConstraint(
                "CK_RecipeIngredient_ExactlyOneIngredient",
                "([GlobalIngredientId] IS NOT NULL AND [PrivateIngredientId] IS NULL) OR ([GlobalIngredientId] IS NULL AND [PrivateIngredientId] IS NOT NULL)");
            table.HasCheckConstraint(
                "CK_RecipeIngredient_Amount",
                "[Amount] > 0");
        });

        builder.HasKey(ingredient => ingredient.Id);

        builder.Property(ingredient => ingredient.Amount)
               .HasPrecision(18, 6)
               .IsRequired();

        builder.HasOne(ingredient => ingredient.GlobalIngredient)
               .WithMany()
               .HasForeignKey("GlobalIngredientId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.PrivateIngredient)
               .WithMany()
               .HasForeignKey("PrivateIngredientId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ingredient => ingredient.Unit)
               .WithMany()
               .HasForeignKey("UnitId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("RecipeId", "GlobalIngredientId")
               .IsUnique()
               .HasFilter("[GlobalIngredientId] IS NOT NULL");

        builder.HasIndex("RecipeId", "PrivateIngredientId")
               .IsUnique()
               .HasFilter("[PrivateIngredientId] IS NOT NULL");
    }
}

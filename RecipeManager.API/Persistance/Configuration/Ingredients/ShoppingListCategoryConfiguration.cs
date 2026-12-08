using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Persistance.Configuration.Ingredients;

public sealed class ShoppingListCategoryConfiguration : IEntityTypeConfiguration<ShoppingListCategory>
{
    public void Configure(EntityTypeBuilder<ShoppingListCategory> builder)
    {
        builder.ToTable("ShoppingListCategory", table =>
        {
            table.HasCheckConstraint(
                "CK_ShoppingListCategory_Position",
                "[Position] >= 0");
            table.HasCheckConstraint(
                "CK_ShoppingListCategory_Status",
                "[Status] IN (0, 1)");
        });

        builder.Property(category => category.Id)
               .ValueGeneratedOnAdd();

        builder.Property(category => category.Name)
               .HasMaxLength(IngredientDomainConstraints.CategoryNameMaxLength)
               .IsRequired();

        builder.Property(category => category.Position)
               .IsRequired();

        builder.Property(category => category.Status)
               .IsRequired()
               .HasDefaultValue(ShoppingListCategoryStatus.Active);

        builder.HasIndex(category => category.Name)
               .IsUnique();

        builder.HasIndex(category => category.Position)
               .IsUnique();
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeManager.Api.Domain.Cookbooks;

namespace RecipeManager.Api.Persistance.Configuration.Cookbooks;

public sealed class CookbookCategoryConfiguration : IEntityTypeConfiguration<CookbookCategory>
{
    public void Configure(EntityTypeBuilder<CookbookCategory> builder)
    {
        builder.ToTable("CookbookCategory");

        builder.Property(category => category.Id)
               .ValueGeneratedOnAdd();

        builder.Property(category => category.Name)
               .HasMaxLength(CookbookCategoryDomainValidator.CookbookCategoryNameMaxLength)
               .IsRequired(true);

        builder.HasMany(category => category.Subcategories)
               .WithOne(category => category.Parent)
               .HasForeignKey("ParentId")
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(category => category.Recipes)
               .WithMany()
               .UsingEntity(join => join.ToTable("CookbookCategoryToRecipe"));

        builder.Navigation(category => category.Subcategories)
               .HasField("_subcategories")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(category => category.Recipes)
               .HasField("_recipes")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

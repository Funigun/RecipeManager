using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.Api.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261210194938_AddIngredientCategoryStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "IngredientCategory",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddCheckConstraint(
            name: "CK_IngredientCategory_Status",
            table: "IngredientCategory",
            sql: "[Status] IN (0, 1)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_IngredientCategory_Status",
            table: "IngredientCategory");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "IngredientCategory");
    }
}

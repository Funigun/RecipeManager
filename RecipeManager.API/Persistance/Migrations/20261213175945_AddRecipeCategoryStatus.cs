using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.Api.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261213175945_AddRecipeCategoryStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "RecipeCategory",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddCheckConstraint(
            name: "CK_RecipeCategory_Status",
            table: "RecipeCategory",
            sql: "[Status] IN (0, 1)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_RecipeCategory_Status",
            table: "RecipeCategory");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "RecipeCategory");
    }
}

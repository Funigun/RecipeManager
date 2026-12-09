using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.API.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261209185154_ShoppingListCategoryCatalogLifecycle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "ShoppingListCategory",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_ShoppingListCategory_Position",
            table: "ShoppingListCategory",
            column: "Position",
            unique: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_ShoppingListCategory_Status",
            table: "ShoppingListCategory",
            sql: "[Status] IN (0, 1)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ShoppingListCategory_Position",
            table: "ShoppingListCategory");

        migrationBuilder.DropCheckConstraint(
            name: "CK_ShoppingListCategory_Status",
            table: "ShoppingListCategory");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "ShoppingListCategory");
    }
}

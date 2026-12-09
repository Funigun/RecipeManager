using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.API.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261208183034_AddIngredientCategoryLifecycle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GlobalIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "GlobalIngredientToIngredientCategory");

        migrationBuilder.DropForeignKey(
            name: "FK_PrivateIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "PrivateIngredientToIngredientCategory");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "IngredientCategory",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            collation: "Latin1_General_100_CI_AS",
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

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

        migrationBuilder.AddForeignKey(
            name: "FK_GlobalIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "GlobalIngredientToIngredientCategory",
            column: "CategoriesId",
            principalTable: "IngredientCategory",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_PrivateIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "PrivateIngredientToIngredientCategory",
            column: "CategoriesId",
            principalTable: "IngredientCategory",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GlobalIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "GlobalIngredientToIngredientCategory");

        migrationBuilder.DropForeignKey(
            name: "FK_PrivateIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "PrivateIngredientToIngredientCategory");

        migrationBuilder.DropCheckConstraint(
            name: "CK_IngredientCategory_Status",
            table: "IngredientCategory");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "IngredientCategory");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "IngredientCategory",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100,
            oldCollation: "Latin1_General_100_CI_AS");

        migrationBuilder.AddForeignKey(
            name: "FK_GlobalIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "GlobalIngredientToIngredientCategory",
            column: "CategoriesId",
            principalTable: "IngredientCategory",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_PrivateIngredientToIngredientCategory_IngredientCategory_CategoriesId",
            table: "PrivateIngredientToIngredientCategory",
            column: "CategoriesId",
            principalTable: "IngredientCategory",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}

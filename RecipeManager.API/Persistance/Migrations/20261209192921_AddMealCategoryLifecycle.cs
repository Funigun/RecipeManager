using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.API.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261209192921_AddMealCategoryLifecycle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "MealCategory",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            collation: "Latin1_General_100_CI_AS",
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "MealCategory",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddCheckConstraint(
            name: "CK_MealCategory_Status",
            table: "MealCategory",
            sql: "[Status] IN (0, 1)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_MealCategory_Status",
            table: "MealCategory");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "MealCategory");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "MealCategory",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100,
            oldCollation: "Latin1_General_100_CI_AS");
    }
}

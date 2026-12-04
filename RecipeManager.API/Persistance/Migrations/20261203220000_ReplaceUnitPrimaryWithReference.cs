using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RecipeManager.Api.Persistance;

#nullable disable

namespace RecipeManager.Api.Persistance.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261203220000_ReplaceUnitPrimaryWithReference")]
public partial class ReplaceUnitPrimaryWithReference : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Unit_Unit_PrimaryUnit",
            table: "Unit");

        migrationBuilder.DropIndex(
            name: "IX_Unit_PrimaryUnit",
            table: "Unit");

        migrationBuilder.RenameColumn(
            name: "IsBaseUnit",
            table: "Unit",
            newName: "IsReferenceUnit");

        migrationBuilder.Sql("UPDATE [Unit] SET [ConversionFactor] = 1 WHERE [IsReferenceUnit] = 1");

        migrationBuilder.AlterColumn<decimal>(
            name: "ConversionFactor",
            table: "Unit",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.DropColumn(
            name: "PrimaryUnit",
            table: "Unit");

        migrationBuilder.CreateIndex(
            name: "IX_Unit_Group",
            table: "Unit",
            column: "Group",
            unique: true,
            filter: "[IsReferenceUnit] = 1");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Unit_Group",
            table: "Unit");

        migrationBuilder.AddColumn<Guid>(
            name: "PrimaryUnit",
            table: "Unit",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "ConversionFactor",
            table: "Unit",
            type: "int",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldPrecision: 18,
            oldScale: 2);

        migrationBuilder.RenameColumn(
            name: "IsReferenceUnit",
            table: "Unit",
            newName: "IsBaseUnit");

        migrationBuilder.CreateIndex(
            name: "IX_Unit_PrimaryUnit",
            table: "Unit",
            column: "PrimaryUnit");

        migrationBuilder.AddForeignKey(
            name: "FK_Unit_Unit_PrimaryUnit",
            table: "Unit",
            column: "PrimaryUnit",
            principalTable: "Unit",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}

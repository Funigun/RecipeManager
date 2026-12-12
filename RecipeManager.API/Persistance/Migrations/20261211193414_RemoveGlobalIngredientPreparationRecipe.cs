using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.API.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261211193414_RemoveGlobalIngredientPreparationRecipe : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GlobalIngredient_Recipe_PreparationRecipeId",
            table: "GlobalIngredient");

        migrationBuilder.DropIndex(
            name: "IX_GlobalIngredient_PreparationRecipeId",
            table: "GlobalIngredient");

        migrationBuilder.DropCheckConstraint(
            name: "CK_GlobalIngredient_ShoppingListCategory",
            table: "GlobalIngredient");

        migrationBuilder.DropColumn(
            name: "PreparationRecipeId",
            table: "GlobalIngredient");

        migrationBuilder.AddCheckConstraint(
            name: "CK_GlobalIngredient_ShoppingListCategory",
            table: "GlobalIngredient",
            sql: "[ShoppingListCategoryId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_GlobalIngredient_ShoppingListCategory",
            table: "GlobalIngredient");

        migrationBuilder.AddColumn<Guid>(
            name: "PreparationRecipeId",
            table: "GlobalIngredient",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredient_PreparationRecipeId",
            table: "GlobalIngredient",
            column: "PreparationRecipeId",
            unique: true,
            filter: "[PreparationRecipeId] IS NOT NULL");

        migrationBuilder.AddCheckConstraint(
            name: "CK_GlobalIngredient_ShoppingListCategory",
            table: "GlobalIngredient",
            sql: "[PreparationRecipeId] IS NOT NULL OR [ShoppingListCategoryId] IS NOT NULL");

        migrationBuilder.AddForeignKey(
            name: "FK_GlobalIngredient_Recipe_PreparationRecipeId",
            table: "GlobalIngredient",
            column: "PreparationRecipeId",
            principalTable: "Recipe",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManager.API.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261206190724_InitialDomainModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Cookbook",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                CoverImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cookbook", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Dish",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                NutritionCalories = table.Column<int>(type: "int", nullable: true),
                NutritionCarbohydrates = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                NutritionFats = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                NutritionProteins = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Dish", x => x.Id);
                table.CheckConstraint("CK_Dish_Nutrition", "[NutritionCalories] IS NULL OR ([NutritionCalories] >= 0 AND [NutritionCarbohydrates] >= 0 AND [NutritionFats] >= 0 AND [NutritionProteins] >= 0)");
            });

        migrationBuilder.CreateTable(
            name: "IngredientCategory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IngredientCategory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MealCategory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MealCategory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MealPlan",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MealPlan", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RecipeCategory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeCategory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ShoppingListCategory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Position = table.Column<int>(type: "int", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShoppingListCategory", x => x.Id);
                table.CheckConstraint("CK_ShoppingListCategory_Position", "[Position] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "Unit",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                PluralName = table.Column<string>(type: "nvarchar(55)", maxLength: 55, nullable: false),
                PluralShortName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Group = table.Column<int>(type: "int", nullable: false),
                IsReferenceUnit = table.Column<bool>(type: "bit", nullable: false),
                ConversionFactor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Unit", x => x.Id);
                table.CheckConstraint("CK_Unit_ConversionFactor", "[ConversionFactor] > 0 AND ([IsReferenceUnit] = 0 OR [ConversionFactor] = 1)");
                table.CheckConstraint("CK_Unit_Group", "[Group] IN (0, 1, 2)");
            });

        migrationBuilder.CreateTable(
            name: "CookbookCategory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CookbookId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CookbookCategory", x => x.Id);
                table.ForeignKey(
                    name: "FK_CookbookCategory_CookbookCategory_ParentId",
                    column: x => x.ParentId,
                    principalTable: "CookbookCategory",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CookbookCategory_Cookbook_CookbookId",
                    column: x => x.CookbookId,
                    principalTable: "Cookbook",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Recipe",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                VideoUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                Difficulty = table.Column<int>(type: "int", nullable: false),
                NumberOfServings = table.Column<byte>(type: "tinyint", nullable: false),
                OutputAmount = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                OutputUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NutritionCalories = table.Column<int>(type: "int", nullable: false),
                NutritionCarbohydrates = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                NutritionFats = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                NutritionProteins = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                NutritionBasisAmount = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                NutritionBasisUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DishId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recipe", x => x.Id);
                table.CheckConstraint("CK_Recipe_Difficulty", "[Difficulty] IN (0, 1, 2, 3)");
                table.CheckConstraint("CK_Recipe_NumberOfServings", "[NumberOfServings] >= 1");
                table.CheckConstraint("CK_Recipe_Nutrition", "[NutritionCalories] >= 0 AND [NutritionCarbohydrates] >= 0 AND [NutritionFats] >= 0 AND [NutritionProteins] >= 0 AND [NutritionBasisAmount] > 0");
                table.CheckConstraint("CK_Recipe_OutputAmount", "[OutputAmount] > 0");
                table.ForeignKey(
                    name: "FK_Recipe_Dish_DishId",
                    column: x => x.DishId,
                    principalTable: "Dish",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Recipe_Unit_NutritionBasisUnitId",
                    column: x => x.NutritionBasisUnitId,
                    principalTable: "Unit",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Recipe_Unit_OutputUnitId",
                    column: x => x.OutputUnitId,
                    principalTable: "Unit",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CookbookCategoryToRecipe",
            columns: table => new
            {
                CookbookCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RecipesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CookbookCategoryToRecipe", x => new { x.CookbookCategoryId, x.RecipesId });
                table.ForeignKey(
                    name: "FK_CookbookCategoryToRecipe_CookbookCategory_CookbookCategoryId",
                    column: x => x.CookbookCategoryId,
                    principalTable: "CookbookCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CookbookCategoryToRecipe_Recipe_RecipesId",
                    column: x => x.RecipesId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GlobalIngredient",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                PrimaryUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShoppingListCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                PreparationRecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GlobalIngredient", x => x.Id);
                table.CheckConstraint("CK_GlobalIngredient_ShoppingListCategory", "[PreparationRecipeId] IS NOT NULL OR [ShoppingListCategoryId] IS NOT NULL");
                table.CheckConstraint("CK_GlobalIngredient_Status", "[Status] IN (0, 1)");
                table.ForeignKey(
                    name: "FK_GlobalIngredient_Recipe_PreparationRecipeId",
                    column: x => x.PreparationRecipeId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GlobalIngredient_ShoppingListCategory_ShoppingListCategoryId",
                    column: x => x.ShoppingListCategoryId,
                    principalTable: "ShoppingListCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GlobalIngredient_Unit_PrimaryUnitId",
                    column: x => x.PrimaryUnitId,
                    principalTable: "Unit",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MealPlanEntry",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MealPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DishId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                MealCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MealPlanEntry", x => x.Id);
                table.ForeignKey(
                    name: "FK_MealPlanEntry_Dish_DishId",
                    column: x => x.DishId,
                    principalTable: "Dish",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MealPlanEntry_MealCategory_MealCategoryId",
                    column: x => x.MealCategoryId,
                    principalTable: "MealCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MealPlanEntry_MealPlan_MealPlanId",
                    column: x => x.MealPlanId,
                    principalTable: "MealPlan",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MealPlanEntry_Recipe_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RecipeSection",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Type = table.Column<int>(type: "int", nullable: false),
                RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeSection", x => x.Id);
                table.CheckConstraint("CK_RecipeSection_Type", "[Type] IN (0, 1, 2, 3)");
                table.ForeignKey(
                    name: "FK_RecipeSection_Recipe_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RecipeToRecipeCategory",
            columns: table => new
            {
                CategoriesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeToRecipeCategory", x => new { x.CategoriesId, x.RecipeId });
                table.ForeignKey(
                    name: "FK_RecipeToRecipeCategory_RecipeCategory_CategoriesId",
                    column: x => x.CategoriesId,
                    principalTable: "RecipeCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeToRecipeCategory_Recipe_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GlobalIngredientConversion",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GlobalIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AlternateUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Ratio = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GlobalIngredientConversion", x => x.Id);
                table.CheckConstraint("CK_GlobalIngredientConversion_Ratio", "[Ratio] > 0");
                table.ForeignKey(
                    name: "FK_GlobalIngredientConversion_GlobalIngredient_GlobalIngredientId",
                    column: x => x.GlobalIngredientId,
                    principalTable: "GlobalIngredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GlobalIngredientConversion_Unit_AlternateUnitId",
                    column: x => x.AlternateUnitId,
                    principalTable: "Unit",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GlobalIngredientToIngredientCategory",
            columns: table => new
            {
                CategoriesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GlobalIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GlobalIngredientToIngredientCategory", x => new { x.CategoriesId, x.GlobalIngredientId });
                table.ForeignKey(
                    name: "FK_GlobalIngredientToIngredientCategory_GlobalIngredient_GlobalIngredientId",
                    column: x => x.GlobalIngredientId,
                    principalTable: "GlobalIngredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GlobalIngredientToIngredientCategory_IngredientCategory_CategoriesId",
                    column: x => x.CategoriesId,
                    principalTable: "IngredientCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PrivateIngredient",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OwnerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                PrimaryUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MappedGlobalIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ShoppingListCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                PreparationRecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrivateIngredient", x => x.Id);
                table.CheckConstraint("CK_PrivateIngredient_ShoppingListCategory", "[PreparationRecipeId] IS NOT NULL OR [ShoppingListCategoryId] IS NOT NULL");
                table.CheckConstraint("CK_PrivateIngredient_Status", "[Status] IN (0, 1)");
                table.ForeignKey(
                    name: "FK_PrivateIngredient_GlobalIngredient_MappedGlobalIngredientId",
                    column: x => x.MappedGlobalIngredientId,
                    principalTable: "GlobalIngredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrivateIngredient_Recipe_PreparationRecipeId",
                    column: x => x.PreparationRecipeId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrivateIngredient_ShoppingListCategory_ShoppingListCategoryId",
                    column: x => x.ShoppingListCategoryId,
                    principalTable: "ShoppingListCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PrivateIngredient_Unit_PrimaryUnitId",
                    column: x => x.PrimaryUnitId,
                    principalTable: "Unit",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RecipeStep",
            columns: table => new
            {
                StepOrder = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RecipeSectionId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeStep", x => new { x.RecipeSectionId, x.StepOrder });
                table.CheckConstraint("CK_RecipeStep_Order", "[StepOrder] >= 1");
                table.ForeignKey(
                    name: "FK_RecipeStep_RecipeSection_RecipeSectionId",
                    column: x => x.RecipeSectionId,
                    principalTable: "RecipeSection",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PrivateIngredientToIngredientCategory",
            columns: table => new
            {
                CategoriesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PrivateIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrivateIngredientToIngredientCategory", x => new { x.CategoriesId, x.PrivateIngredientId });
                table.ForeignKey(
                    name: "FK_PrivateIngredientToIngredientCategory_IngredientCategory_CategoriesId",
                    column: x => x.CategoriesId,
                    principalTable: "IngredientCategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PrivateIngredientToIngredientCategory_PrivateIngredient_PrivateIngredientId",
                    column: x => x.PrivateIngredientId,
                    principalTable: "PrivateIngredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RecipeIngredient",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GlobalIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                PrivateIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeIngredient", x => x.Id);
                table.CheckConstraint("CK_RecipeIngredient_Amount", "[Amount] > 0");
                table.CheckConstraint("CK_RecipeIngredient_ExactlyOneIngredient", "([GlobalIngredientId] IS NOT NULL AND [PrivateIngredientId] IS NULL) OR ([GlobalIngredientId] IS NULL AND [PrivateIngredientId] IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_RecipeIngredient_GlobalIngredient_GlobalIngredientId",
                    column: x => x.GlobalIngredientId,
                    principalTable: "GlobalIngredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RecipeIngredient_PrivateIngredient_PrivateIngredientId",
                    column: x => x.PrivateIngredientId,
                    principalTable: "PrivateIngredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RecipeIngredient_Recipe_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipe",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeIngredient_Unit_UnitId",
                    column: x => x.UnitId,
                    principalTable: "Unit",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CookbookCategory_CookbookId",
            table: "CookbookCategory",
            column: "CookbookId");

        migrationBuilder.CreateIndex(
            name: "IX_CookbookCategory_ParentId",
            table: "CookbookCategory",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_CookbookCategoryToRecipe_RecipesId",
            table: "CookbookCategoryToRecipe",
            column: "RecipesId");

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredient_PreparationRecipeId",
            table: "GlobalIngredient",
            column: "PreparationRecipeId",
            unique: true,
            filter: "[PreparationRecipeId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredient_PrimaryUnitId",
            table: "GlobalIngredient",
            column: "PrimaryUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredient_ShoppingListCategoryId",
            table: "GlobalIngredient",
            column: "ShoppingListCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredientConversion_AlternateUnitId",
            table: "GlobalIngredientConversion",
            column: "AlternateUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredientConversion_GlobalIngredientId_AlternateUnitId",
            table: "GlobalIngredientConversion",
            columns: new[] { "GlobalIngredientId", "AlternateUnitId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GlobalIngredientToIngredientCategory_GlobalIngredientId",
            table: "GlobalIngredientToIngredientCategory",
            column: "GlobalIngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_IngredientCategory_Name",
            table: "IngredientCategory",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MealCategory_Name",
            table: "MealCategory",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MealPlan_OwnerId_Date",
            table: "MealPlan",
            columns: new[] { "OwnerId", "Date" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MealPlanEntry_DishId",
            table: "MealPlanEntry",
            column: "DishId");

        migrationBuilder.CreateIndex(
            name: "IX_MealPlanEntry_MealCategoryId",
            table: "MealPlanEntry",
            column: "MealCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_MealPlanEntry_MealPlanId",
            table: "MealPlanEntry",
            column: "MealPlanId");

        migrationBuilder.CreateIndex(
            name: "IX_MealPlanEntry_RecipeId",
            table: "MealPlanEntry",
            column: "RecipeId");

        migrationBuilder.CreateIndex(
            name: "IX_PrivateIngredient_MappedGlobalIngredientId",
            table: "PrivateIngredient",
            column: "MappedGlobalIngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_PrivateIngredient_PreparationRecipeId",
            table: "PrivateIngredient",
            column: "PreparationRecipeId",
            unique: true,
            filter: "[PreparationRecipeId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PrivateIngredient_PrimaryUnitId",
            table: "PrivateIngredient",
            column: "PrimaryUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_PrivateIngredient_ShoppingListCategoryId",
            table: "PrivateIngredient",
            column: "ShoppingListCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_PrivateIngredientToIngredientCategory_PrivateIngredientId",
            table: "PrivateIngredientToIngredientCategory",
            column: "PrivateIngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_Recipe_DishId",
            table: "Recipe",
            column: "DishId");

        migrationBuilder.CreateIndex(
            name: "IX_Recipe_NutritionBasisUnitId",
            table: "Recipe",
            column: "NutritionBasisUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_Recipe_OutputUnitId",
            table: "Recipe",
            column: "OutputUnitId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_GlobalIngredientId",
            table: "RecipeIngredient",
            column: "GlobalIngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_PrivateIngredientId",
            table: "RecipeIngredient",
            column: "PrivateIngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_RecipeId_GlobalIngredientId",
            table: "RecipeIngredient",
            columns: new[] { "RecipeId", "GlobalIngredientId" },
            unique: true,
            filter: "[GlobalIngredientId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_RecipeId_PrivateIngredientId",
            table: "RecipeIngredient",
            columns: new[] { "RecipeId", "PrivateIngredientId" },
            unique: true,
            filter: "[PrivateIngredientId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_UnitId",
            table: "RecipeIngredient",
            column: "UnitId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeSection_RecipeId_Type",
            table: "RecipeSection",
            columns: new[] { "RecipeId", "Type" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RecipeToRecipeCategory_RecipeId",
            table: "RecipeToRecipeCategory",
            column: "RecipeId");

        migrationBuilder.CreateIndex(
            name: "IX_ShoppingListCategory_Name",
            table: "ShoppingListCategory",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Unit_Group",
            table: "Unit",
            column: "Group",
            unique: true,
            filter: "[IsReferenceUnit] = 1");

        migrationBuilder.CreateIndex(
            name: "IX_Unit_Name",
            table: "Unit",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Unit_ShortName",
            table: "Unit",
            column: "ShortName",
            unique: true,
            filter: "[ShortName] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CookbookCategoryToRecipe");

        migrationBuilder.DropTable(
            name: "GlobalIngredientConversion");

        migrationBuilder.DropTable(
            name: "GlobalIngredientToIngredientCategory");

        migrationBuilder.DropTable(
            name: "MealPlanEntry");

        migrationBuilder.DropTable(
            name: "PrivateIngredientToIngredientCategory");

        migrationBuilder.DropTable(
            name: "RecipeIngredient");

        migrationBuilder.DropTable(
            name: "RecipeStep");

        migrationBuilder.DropTable(
            name: "RecipeToRecipeCategory");

        migrationBuilder.DropTable(
            name: "CookbookCategory");

        migrationBuilder.DropTable(
            name: "MealCategory");

        migrationBuilder.DropTable(
            name: "MealPlan");

        migrationBuilder.DropTable(
            name: "IngredientCategory");

        migrationBuilder.DropTable(
            name: "PrivateIngredient");

        migrationBuilder.DropTable(
            name: "RecipeSection");

        migrationBuilder.DropTable(
            name: "RecipeCategory");

        migrationBuilder.DropTable(
            name: "Cookbook");

        migrationBuilder.DropTable(
            name: "GlobalIngredient");

        migrationBuilder.DropTable(
            name: "Recipe");

        migrationBuilder.DropTable(
            name: "ShoppingListCategory");

        migrationBuilder.DropTable(
            name: "Dish");

        migrationBuilder.DropTable(
            name: "Unit");
    }
}

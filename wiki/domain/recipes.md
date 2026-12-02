# Recipes domain

## Purpose
Recipes own their ingredient amounts, serving yield, nutrition, sections, and steps. A recipe may also prepare an ingredient, enabling shopping-list expansion.

## Entities and value objects
| Name | Kind (entity/value object) | Description | Key attributes |
|------|----------------------------|-------------|----------------|
| Recipe | Entity | **Retained:** owns recipe content, serving yield, and total output amount. Its optional main image remains separate from the required image on a Dish. Visibility, sharing, permissions, and independent copies are not introduced by this redesign. | Owner, title, description, optional main image and video URLs, difficulty, recipe categories, serving count, output amount and unit, ingredients, nutrition |
| Recipe ingredient | Entity | An ingredient line within a recipe. | Ingredient, unit, amount |
| Recipe section | Value object | A group of steps owned by a recipe. | Type, steps |
| Recipe step | Value object | An ordered preparation instruction owned by a recipe. | Order, description, image |
| Recipe nutrition | Value object | **Retained on Recipe;** ingredients do not own nutrition. | Calories, carbohydrates, fats, proteins, basis amount and unit |
| Dish preparation | Relationship | **Added:** a Recipe belongs to at most one Dish as one of that Dish's alternative preparations. | Dish, Recipe |

## Relationships
```mermaid
erDiagram
    USER ||--o{ RECIPE : owns
    RECIPE ||--o{ RECIPE_INGREDIENT : contains
    RECIPE ||--o{ RECIPE_SECTION : has
    RECIPE_SECTION ||--o{ RECIPE_STEP : has
    RECIPE_INGREDIENT }o--|| INGREDIENT : uses
    RECIPE_INGREDIENT }o--|| UNIT : "in"
```

An ingredient may be prepared by a recipe. Shopping-list generation expands that ingredient recursively using the preparation recipe's ingredients and output amount. Existing recipe ingredient entries may continue to reference archived ingredients, but archived ingredients cannot be added to new entries. Cookbook categories may continue to reference recipes; cookbook behavior is unchanged by the PRD.

A Recipe's optional main image is retained, and RecipeStep images remain supported. A Dish has its own required image; see [Dishes](dishes.md). Dishes associate Recipes as alternative preparations, not as components to combine.

The Recipe field baseline comes from the current implementation:

- Title is required, maximum 100 characters.
- Description is optional, maximum 500 characters.
- Main image and video URLs are optional, maximum 2,000 characters.
- Difficulty is `Easy`, `Medium`, `Advanced`, or `Expert`.
- Number of servings is 1-255.
- At least one ingredient is required; ingredient amounts are positive, Ingredients are unique, and a preparation Recipe cannot contain the Ingredient it prepares.
- Categories must exist and cannot be duplicated.
- Section types are unique and each included section has at least one step. At least `IngredientsPreparation` and `Cooking` are required.
- Step order is consecutive from 1 within its section; description is maximum 1,000 characters and image URL maximum 2,000 characters.

## Invariants and rules
| Rule | Applies to | PRD ref |
|------|------------|---------|
| A recipe's saved ingredient amounts make its stated serving count; plan-based amounts scale by planned servings divided by saved serving count. | Recipe, shopping list | R-18, R-27 |
| Recipe-owned data includes the ingredient list, serving count, nutrition, sections, and steps. | Recipe | R-34; PRD §8 |
| Recipe visibility levels are not added by this redesign. | Recipe | R-13 |
| Friend sharing, sharing permissions, and independent recipe copies are not added by this redesign. | Recipe | R-14 |
| Preparation-recipe quantities scale by required prepared-ingredient amount divided by the preparation recipe's total output amount; serving count does not determine this conversion. | Recipe, ingredient, shopping list | R-30 |
| Archived ingredients remain valid in existing recipe ingredient entries but cannot be added to new entries; an ingredient referenced by any entry must be archived rather than permanently deleted. | Recipe ingredient, ingredient | R-38 |
| Recipe.ImageUrl remains optional and distinct from the required Dish image. | Recipe, Dish | R-47 |
| Every Recipe has total output for all saved servings, and one-serving nutrition is derived from output per serving and the converted nutrition basis. | Recipe, nutrition, meal plan | R-27, R-34, R-52 |

## Lifecycle / states
Not applicable.

## Open questions
- None for the documented Recipe shape. Decimal/numeric persistence precision for Recipe amounts remains an implementation detail.

---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/meal-planning/plan-dishes-by-meal-category/plan-dishes-by-meal-category-us.md
  - Documentation/ProductBacklog/recipe-domain/dishes/plan-dishes-and-use-their-nutrition/plan-dishes-and-use-their-nutrition-us.md
---
# Generate a shopping list from a meal plan

As a user, I want a shopping list based on planned Dishes so that ingredient quantities reflect the selected preparation and planned servings.

## Inputs and selection modes
- For a planned Dish with a selected Recipe, use that Recipe's saved ingredients.
- For a planned Dish with no selected Recipe, include the Dish under the dedicated "Dishes" category, which admins cannot manage.
- In valid plan data, this means the Dish has no associated Recipes; when associated Recipes exist, exactly one must be selected.

## Calculation and aggregation rules
- Scale a selected Recipe's saved ingredient amounts by planned servings divided by the Recipe's saved serving count.
- Each Dish entry in a day represents one serving.

## Acceptance criteria
- **AC-18:** A plan-based list scales a Dish's selected Recipe ingredient amounts by planned servings divided by that Recipe's saved serving count.
- **AC-39:** A planned Dish with no selected Recipe appears under the dedicated "Dishes" category, which admins cannot manage.

## Traceability
- Acceptance criteria: AC-18, AC-39
- Domain rules: R-18, R-27, R-45

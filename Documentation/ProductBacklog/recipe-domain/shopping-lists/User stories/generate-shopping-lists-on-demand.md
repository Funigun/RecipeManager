---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/shopping-lists/User stories/generate-shopping-list-from-meal-plan.md
  - Documentation/ProductBacklog/recipe-domain/shopping-lists/User stories/generate-shopping-list-from-recipe.md
---
# Generate shopping lists on demand

As a user, I want shopping lists generated when requested so that lists reflect the selected plan or Recipes without being persisted.

## Behavior
- Generate a shopping list when requested from a plan or directly selected Recipes.
- Derive the list on demand; do not persist it.

## Acceptance criteria
- **AC-26:** When a user generates a shopping list from a plan or directly selected Recipes, the list is derived on demand and is not persisted.

## Traceability
- Acceptance criteria: AC-26
- Domain rules: R-31

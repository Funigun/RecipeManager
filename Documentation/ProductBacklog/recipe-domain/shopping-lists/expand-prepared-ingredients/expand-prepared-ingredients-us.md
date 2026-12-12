---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md
  - Documentation/ProductBacklog/recipe-domain/ingredients/categorize-ingredients-for-shopping-lists/categorize-ingredients-for-shopping-lists-us.md
---
# Expand prepared ingredients in shopping lists

As a user, I want private ingredients with preparation Recipes expanded into their component ingredients so that a shopping list reflects what must be prepared.

## Inputs and selection modes
- A private ingredient may use its owner's Recipe as a preparation Recipe.
- Global ingredients never have preparation Recipes and always have a shopping-list category.
- A private ingredient without a preparation Recipe remains a shopping-list item and requires a shopping-list category.

## Calculation and aggregation rules
- Expand a private ingredient with a preparation Recipe into that Recipe's ingredients, repeating for nested private prepared ingredients.
- Scale each preparation Recipe's saved ingredient amounts by the required prepared-ingredient amount divided by that Recipe's total output amount. Use output amount, not serving count, for this conversion.

## Acceptance criteria
- **AC-20:** A private ingredient with a preparation Recipe expands into its ingredients, with saved amounts scaled by required prepared-ingredient amount divided by the preparation Recipe's total output amount. A global ingredient, or a private ingredient without a preparation Recipe, appears as a shopping-list item and requires a shopping-list category.

## Traceability
- Acceptance criteria: AC-20; AC-03 (Ingredients context)
- Domain rules: R-04, R-17, R-30

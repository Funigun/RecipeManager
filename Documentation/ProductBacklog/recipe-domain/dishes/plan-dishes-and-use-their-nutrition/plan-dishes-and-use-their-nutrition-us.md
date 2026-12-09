---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/dishes/manage-personal-dishes/manage-personal-dishes-us.md
---
# Plan Dishes and use their nutrition

As a user, I want to plan Dishes and select their preparation when available so that daily nutrition reflects what I plan to eat.

## Inputs and selection modes
- Each Meal-Plan Entry for a Dish represents one serving.
- When a planned Dish has associated Recipes, the user selects the Recipe being prepared.
- When a planned Dish has no associated Recipes, its manually specified nutrition is used.

## Calculation and aggregation rules
- Use the selected Recipe's nutrition for a planned Dish with an associated Recipe; otherwise use the Dish's nutrition.
- If nutrition is unavailable because planned data is incomplete or invalid, mark the daily nutrition total incomplete rather than treating missing values as zero. Valid Recipes and standalone Dishes must have complete nutrition.

## Acceptance criteria
- **AC-36:** When a user saves a Dish to a Meal Plan, the entry represents one serving.
- **AC-37:** When a user plans a Dish with associated Recipes, they select one of those Recipes as the preparation.
- **AC-38:** Daily nutrition uses the selected Recipe's nutrition when one is selected; otherwise it uses the Dish's nutrition.
- **AC-41:** When nutrition is unavailable for a planned item, daily nutrition is marked incomplete rather than treating missing values as zero.

## Traceability
- Acceptance criteria: AC-36, AC-37, AC-38, AC-41
- Domain rules: R-42, R-43, R-44, R-48

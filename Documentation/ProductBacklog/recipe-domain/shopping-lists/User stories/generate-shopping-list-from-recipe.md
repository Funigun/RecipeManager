---
status: ready
depends_on: []
---
# Generate a shopping list from a directly selected recipe

As a user, I want a shopping list from a directly selected recipe so that it uses the recipe's saved quantities.

## Inputs and selection modes
- The user selects a Recipe directly as the source for the shopping list.

## Calculation and aggregation rules
- Use the Recipe's saved ingredient amounts without scaling.

## Acceptance criteria
- **AC-19:** A shopping list from a directly selected Recipe uses its saved amounts without scaling.

## Traceability
- Acceptance criteria: AC-19
- Domain rules: R-19

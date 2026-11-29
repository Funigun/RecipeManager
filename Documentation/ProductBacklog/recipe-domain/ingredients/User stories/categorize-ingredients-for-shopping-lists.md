---
status: ready
depends_on: []
---
# Categorize ingredients for shopping lists

As a user, I want ingredients without preparation recipes to have a shopping-list category so that they can be included in shopping lists.

## Collection rules
- Shopping-list categories come from the global catalog described in the Shopping Lists PRD (R-04).

## Membership behavior
- An ingredient without a preparation recipe must have an assigned shopping-list category when used for a shopping list.

## Constraints
- The assigned category comes from the global shopping-list catalog.

## Acceptance criteria
- **AC-03:** Given an ingredient has no preparation recipe, when it is used for a shopping list, then it has an assigned category from the global shopping-list catalog.

## Traceability
- Acceptance criteria: AC-03
- Domain rules: R-04, R-17 (Shopping Lists)

---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/shopping-lists/User stories/maintain-global-shopping-list-category-catalog.md
---
# Personalize shopping-list category order

As a user, I want to order shopping-list categories for myself so that lists reflect my preferences without changing another user's order.

## Collection rules
- Shopping-list categories come from the global catalog.
- Each user has an independent ordering of the categories.

## Membership behavior
- A user can change their category ordering, and their saved ordering reflects that preference.
- Changing one user's ordering does not change another user's ordering.

## Acceptance criteria
- **AC-04:** A user's category ordering reflects their preference without changing another user's ordering.

## Traceability
- Acceptance criteria: AC-04
- Domain rules: R-04

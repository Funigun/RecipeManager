---
status: ready
depends_on: []
---
# Maintain the global meal-category catalog

As an administrator, I want to maintain the global meal-category catalog so that users share consistent categories.

## Ownership and scope
- The meal-category catalog is global and maintained by administrators.
- Regular users can select categories but cannot add or modify catalog entries.

## Lifecycle behavior
- An administrator can add a category to the global catalog.
- A category added by an administrator is available when a regular user selects a meal category.

## Acceptance criteria
- **AC-23:** When an administrator adds a category to the global catalog, it is available for regular users to select; regular users cannot add or modify catalog entries.

## Traceability
- Acceptance criteria: AC-23
- Domain rules: R-15, R-25

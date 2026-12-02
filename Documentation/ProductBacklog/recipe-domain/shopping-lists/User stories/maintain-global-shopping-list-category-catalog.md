---
status: ready
depends_on: []
---
# Maintain the global shopping-list category catalog

As an administrator, I want to maintain the global shopping-list category catalog so that users share consistent categories.

## Ownership and scope
- The shopping-list category catalog is global and maintained by administrators.
- Regular users can select categories but cannot add or modify catalog entries.
- An administrator defines each category's default display position.

## Lifecycle behavior
- An administrator can add a category to the global catalog.
- An administrator can change the default display position of a category.
- A category added by an administrator is available when a regular user selects a shopping-list category.

## Acceptance criteria
- **AC-23:** When an administrator adds a category to the global catalog or changes its default position, the category is available for regular users in the selected default order; regular users cannot add, modify, or reorder the catalog.

## Traceability
- Acceptance criteria: AC-23
- Domain rules: R-04, R-25

---
status: ready
depends_on: []
---
# Maintain the global shopping-list category catalog

As an administrator, I want to maintain the global shopping-list category catalog so that users share consistent categories.

## Ownership and scope
- The shopping-list category catalog is global and maintained by administrators.
- Regular users can select categories but cannot add or modify catalog entries.

## Lifecycle behavior
- An administrator can add a category to the global catalog.
- A category added by an administrator is available when a regular user selects a shopping-list category.

## Acceptance criteria
- **AC-23:** When an administrator adds a category to the global catalog, it is available for regular users to select; regular users cannot add or modify catalog entries.

## Traceability
- Acceptance criteria: AC-23
- Domain rules: R-04, R-25

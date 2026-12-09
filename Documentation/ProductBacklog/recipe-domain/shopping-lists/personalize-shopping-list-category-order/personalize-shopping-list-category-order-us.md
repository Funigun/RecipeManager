---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md
---
# Choose shopping-list category view order

As a user, I want to choose the category order in the generated list so that the current view is useful for shopping.

## Collection rules
- Shopping-list categories come from the global catalog with an admin-defined default order.
- Ordering applies only to the current generated list and is not persisted.

## Membership behavior
- A user can choose admin default, alphabetical, or item-count category ordering.
- Changing a view ordering does not change the catalog or another user's view.

## Acceptance criteria
- **AC-04:** The current generated list can be ordered by admin default, category name, or category item count. The selected mode is not persisted and does not change another user's view.

## Traceability
- Acceptance criteria: AC-04
- Domain rules: R-04

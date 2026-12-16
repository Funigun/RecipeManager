---
status: ready
depends_on: []
---
# Maintain the global shopping-list category catalog

As an administrator, I want to maintain the global shopping-list category catalog so that users share consistent categories.

## Ownership and scope
- The shopping-list category catalog is global and maintained by administrators.
- Regular users can select active categories but cannot create, reorder, delete, or restore catalog entries.
- An administrator defines each category's default display position.

## Lifecycle behavior
- An administrator can create and reorder active categories.
- An administrator can soft-delete any category, including one used by Global or Private Ingredients.
- A soft-deleted category is inactive and cannot be selected for new assignments. Existing ingredient assignments and generated lists continue to use it.
- Soft deletion moves the category to the end of the inactive group; restore makes it active at the end of the active group.
- An administrator can permanently delete a category only when no Global or Private Ingredient is assigned to it.
- A category is active when created and is then available for regular-user selection.

## Validation and ordering
- Names are required, at most 100 characters, and unique using case-insensitive comparison across active and inactive categories.
- Every category has a unique, non-negative position across active and inactive records.
- Active categories appear before inactive categories in default position order.

## UI behavior
- The administrator can filter the catalog by All, Active, or Inactive categories; All is the default.
- The list defaults to ascending position order. Name and Position headers each toggle ascending or descending sort. Reorder arrows are available for active categories only when Position is sorted ascending.
- The view exposes loading, empty, validation, request-error, and success states.
- Soft-delete and permanent-delete require a shared, app-styled confirmation dialog.
- Controls and row actions remain usable on phone and desktop, are keyboard-operable, and have accessible names.

## Acceptance criteria
- **AC-23:** When an administrator adds a category to the global catalog or changes its default position, the category is available for regular users in the selected default order; regular users cannot add, modify, or reorder the catalog.
- **AC-60:** Creating a category with an empty name, a name longer than 100 characters, or a case-insensitive duplicate of any active or inactive category is rejected with a visible reason.
- **AC-61:** Reordering preserves one unique position per category and keeps active categories before inactive categories.
- **AC-62:** Soft deletion makes a category inactive, keeps it in the catalog, blocks new assignments, and moves it to the end of the inactive group.
- **AC-63:** Existing ingredient assignments to an inactive category and generated shopping-list grouping remain valid.
- **AC-64:** Restoring an inactive category makes it active at the end of the active group without changing assignments.
- **AC-65:** Permanent deletion removes an unassigned category and is blocked with a visible reason when any Global or Private Ingredient is assigned to it.
- **AC-66:** The admin view filters by All, Active, or Inactive. Results default to position order, and the Name and Position headers toggle ascending or descending sort.
- **AC-67:** The admin view covers loading, empty, validation, request-error, and success states; all controls are responsive, keyboard-operable, and accessibly named.

## Traceability
- Acceptance criteria: AC-23, AC-60–AC-67
- Domain rules: R-04, R-25

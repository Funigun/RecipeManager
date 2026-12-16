---
status: ready
depends_on: []
---
# Maintain the global meal-category catalog

As an administrator, I want to maintain the global meal-category catalog so that users share consistent categories.

## Ownership and scope
- The meal-category catalog is global and maintained by administrators.
- Administrators can create, soft-delete, hard-delete, and restore categories.
- Regular users can select active categories but cannot create or change catalog entries.

## Lifecycle behavior
- An administrator can add a category to the global catalog.
- A category added by an administrator is available when a regular user selects a meal category.
- An administrator can soft-delete any category. Existing meal-plan entries retain the category, but it is unavailable for new selections.
- An administrator can restore a soft-deleted category, making it available for new selections again.
- An administrator can hard-delete a category only when no meal-plan entry references it.
- A name is required, trimmed before validation and storage, unique across active and soft-deleted categories using case-insensitive comparison, and cannot exceed 100 characters.
- Soft-delete, restore, and hard-delete each require an app-styled confirmation dialog. The catalog displays whether each category is in use.

## Acceptance criteria
- **AC-23:** When an administrator adds a category to the global catalog, it is available for regular users to select; regular users cannot create, rename, soft-delete, hard-delete, or restore catalog entries.
- **AC-56:** When an administrator confirms hard deletion of a category not assigned to a meal-plan entry, the category is permanently removed from the catalog.
- **AC-57:** When an administrator attempts hard deletion of a category assigned to one or more meal-plan entries, hard deletion is blocked, the category remains in its current state, and the administrator sees a message that it is in use.
- **AC-58:** The admin catalog displays all categories in one unpaged list with Name, Status, Usage, and Actions columns, initially sorted by name A–Z; the administrator can filter by name and toggle name sorting between A–Z and Z–A.
- **AC-60:** When an administrator soft-deletes any category, existing meal-plan entries retain it, the admin catalog marks it soft-deleted, and it is unavailable for new selections.
- **AC-61:** When an administrator restores a soft-deleted category, it becomes available for new selections again.
- **AC-62:** A trimmed name added to the catalog that is empty, longer than 100 characters, or duplicates an active or soft-deleted category using case-insensitive comparison is rejected with a validation message.

## Traceability
- Acceptance criteria: AC-23, AC-56–AC-58, AC-60–AC-62
- Domain rules: R-15, R-25, R-53, R-54

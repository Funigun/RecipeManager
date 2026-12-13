---
status: draft
depends_on: []
---
# Permanently delete a global recipe category (UI)

As an administrator, I want to permanently delete an unused inactive recipe category from the catalog so that obsolete entries can be removed.

## Ownership and scope
- Only administrators can use permanent delete.
- The action is available only for inactive categories with no recipe assignments.

## Lifecycle behavior
- Permanent deletion requires a distinct app-styled confirmation dialog.
- The catalog updates in place after deletion succeeds.

## Acceptance criteria
- Given an inactive category has no recipe assignments, when an administrator opens its actions, then Permanent delete is available and requires confirmation.
- Given the administrator cancels the confirmation, when the dialog closes, then the category remains in the catalog.
- Given the administrator confirms and deletion succeeds, when the catalog refreshes, then the category is removed and an accessible status announcement reports success.
- Given the category is assigned to a recipe or deletion fails, when the error is shown, then the category remains in the catalog and the administrator sees why deletion is blocked.

## Traceability
- Acceptance criteria: Meal Planning AC-56–AC-57, AC-66–AC-68; Shopping Lists AC-65, AC-67
- Domain rules: Recipes R-50; Meal Planning R-53


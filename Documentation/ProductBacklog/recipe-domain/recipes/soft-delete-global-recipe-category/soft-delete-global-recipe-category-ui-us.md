---
status: draft
depends_on: []
---
# Soft-delete a global recipe category (UI)

As an administrator, I want to soft-delete a recipe category from the catalog so that it is no longer offered for new recipe classification.

## Ownership and scope
- Only administrators can use the soft-delete action.
- The action is available for active categories.

## Lifecycle behavior
- Soft-delete requires an app-styled confirmation dialog.
- A successful action marks the row inactive in place. Existing recipe classifications are not removed.

## Acceptance criteria
- Given an administrator selects Soft-delete, when the confirmation dialog opens, then it identifies the category and offers confirm and cancel actions.
- Given the administrator cancels, when the dialog closes, then the category remains active.
- Given the administrator confirms and the operation succeeds, when the catalog refreshes, then the row is marked inactive and an accessible status announcement reports success.
- Given the operation fails, when the failure is shown, then the catalog remains unchanged and the dialog stays open for retry or cancel.

## Traceability
- Acceptance criteria: Meal Planning AC-66–AC-68; Shopping Lists AC-62, AC-67
- Domain rules: Recipes R-50; Meal Planning R-53


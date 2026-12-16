---
status: draft
depends_on: []
---
# Restore a global recipe category (UI)

As an administrator, I want to restore an inactive recipe category from the catalog so that it can be selected for new recipes again.

## Ownership and scope
- Only administrators can use Restore.
- Restore is available on inactive category rows.

## Lifecycle behavior
- Restore requires an app-styled confirmation dialog.
- A successful restore updates the row in place, marks it active, and keeps existing recipe assignments.

## Acceptance criteria
- Given an administrator views an inactive category, when its row is shown, then Restore is available.
- Given an administrator selects Restore and confirms, when the operation succeeds and the catalog refreshes, then the category is marked active and the UI shows the global success snackbar.
- Given restore fails, when the error is shown, then the category remains inactive and the catalog state is preserved.

## Traceability
- Acceptance criteria: Meal Planning AC-61, AC-66–AC-68; Shopping Lists AC-64, AC-67
- Domain rules: Recipes R-50; Meal Planning R-53


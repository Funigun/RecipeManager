---
status: ready
depends_on: []
---
# Restore global ingredient (UI)

As an administrator, I want to restore an archived global ingredient from the catalog so that it becomes available for new use again.

## Ownership and scope
- Only administrators can restore global ingredients.
- The Restore action is available for Archived rows only.

## Lifecycle behavior
- Selecting Restore opens a confirmation dialog showing the ingredient name and Restore action, with Cancel and Restore buttons.
- Cancel closes the dialog without changing the ingredient. Confirm submits the restore.
- On success, the catalog refreshes, the ingredient moves to Active, and a success snackbar appears.
- On failure, an error snackbar appears.

## Acceptance criteria
- Given an administrator selects Restore for an Archived ingredient, when the confirmation dialog opens, then it shows the ingredient name and Restore action with Cancel and Restore buttons.
- Given the administrator selects Cancel, when the dialog closes, then the ingredient remains Archived.
- Given the administrator confirms Restore, when the action succeeds, then the catalog refreshes, the ingredient moves to Active, and a success snackbar appears.
- Given a restore fails, when the result is shown, then an error snackbar appears and the ingredient is not shown as successfully restored.
- Given an ingredient is Active, when its catalog row is shown, then Restore is not available.

## Traceability
- PRD candidates: US-01, US-07
- Acceptance criteria: AC-32 (lifecycle context; restore behavior confirmed during Story preparation)
- Domain rules: R-02, R-22, R-38

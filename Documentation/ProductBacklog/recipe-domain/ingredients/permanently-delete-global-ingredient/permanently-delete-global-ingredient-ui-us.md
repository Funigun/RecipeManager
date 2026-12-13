---
status: ready
depends_on: []
---
# Permanently delete global ingredient (UI)

As an administrator, I want to permanently delete an unreferenced global ingredient from the catalog so that unused entries can be removed.

## Ownership and scope
- Only administrators can permanently delete global ingredients.
- Delete is available for active or archived ingredients only when no recipe ingredient entries reference them.

## Lifecycle behavior
- Delete is disabled when recipe references prevent permanent deletion.
- Delete requires a confirmation dialog that shows the ingredient name and the action, with Cancel and Confirm buttons.
- Cancel closes the dialog without deleting the ingredient. Confirm permanently deletes it.
- After success, the list stays open and refreshes, the ingredient disappears, and a centered success snackbar appears.

## Acceptance criteria
- Given an active or archived ingredient has no recipe references, when its row is shown, then Delete is enabled.
- Given recipe ingredient entries reference an ingredient, when its row is shown, then Delete is disabled.
- Given an administrator selects enabled Delete, when the confirmation dialog opens, then it shows the ingredient name and Delete action with Cancel and Confirm buttons.
- Given the administrator selects Cancel, when the dialog closes, then the ingredient remains in the catalog.
- Given the administrator confirms Delete and the action succeeds, when the list refreshes, then the ingredient is absent and a centered success snackbar appears.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: AC-32
- Domain rules: R-02, R-22, R-38

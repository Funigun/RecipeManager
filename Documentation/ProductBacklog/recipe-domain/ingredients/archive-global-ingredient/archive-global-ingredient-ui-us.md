---
status: ready
depends_on: []
---
# Archive global ingredient (UI)

As an administrator, I want to archive an active global ingredient from the catalog so that it is no longer available for new use.

## Ownership and scope
- Only administrators can archive global ingredients.
- The Archive action is available for Active rows only; restoring an Archived ingredient is covered by the separate Restore global ingredient Stories.

## Lifecycle behavior
- Archive requires a confirmation dialog that shows the ingredient name and the action.
- Cancel closes the dialog without changing the ingredient. Confirm archives it.
- After success, the list stays open and refreshes, the ingredient appears under Archived, and a centered success snackbar appears.
- Archived rows do not provide Edit or Archive. Delete is available only when the ingredient has no recipe references.

## Acceptance criteria
- Given an administrator selects Archive for an active ingredient, when the confirmation dialog opens, then it shows the ingredient name and Archive action with Cancel and Confirm buttons.
- Given the administrator selects Cancel, when the dialog closes, then the ingredient remains active.
- Given the administrator confirms Archive, when the action succeeds, then the list refreshes, the ingredient appears under Archived, and a centered success snackbar appears.
- Given an ingredient is archived, when its row is shown, then Edit and Archive are not available.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: AC-32
- Domain rules: R-02, R-22, R-38

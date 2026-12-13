---
status: ready
depends_on: []
---
# Restore global ingredient (backend)

As an administrator, I want to restore an archived global ingredient so that it is active and available for new use again.

## Ownership and scope
- Only administrators can restore global ingredients.
- Only Archived global ingredients can be restored.

## Lifecycle behavior
- Restoring changes the ingredient status from Archived to Active.
- The restored ingredient is available for new recipe ingredient entries. Existing recipe ingredient entries remain unchanged and valid.
- A global ingredient name remains unique across Active and Archived global ingredients using case-insensitive comparison. Restore is rejected if another global ingredient has the same name.

## Validation and edge cases
- Reject a restore request for an ingredient that is not Archived; its status remains unchanged.
- Reject a restore when another Active or Archived global ingredient has a matching name without regard to case; the ingredient remains Archived.

## Acceptance criteria
- Given an administrator restores an Archived global ingredient with no name conflict, when the action succeeds, then its status becomes Active and it is available for new recipe ingredient entries.
- Given an Archived global ingredient has existing recipe ingredient entries, when it is restored, then those entries remain unchanged and valid.
- Given an administrator attempts to restore an ingredient that is not Archived, when the action is submitted, then the request is rejected and the status remains unchanged.
- Given an administrator restores an Archived ingredient whose name matches another Active or Archived global ingredient without regard to case, when validation runs, then the restore is rejected and the ingredient remains Archived.

## Traceability
- PRD candidates: US-01, US-07
- Acceptance criteria: AC-32 (lifecycle context; restore behavior confirmed during Story preparation)
- Domain rules: R-02, R-22, R-38

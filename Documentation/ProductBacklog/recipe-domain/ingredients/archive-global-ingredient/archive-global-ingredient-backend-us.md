---
status: ready
depends_on: []
---
# Archive global ingredient (backend)

As an administrator, I want to archive an active global ingredient so that it is no longer available for new use while existing recipes remain valid.

## Ownership and scope
- Only administrators can archive global ingredients.
- Any active global ingredient may be archived, including one without recipe references.

## Lifecycle behavior
- Archiving changes the ingredient status from Active to Archived.
- Existing recipe ingredient entries continue to reference the archived ingredient.
- Archived ingredients cannot be added to new recipe ingredient entries.
- An archived ingredient cannot be archived again; restoring it is covered by the separate Restore global ingredient Stories.

## Acceptance criteria
- Given an administrator archives an active global ingredient, when the action succeeds, then its status becomes Archived.
- Given recipe ingredient entries reference the ingredient, when it is archived, then existing entries remain valid and new entries cannot reference it.
- Given an administrator attempts to archive an already archived ingredient, when the action is submitted, then no second archive transition is performed.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: AC-32
- Domain rules: R-02, R-22, R-38

---
status: ready
depends_on: []
---
# Permanently delete global ingredient (backend)

As an administrator, I want to permanently delete an unreferenced global ingredient so that unused catalog entries can be removed.

## Ownership and scope
- Only administrators can permanently delete global ingredients.
- An ingredient may be deleted while Active or Archived, but only when no recipe ingredient entries reference it.

## Lifecycle behavior
- Permanent deletion removes the global ingredient and its owned data from the catalog.
- If recipe ingredient entries reference the ingredient, permanent deletion is rejected. The ingredient must remain available to those existing references and can be archived instead.

## Acceptance criteria
- Given an active or archived global ingredient has no recipe ingredient references, when an administrator permanently deletes it, then it is removed from the catalog.
- Given any recipe ingredient entry references the ingredient, when an administrator attempts permanent deletion, then deletion is rejected and existing references remain valid.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: AC-32
- Domain rules: R-02, R-22, R-38

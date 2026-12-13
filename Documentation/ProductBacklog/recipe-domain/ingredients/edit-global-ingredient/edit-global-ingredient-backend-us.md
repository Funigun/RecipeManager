---
status: ready
depends_on: []
---
# Edit global ingredient (backend)

As an administrator, I want to edit an active global ingredient so that its shared catalog data stays correct.

## Ownership and scope
- Only administrators can edit global ingredients.
- Archived global ingredients cannot be edited.

## Lifecycle behavior
- An edit can change Name, ShoppingListCategory, Categories, and Conversions.
- PrimaryUnit cannot be changed after creation.
- Name remains required, is at most 100 characters, and must be unique across the global catalog regardless of Active or Archived status, using case-insensitive comparison and excluding the ingredient being edited.
- Categories are optional and may contain multiple existing active categories.
- Conversions are optional and are saved as the complete current set. Each conversion maps an alternate unit directly to the primary unit, has a decimal ratio greater than 0 and at most 1000, uses a unit other than the primary unit, and has a unique alternate unit within the ingredient.

## Validation and edge cases
- Reject a blank or overlength name, or a case-insensitive name match belonging to another global ingredient, whether Active or Archived.
- Reject a missing shopping-list category or unavailable unit/category reference.
- Reject conversion ratios outside the allowed range, the primary unit as an alternate unit, or duplicate alternate units.
- Do not permit changes to PrimaryUnit or edits to archived ingredients.

## Acceptance criteria
- Given an administrator edits an active ingredient, when valid changes are submitted, then Name, ShoppingListCategory, Categories, and the complete current Conversions set are saved.
- Given an administrator edits an ingredient, when PrimaryUnit is submitted with a different value, then the primary unit remains unchanged.
- Given an administrator saves a name that matches another global ingredient without regard to case, when validation runs, then the edit is rejected whether the other ingredient is Active or Archived; the ingredient's existing name does not count as a duplicate of itself.
- Given an administrator edits an archived ingredient, when the edit is submitted, then the edit is rejected.
- Given an administrator removes all conversion rows, when the edit is saved, then the ingredient has no conversions.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: None in the PRD; behavior confirmed during story preparation
- Domain rules: R-02, R-05, R-07, R-21, R-22, R-33, R-36; Shopping Lists R-04; Units R-26

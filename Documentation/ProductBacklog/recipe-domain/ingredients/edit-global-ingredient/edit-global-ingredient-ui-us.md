---
status: ready
depends_on: []
---
# Edit global ingredient (UI)

As an administrator, I want to edit an active global ingredient in the admin panel so that I can maintain its shared catalog data.

## Ownership and scope
- Only administrators can edit global ingredients.
- Edit opens in the same modal pattern as Create. Archived ingredients cannot be edited.

## Lifecycle behavior
- The modal shows Name, PrimaryUnit, ShoppingListCategory, Categories, and Conversions.
- PrimaryUnit is shown read-only.
- Categories loads the ingredient's current assignments and allows multiple existing active categories.
- Conversions loads the ingredient's current rows. Administrators can add or remove rows, and Save submits the complete current set with the other edits.
- Name is required, at most 100 characters, and unique across the global catalog without regard to case, including Archived ingredients and excluding the ingredient being edited.
- Conversion ratios accept decimal values greater than 0 and at most 1000; the primary unit cannot be an alternate unit and each alternate unit can appear only once.
- Cancel closes the modal without saving. On success, the modal closes, the list refreshes, and a centered success snackbar appears.

## Validation and edge cases
- Show API validation errors beside the matching fields. Show other API errors in a snackbar.
- ShoppingListCategory is required. Categories and Conversions are optional.

## Acceptance criteria
- Given an administrator opens Edit for an active ingredient, when the modal is shown, then its current values are loaded and PrimaryUnit is read-only.
- Given an administrator edits Categories or Conversions, when Save is selected, then the complete current set is saved with the other changes.
- Given an administrator selects Save, when API validation fails, then matching errors appear beside their fields and other errors appear in a snackbar.
- Given an administrator submits a name matching another Active or Archived global ingredient without regard to case, when validation fails, then the name error appears beside Name; the ingredient's own current name is allowed.
- Given an administrator saves valid changes, when the edit succeeds, then the modal closes, the catalog refreshes, and a centered success snackbar appears.
- Given an administrator selects Cancel, when the modal closes, then unsaved changes are discarded.
- Given an ingredient is archived, when the catalog is shown, then Edit is not available for that ingredient.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: None in the PRD; behavior confirmed during story preparation
- Domain rules: R-02, R-05, R-07, R-21, R-22, R-33, R-36; Shopping Lists R-04; Units R-26

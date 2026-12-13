---
status: ready
depends_on: []
---
# Create global ingredient (UI)

As an administrator, I want to create a global ingredient in the admin panel so that it can be used from the shared catalog.

## Ownership and scope
- Only administrators can access the create flow.
- Create opens in a modal from the catalog list.

## Lifecycle behavior
- The modal includes required Name, PrimaryUnit, and ShoppingListCategory fields.
- PrimaryUnit and ShoppingListCategory each select one existing catalog item.
- Categories is an optional multi-select of existing active classification categories.
- An optional Conversions section supports multiple rows. Each row selects an existing alternate unit and accepts a ratio meaning one alternate unit equals that amount of the primary unit.
- Administrators can add and remove conversion rows. Conversion changes are saved together with the ingredient when Save is selected.
- Ratios accept decimal values greater than 0 and at most 1000. The primary unit cannot be selected as an alternate unit, and an alternate unit can appear only once.
- Cancel closes the modal without saving. After a successful save, the modal closes, the list stays open and refreshes, and a centered success snackbar appears.

## Validation and edge cases
- Show API validation errors beside the matching fields. Show other API errors in a snackbar.
- Name is required, at most 100 characters, and unique across the global catalog without regard to case, including Archived ingredients.
- PrimaryUnit and ShoppingListCategory are required. Categories and Conversions are optional.

## Acceptance criteria
- Given an administrator opens Create, when the modal is shown, then it contains Name, PrimaryUnit, ShoppingListCategory, Categories, and an optional Conversions section.
- Given an administrator selects Categories, when the choices are shown, then multiple existing active classification categories can be selected.
- Given an administrator adds conversion rows, when the rows are edited, then each row has an existing alternate-unit selection and a decimal ratio greater than 0 and at most 1000; rows can be added or removed.
- Given an administrator selects Save, when field validation fails, then matching API validation errors appear beside their fields and other errors appear in a snackbar.
- Given an administrator submits a name matching an Active or Archived global ingredient without regard to case, when validation fails, then the name error appears beside Name.
- Given an administrator selects Save with valid data, when creation succeeds, then the modal closes, the catalog refreshes, and a centered success snackbar appears.
- Given an administrator selects Cancel, when the modal closes, then unsaved changes are discarded.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: None in the PRD; behavior confirmed during story preparation
- Domain rules: R-02, R-05, R-07, R-21, R-22, R-33, R-36; Shopping Lists R-04; Units R-26

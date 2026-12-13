---
status: draft
depends_on: []
---
# Edit a global recipe category (UI)

As an administrator, I want to edit a recipe category inline so that I can correct its name or type without losing its recipe assignments.

## Ownership and scope
- Only administrators can edit categories.
- Editing opens the selected catalog row for inline editing.

## Lifecycle behavior
- The editable row includes Name and a Type selector with Save and Cancel actions. The selector loads stable type IDs and friendly labels from the shared recipe category type-options endpoint.
- Cancel leaves the category and its assignments unchanged.

## Validation and edge cases
- Name validation checks the trimmed value against every category, across types and statuses, case-insensitively.
- Field errors appear beside their fields; other failures appear inline. Failed edits preserve the entered values and current catalog filter.

## Acceptance criteria
- Given an administrator selects Edit, when the row opens, then its current name and type are shown with Save and Cancel.
- Given an administrator saves an invalid or globally duplicate name, when validation fails, then the reason appears beside Name and the row remains editable.
- Given an administrator saves a valid change, when the update succeeds, then the row refreshes in place, existing recipe assignments remain, and an accessible status announcement reports success.
- Given an administrator selects Cancel, when editing ends, then the saved category remains unchanged.

## Traceability
- Acceptance criteria: Ingredients AC-49, AC-52, AC-54; Meal Planning AC-65–AC-68
- Domain rules: Recipes R-50
- User-confirmed requirement: name uniqueness spans all `RecipeCategoryType` values


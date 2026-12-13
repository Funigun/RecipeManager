---
status: draft
depends_on: []
---
# Edit a global recipe category (backend)

As an administrator, I want to edit a global recipe category so that its name and type stay accurate.

## Ownership and scope
- Only administrators can edit global categories.
- Editing a category preserves the category identity and all existing recipe assignments.

## Lifecycle behavior
- An administrator can change a category's name or type.
- Names are trimmed, required, at most 100 characters, and unique case-insensitively across every type and active or inactive category.

## Validation and edge cases
- A category cannot be renamed to another category's name, even when the other category has a different type or is inactive.
- Exclude the category being edited from duplicate-name checks.
- Reject unsupported `RecipeCategoryType` values and deny edits by regular users.

## Acceptance criteria
- Given an administrator submits a valid name or type change, when the update succeeds, then the category is updated and its recipe assignments remain attached.
- Given an administrator submits a blank, overlong, or globally duplicate name, when validation fails, then the update is rejected with a clear reason and the category remains unchanged.
- Given an administrator submits an invalid type or a regular user attempts an edit, when the request is handled, then the category remains unchanged.

## Traceability
- Acceptance criteria: Ingredients AC-49, AC-54; Recipes AC-43
- Domain rules: Recipes R-50
- User-confirmed requirement: name uniqueness spans all `RecipeCategoryType` values


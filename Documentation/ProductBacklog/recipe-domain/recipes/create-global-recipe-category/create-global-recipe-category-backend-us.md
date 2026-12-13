---
status: draft
depends_on: []
---
# Create a global recipe category (backend)

As an administrator, I want to create a global recipe category so that users can classify recipes consistently.

## Ownership and scope
- Only administrators can create categories in the global catalog.
- A new category is active and can be selected for recipes.

## Lifecycle behavior
- A category has a required name and one valid `RecipeCategoryType`.
- The name is trimmed before validation and storage, is at most 100 characters, and is unique case-insensitively across all types and active or inactive categories.

## Validation and edge cases
- Reject a blank name, a name longer than 100 characters, an invalid type, or a name matching any existing category regardless of type or status.
- Regular users cannot create global categories.

## Acceptance criteria
- Given an administrator submits a valid name and type, when creation succeeds, then an active category is saved and is available for recipe selection.
- Given a submitted name is blank, too long, or duplicates an active or inactive category under any type without regard to case, when creation is validated, then creation is rejected with a clear validation reason.
- Given a submitted type is not a supported `RecipeCategoryType`, when creation is validated, then creation is rejected.
- Given a regular user attempts to create a category, when the request is handled, then the catalog is unchanged.

## Traceability
- Acceptance criteria: Recipes AC-43 (existing category constraints); Meal Planning AC-62 (name validation pattern)
- Domain rules: Recipes R-50; Meal Planning R-54 (name validation pattern)
- User-confirmed requirement: name uniqueness spans all `RecipeCategoryType` values


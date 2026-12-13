---
status: draft
depends_on: []
---
# Restore a global recipe category (backend)

As an administrator, I want to restore a recipe category so that it can be selected for new recipes again.

## Ownership and scope
- Only administrators can restore inactive categories.
- Restoring a category does not change its existing recipe assignments.

## Lifecycle behavior
- A restored category becomes active and is available for new recipe category selections.

## Acceptance criteria
- Given an administrator restores an inactive category, when the operation succeeds, then it becomes active and is available for new recipe assignments.
- Given a regular user attempts to restore a category, when the request is handled, then the category remains inactive.

## Traceability
- Acceptance criteria: Meal Planning AC-61; Ingredients AC-50; Shopping Lists AC-64
- Domain rules: Recipes R-50; Meal Planning R-53


---
status: draft
depends_on: []
---
# Soft-delete a global recipe category (backend)

As an administrator, I want to soft-delete a recipe category so that it cannot be selected for new recipes while existing recipes keep their classification.

## Ownership and scope
- Only administrators can soft-delete categories.
- Soft-deletion applies to active categories, including categories already assigned to recipes.

## Lifecycle behavior
- A soft-deleted category becomes inactive and is excluded from new recipe category selections.
- Existing recipe assignments remain valid and continue to reference the category.

## Acceptance criteria
- Given an administrator soft-deletes an active category, when the operation succeeds, then it becomes inactive and is unavailable for new recipe assignments.
- Given the category is already assigned to recipes, when it is soft-deleted, then those assignments remain valid and unchanged.
- Given a regular user attempts to soft-delete a category, when the request is handled, then the catalog and assignments remain unchanged.

## Traceability
- Acceptance criteria: Meal Planning AC-60; Shopping Lists AC-62–AC-63; Ingredients AC-50
- Domain rules: Recipes R-50; Meal Planning R-53


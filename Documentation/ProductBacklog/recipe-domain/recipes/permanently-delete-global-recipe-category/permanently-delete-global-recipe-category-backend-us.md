---
status: draft
depends_on: []
---
# Permanently delete a global recipe category (backend)

As an administrator, I want to permanently delete an unused inactive recipe category so that obsolete catalog entries can be removed.

## Ownership and scope
- Only administrators can permanently delete categories.
- Permanent deletion is allowed only for inactive categories with no recipe assignments.

## Lifecycle behavior
- A category assigned to one or more recipes cannot be permanently deleted.
- A successful permanent deletion removes the category from the global catalog.

## Acceptance criteria
- Given an inactive category has no recipe assignments, when an administrator permanently deletes it, then it is removed from the catalog.
- Given a category is assigned to one or more recipes, when an administrator attempts permanent deletion, then deletion is blocked, the category and assignments remain unchanged, and the administrator receives a reason.
- Given the category is active or the request is from a regular user, when permanent deletion is attempted, then the category remains unchanged.

## Traceability
- Acceptance criteria: Meal Planning AC-56–AC-57; Ingredients AC-50; Shopping Lists AC-65
- Domain rules: Recipes R-50; Meal Planning R-53


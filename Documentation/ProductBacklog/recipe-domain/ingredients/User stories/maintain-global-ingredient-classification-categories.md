---
status: ready
depends_on: []
---
# Maintain global ingredient classification categories

As an administrator, I want to maintain global ingredient classification categories so that ingredients can be classified consistently.

## Ownership and scope
- The classification catalog is global and maintained by administrators.
- Classification categories are separate from shopping-list categories.

## Lifecycle behavior
- Administrators can add, rename, and delete categories.
- New categories become available for ingredient classification.
- Renaming a category retains its existing ingredient assignments.
- An unused category can be deleted. Deletion is blocked while any global or private ingredient uses it.

## Validation and edge cases
- Non-administrators cannot add, rename, or delete global categories.
- Category names are required, are at most 100 characters, and are unique using case-insensitive comparison.

## Acceptance criteria
- **AC-48:** Given an administrator adds a classification category, when an ingredient is classified, then the new category is available for assignment and remains separate from shopping-list categories.
- **AC-49:** Given a category is renamed, when the change is saved, then its existing ingredient assignments remain attached to that category.
- **AC-50:** Given a category has no ingredient assignments, when an administrator deletes it, then it is removed from the global catalog; if any global or private ingredient uses it, deletion is blocked and the reason is shown.
- **AC-51:** Given a user is not an administrator, when they access the global classification catalog, then they cannot add, rename, or delete categories.
- **AC-52:** Given an administrator adds or edits a category, when the inline row is opened, then Save applies the change and Cancel leaves the catalog unchanged.
- **AC-53:** Given an administrator views the catalog, when they filter, sort, or page through categories, then name filtering works, the name header toggles A–Z/Z–A, and bottom controls provide page sizes of 5, 10, and 20 with Previous/Next navigation.
- **AC-54:** Given an administrator adds or renames a category, when its name is empty, longer than 100 characters, or duplicates another category using case-insensitive comparison, then saving is rejected and the validation reason is shown.

## Traceability
- Acceptance criteria: AC-48, AC-49, AC-50, AC-51, AC-52, AC-53, AC-54
- Domain rules: R-33

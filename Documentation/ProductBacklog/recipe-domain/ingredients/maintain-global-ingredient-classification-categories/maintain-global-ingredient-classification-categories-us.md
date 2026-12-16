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
- Delete means soft-delete: the category becomes inactive, keeps its existing global and private ingredient assignments, is shown as deprecated, and cannot be used for new assignments.
- An inactive category can be restored by an administrator.
- An inactive category can be permanently deleted only while no global or private ingredient uses it.

## Validation and edge cases
- Non-administrators cannot add, rename, or delete global categories.
- Category names are required, are at most 100 characters, and are unique using case-insensitive comparison.

## Acceptance criteria
- **AC-48:** Given an administrator adds a classification category, when an ingredient is classified, then the new category is available for assignment and remains separate from shopping-list categories.
- **AC-49:** Given a category is renamed, when the change is saved, then its existing ingredient assignments remain attached to that category.
- **AC-50:** Given a category is soft-deleted, when any global or private ingredient already uses it, then those assignments remain attached, the category is shown as deprecated, and it cannot be used for a new assignment. An administrator can restore it, and can permanently delete it only while it is inactive and has no assignments.
- **AC-51:** Given a user is not an administrator, when they access the global classification catalog, then they cannot add, rename, or delete categories.
- **AC-52:** Given an administrator creates a category, when the create form above the catalog is submitted, then a valid category is added; given an administrator edits a category, when its row opens inline, then Save applies the change and Cancel leaves the category unchanged.
- **AC-53:** Given an administrator views the catalog, when they filter, sort, or page through categories, then the status filter supports All, Active, and Inactive; name filtering works; the name header toggles A–Z/Z–A; and bottom controls provide page sizes of 5, 10, and 20 with page navigation, including first and last page controls.
- **AC-54:** Given an administrator adds or renames a category, when its name is empty, longer than 100 characters, or duplicates another category using case-insensitive comparison, then saving is rejected and the validation reason is shown.

## Traceability
- Acceptance criteria: AC-48, AC-49, AC-50, AC-51, AC-52, AC-53, AC-54
- Domain rules: R-33

---
status: ready
depends_on: []
---
# Maintain the global meal-category catalog

As an administrator, I want to maintain the global meal-category catalog so that users share consistent categories.

## Ownership and scope
- The meal-category catalog is global and maintained by administrators.
- Administrators can create and rename categories and delete categories that are not in use.
- Regular users can select categories but cannot create, rename, or delete catalog entries.

## Lifecycle behavior
- An administrator can add a category to the global catalog.
- A category added by an administrator is available when a regular user selects a meal category.
- An administrator can rename a category; the renamed category remains available for regular users to select.
- An administrator can delete a category when no meal-plan entry references it.
- A category referenced by one or more meal-plan entries cannot be deleted.

## Acceptance criteria
- **AC-23:** When an administrator adds a category to the global catalog, it is available for regular users to select; regular users cannot create, rename, or delete catalog entries.
- **AC-55:** When an administrator renames a category, the renamed category appears in the global catalog and is available for regular users to select.
- **AC-56:** When an administrator confirms deletion of a category that is not assigned to a meal-plan entry, the category is removed from the global catalog and is no longer available for selection.
- **AC-57:** When an administrator attempts to delete a category assigned to one or more meal-plan entries, deletion is blocked, the category remains in the catalog, and the administrator sees a message that it is in use.
- **AC-58:** The admin catalog displays all categories in one unpaged list, initially sorted by name A–Z; the administrator can filter by name and toggle name sorting between A–Z and Z–A.
- **AC-59:** Category names are added and renamed inline, with Save and Cancel actions.

## Traceability
- Acceptance criteria: AC-23, AC-55–AC-59
- Domain rules: R-15, R-25, R-53

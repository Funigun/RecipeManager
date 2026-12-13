---
status: draft
depends_on: []
---
# Browse the global recipe category catalog (backend)

As an administrator, I want to browse the global recipe category catalog so that I can manage categories across all recipe category types.

## Behavior
- The catalog includes active and inactive categories and identifies each category's name, type, and status.
- Administrators can retrieve categories of every type. Regular recipe workflows can retrieve active categories for selection.
- Category names are unique across all `RecipeCategoryType` values, including inactive categories.

## Acceptance criteria
- Given an administrator browses the catalog, when results are returned, then active and inactive categories from every type are available with their type and status.
- Given a regular user retrieves categories for a recipe, when results are returned, then inactive categories are excluded.
- Given categories have the same name under different types or statuses, when catalog data is validated, then the catalog does not treat them as distinct names.

## Traceability
- Acceptance criteria: Recipes AC-43 (existing category constraints)
- Domain rules: Recipes R-50
- User-confirmed requirement: category names are unique globally regardless of `RecipeCategoryType`


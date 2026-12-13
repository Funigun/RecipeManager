---
status: draft
depends_on: []
---
# Browse the global recipe category catalog (UI)

As an administrator, I want to browse the global recipe category catalog in the Admin Panel so that I can find and manage categories across all types.

## Behavior
- The catalog shows category name, friendly type, and active or inactive status.
- The list supports All, Active, and Inactive status filters, name filtering, name sorting A–Z or Z–A, and page sizes of 5, 10, and 20, defaulting to 10.
- Loading, load error with Retry, empty catalog, and no-match states are shown. Retry preserves the selected filter.
- Controls work on phone and desktop and are keyboard-operable with accessible names.

## Acceptance criteria
- Given an administrator opens the catalog, when categories load, then the list shows names, types, and statuses and defaults to All with name sorting A–Z.
- Given an administrator filters or sorts the catalog, when results update, then the selected status and name filters are applied across every category type.
- Given the catalog is loading, fails, is empty, or has no matches, when the corresponding state occurs, then the view shows a loading skeleton, Retry error, empty message, or distinct no-match message.
- Given the catalog is used on desktop, tablet, or mobile, when an administrator navigates it, then its controls remain usable and accessible.

## Traceability
- Acceptance criteria: Meal Planning AC-58, AC-63–AC-68; Ingredients AC-53
- Domain rules: Recipes R-50
- User-confirmed requirement: the catalog is global across `RecipeCategoryType` values


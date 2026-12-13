---
status: ready
depends_on: []
---
# Browse global ingredient catalog (UI)

As an administrator, I want to browse and filter global ingredients so that I can manage the shared catalog.

## Behavior
- Show a table with Name, Status, PrimaryUnit, ShoppingListCategory, and Actions.
- The Actions column in this pilot provides Edit, Archive, and Delete. Standalone category and conversion management actions are out of scope.
- Do not provide a separate ingredient detail view in this pilot.
- Provide Name, Status, ShoppingListCategory, and Categories filters. Filters can be combined. Name matching is partial and case-insensitive; each category filter allows multiple selections, and matching uses any selected value.
- Status choices are All, Active, and Archived; Active is selected by default. Deprecated classification categories remain selectable in the Categories filter.
- Default ordering is Name ascending. Administrators can sort by Name, PrimaryUnit, ShoppingListCategory, or Status and toggle ascending/descending. Active comes before Archived when Status is sorted ascending.
- Provide page sizes 5, 10, 25, and 50, with 10 selected by default, plus Previous and Next controls.
- Active rows provide Edit and Archive. Archived rows do not provide Edit or Archive. Delete is disabled when recipe references prevent permanent deletion.

## Acceptance criteria
- Given an administrator opens the catalog, when the list is shown, then it displays Name, Status, PrimaryUnit, ShoppingListCategory, and Actions.
- Given an administrator uses a filter, when multiple filters are active, then the list applies them together; category filters allow multiple values and match any selected value.
- Given an administrator opens the Status filter, when the choices are shown, then All, Active, and Archived are available and Active is selected by default.
- Given an administrator sorts by a supported column, when the sort direction is changed, then the list switches between ascending and descending; Name ascending is the initial order and Active precedes Archived for Status ascending.
- Given an administrator changes page size, when the list refreshes, then 5, 10, 25, and 50 are available, 10 is the default, and Previous/Next controls move between pages.
- Given an ingredient is archived, when its row is shown, then Edit and Archive are not available.
- Given an ingredient has recipe references, when its row is shown, then Delete is disabled.
- Given an administrator opens an ingredient row, when they choose an available action, then the pilot supports Edit, Archive, or Delete without a separate detail view.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: None in the PRD; behavior confirmed during story preparation
- Domain rules: R-02, R-22, R-33, R-38; Shopping Lists R-04

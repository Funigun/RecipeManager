---
status: ready
depends_on: []
---
# Browse global ingredient catalog (backend)

As an administrator, I want to query the global ingredient catalog so that I can find and manage shared ingredients.

## Behavior
- Only administrators can use the catalog management query.
- The query supports ingredient status, name, shopping-list category, and classification category filters.
- All active filters apply together. Name matching is partial and case-insensitive. Multiple selected category values match an ingredient when it has any selected value.
- Deprecated classification categories remain available as filter values so administrators can find ingredients that still use them.
- Results can be sorted by name, primary unit, shopping-list category, or status. Name ascending is the default; status ascending places Active before Archived. Each sort supports the reverse order.
- Results support page sizes of 5, 10, 25, and 50; the default is 10.
- The query provides the recipe-reference information needed for the UI to disable permanent deletion when an ingredient is referenced.

## Acceptance criteria
- Given an administrator chooses All, Active, or Archived, when the catalog is queried, then results match the selected status; Active is the default.
- Given an administrator enters a name filter, when the catalog is queried, then any ingredient whose name contains the text without case sensitivity can match.
- Given an administrator selects shopping-list categories or classification categories, when the catalog is queried, then an ingredient can match any selected value within each filter, and different filter types apply together.
- Given an administrator sorts the catalog, when the sort field is name, primary unit, shopping-list category, or status, then results follow the selected direction; the default is name ascending and Active precedes Archived in status ascending.
- Given an administrator selects a page size, when the catalog is queried, then results support 5, 10, 25, and 50 items per page, with 10 as the default.
- Given an administrator views a result, when its recipe-reference state is evaluated, then the UI can determine whether permanent deletion is allowed.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: None in the PRD; behavior confirmed during story preparation
- Domain rules: R-02, R-22, R-33, R-38; Shopping Lists R-04

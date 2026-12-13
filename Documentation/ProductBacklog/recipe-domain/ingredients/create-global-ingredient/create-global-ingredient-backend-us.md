---
status: ready
depends_on: []
---
# Create global ingredient (backend)

As an administrator, I want to create a global ingredient so that users can select it from the shared catalog.

## Ownership and scope
- Only administrators can create global ingredients.
- A created global ingredient belongs to the shared catalog and is available for regular users to select.

## Lifecycle behavior
- A global ingredient has a required name, primary unit, and shopping-list category.
- Name is at most 100 characters and must be unique across the global ingredient catalog, regardless of Active or Archived status, using case-insensitive comparison.
- Classification categories are optional and can include multiple existing active categories.
- Conversions are optional. Each conversion maps one alternate unit directly to the primary unit.
- Each conversion ratio is a decimal greater than 0 and at most 1000. An alternate unit must differ from the primary unit, and an alternate unit can appear only once for an ingredient.
- The submitted conversion rows are saved with the ingredient as one current set.

## Validation and edge cases
- Reject a missing or blank name, a name longer than 100 characters, or a case-insensitive name match with any existing global ingredient, whether Active or Archived.
- Reject a missing primary unit or shopping-list category, or a reference to a unit/category that is not available.
- Reject inactive classification categories, non-positive ratios, ratios above 1000, the primary unit as an alternate unit, and duplicate alternate units.

## Acceptance criteria
- Given an administrator submits valid ingredient data, when creation succeeds, then the global ingredient is saved in the shared catalog and is available to regular users.
- Given an administrator submits a name that is blank, longer than 100 characters, or matches another global ingredient's name without regard to case, when creation is validated, then creation is rejected, including when the existing ingredient is Archived.
- Given an administrator omits the primary unit or shopping-list category, when creation is validated, then creation is rejected.
- Given an administrator submits category or conversion values, when creation succeeds, then all submitted values are saved with the ingredient; zero conversion rows and zero classification categories are also valid.
- Given an administrator submits a conversion, when it is validated, then its ratio is greater than 0 and at most 1000, its alternate unit differs from the primary unit, and no other conversion for that ingredient uses the same alternate unit.

## Traceability
- PRD candidate: US-01
- Acceptance criteria: AC-01
- Domain rules: R-02, R-05, R-07, R-21, R-22, R-33, R-36; Shopping Lists R-04; Units R-26

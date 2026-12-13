---
status: draft
depends_on: []
---
# Create a global recipe category (UI)

As an administrator, I want to add a recipe category from the Admin Panel so that it becomes available for recipe classification.

## Ownership and scope
- Only administrators can use the create flow.
- The category is added inline in the catalog.

## Lifecycle behavior
- The new row has a Name field and a required Type selector. It loads stable type IDs and friendly labels from the shared recipe category type-options endpoint, including Events and occasions, Cuisine, Course, Meal Type, and Cooking method.
- Save creates the category. Cancel discards the row without changing the catalog.

## Validation and edge cases
- Name is trimmed, required, at most 100 characters, and unique case-insensitively across every type and status.
- Field validation appears beside the relevant field. Other request failures appear inline without losing the entered values or active filter.

## Acceptance criteria
- Given an administrator selects Add, when the entry row opens, then it provides Name, Type, Save, and Cancel.
- Given an administrator submits a blank, overlong, or globally duplicate name, when validation fails, then the reason appears beside Name and the entered values remain available to correct.
- Given an administrator saves a valid name and type, when creation succeeds, then the catalog updates in place and an accessible status announcement reports success.
- Given an administrator selects Cancel, when the entry row closes, then no category is created and the catalog is unchanged.

## Traceability
- Acceptance criteria: Ingredients AC-52, AC-54; Meal Planning AC-62, AC-65, AC-67–AC-68
- Domain rules: Recipes R-50; Meal Planning R-54
- User-confirmed requirement: name uniqueness spans all `RecipeCategoryType` values


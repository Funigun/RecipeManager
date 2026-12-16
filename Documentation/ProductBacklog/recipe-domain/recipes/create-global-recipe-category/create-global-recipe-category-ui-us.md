---
status: draft
depends_on: []
---
# Create a global recipe category (UI)

As an administrator, I want to add a recipe category from the Admin Panel so that it becomes available for recipe classification.

## Ownership and scope
- Only administrators can use the create flow.
- The create form appears above the catalog list.

## Lifecycle behavior
- The create form has a Name field and a required Type selector. It loads stable type IDs and friendly labels from the shared recipe category type-options endpoint, including Events and occasions, Cuisine, Course, Meal Type, and Cooking method.
- Submitting Add creates the category. The form remains available after a failed request and clears its fields after success.

## Validation and edge cases
- Name is trimmed, required, at most 100 characters, and unique case-insensitively across every type and status.
- Field validation appears beside the relevant field. Other request failures appear inline without losing the entered values or active filter.

## Acceptance criteria
- Given an administrator opens the catalog, when the view loads, then the create form above the list provides Name, Type, and Add.
- Given an administrator submits a blank, overlong, or globally duplicate name, when validation fails, then the reason appears beside Name and the entered values remain available to correct.
- Given an administrator saves a valid name and type, when creation succeeds, then the catalog updates in place and the UI shows the global success snackbar.

## Traceability
- Acceptance criteria: Ingredients AC-52, AC-54; Meal Planning AC-62, AC-65, AC-67–AC-68
- Domain rules: Recipes R-50; Meal Planning R-54
- User-confirmed requirement: name uniqueness spans all `RecipeCategoryType` values


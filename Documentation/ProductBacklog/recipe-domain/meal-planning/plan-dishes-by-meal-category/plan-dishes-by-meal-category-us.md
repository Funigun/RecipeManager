---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md
  - Documentation/ProductBacklog/recipe-domain/dishes/plan-dishes-and-use-their-nutrition/plan-dishes-and-use-their-nutrition-us.md
---
# Plan Dishes by meal category

As a user, I want to assign Dishes to meal categories on each day so that I can plan meals by time of day and include multiple Dishes in a category.

## Collection rules
- Each user has exactly one Meal Plan per calendar day. A plan may contain any number of Dish entries.
- Each entry assigns one Dish to exactly one category from the global meal-category catalog and represents one serving.

## Membership behavior
- A user can assign Dishes to a day's Meal Plan.
- Multiple Dishes may be assigned to the same category, and all assignments are retained.
- A Dish with associated Recipes uses the selected preparation as defined by the Dishes Story.

## Constraints
- A user's Meal Plan date is a calendar date with no time or timezone component.

## Acceptance criteria
- **AC-16:** A saved Dish assignment has exactly one category from the global meal-category catalog and represents one serving.
- **AC-17:** Adding another Dish to a category retains both assignments.
- **AC-25:** A user has no more than one Meal Plan for a calendar date, and the saved date has no time or timezone component.

## Traceability
- Acceptance criteria: AC-16, AC-17, AC-25
- Domain rules: R-15, R-16, R-25, R-28, R-29

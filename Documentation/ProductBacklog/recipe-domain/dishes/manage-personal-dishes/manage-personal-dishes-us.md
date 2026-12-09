---
status: ready
depends_on: []
---
# Manage personal Dishes

As a user, I want to create and manage my own Dishes so that I can plan meals that may or may not have preparation Recipes.

## Ownership and scope
- Each Dish is owned and managed by the user who creates it.
- A Dish may have zero or more associated Recipes. They are alternative preparations, not components combined into the Dish.
- Each Recipe may be associated with at most one Dish.

## Lifecycle behavior
- A Dish has a required name of at most 250 characters and a required valid image URL of at most 2,000 characters.
- A Dish without associated Recipes has nutrition values for calories, protein, fat, and carbohydrates, expressed per serving.

## Acceptance criteria
- **AC-33:** When a user saves a Dish, it is owned and managed by that user.
- **AC-34:** A user may associate zero or more Recipes with a Dish; associated Recipes are alternative preparations.
- **AC-35:** A saved Dish without associated Recipes has per-serving nutrition values for calories, protein, fat, and carbohydrates.
- **AC-40:** A saved Dish has a name of at most 250 characters and a valid image URL of at most 2,000 characters.

## Traceability
- Acceptance criteria: AC-33, AC-34, AC-35, AC-40
- Domain rules: R-39, R-40, R-41, R-42, R-46

## Open questions
- None.

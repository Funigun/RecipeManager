---
status: approved
topic: Domain redesign — Meal planning
---
# Meal Planning Decisions

## Decisions

### Meal categories

- <u>D-15 — Meal-planner categories (Recommended)</u>

  **Decision:** Use a global standard catalog of meal categories, including examples such as breakfast, lunch, dinner, and snack.

  **Reason:** This provides predefined categories without requiring user setup.

- <u>D-25 — Global category catalog ownership (User)</u>

  **Decision:** Admins create and maintain the global meal-category catalog.

  **Reason:** Central administration is consistent with the existing ownership of shared catalogs.

- <u>D-32 — Meal-category lifecycle and name constraint (User)</u>

  **Decision:** Meal-category names are required, trimmed before validation and storage, unique across active and soft-deleted categories using case-insensitive comparison, and limited to 100 characters. Validation extensions follow the `RecipeManager.API/Features/Validation` pattern used by `UnitValidationExtensions.cs`. Administrators may soft-delete any category. A soft-deleted category remains available to existing meal-plan entries but cannot be selected for new entries. Administrators may restore a soft-deleted category, which makes it available for new selections again. A category may be hard-deleted only when no meal-plan entry references it.

  **Reason:** Soft deletion preserves existing plans while removing a category from active use. Hard-delete eligibility protects referential history, and restore supports reversible catalog maintenance.

### Meal planning

- <u>D-16 — Meal-plan category assignments (Recommended)</u>

  **Decision:** A day may have multiple Dishes assigned to the same meal category; each Dish assignment has one category.

  **Reason:** This supports multi-Dish meals without introducing separate meal-slot entities.

- <u>D-30 — Meal plans per day (User)</u>

  **Decision:** Each user has exactly one meal plan per calendar day; a plan contains any number of categorized Dish entries.

  **Reason:** This matches the day-level plan model and keeps multiple recipes in a category as entries rather than separate plans.

- <u>D-31 — Meal-plan date (User)</u>

  **Decision:** Represent the plan date as a date-only calendar value, with no time or timezone.

  **Reason:** Plans represent calendar days rather than instants; date-only semantics avoid timezone shifts.

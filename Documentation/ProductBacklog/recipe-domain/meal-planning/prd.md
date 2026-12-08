---
status: approved
topic: Domain redesign — Meal planning
source: decisions.md
---
# Meal Planning

## Summary
Use one date-only meal plan per user per calendar day. A plan may contain any number of categorized Dish entries, including multiple Dishes assigned to the same meal category. Meal categories come from an admin-maintained global catalog.

## Users and permissions
See the shared roles and permissions in the [domain redesign overview](../overview.md#users-and-permissions).

## Domain rules

### Meal categories

- **R-15 — Meal-category catalog** *(Entities: Meal-plan entry, meal category; Source: D-15, D-25)*
  - Meal planning uses an admin-maintained global standard catalog of meal categories, including categories such as breakfast, lunch, dinner, and snack.
- **R-25 — Global category catalog ownership** *(Entities: Admin, user, meal category; Source: D-25)*
  - Admins create and maintain the global meal-category catalog.
  - Regular users cannot create, rename, soft-delete, hard-delete, or restore entries in the catalog.

- **R-53 — Meal-category lifecycle** *(Entities: Meal category, meal-plan entry; Source: D-32)*
  - An administrator may soft-delete any meal category, including one referenced by meal-plan entries.
  - A soft-deleted category remains valid for existing meal-plan entries but is excluded from category selection for new entries.
  - An administrator may restore a soft-deleted category, making it available for new entries again.
  - A category may be hard-deleted only when no meal-plan entry references it.
- **R-54 — Meal-category name constraint** *(Entity: Meal category; Source: D-32)*
  - A meal-category name is required and has a maximum length of 100 characters.
  - Leading and trailing spaces are trimmed before validation and storage.
  - Names are unique across active and soft-deleted categories using case-insensitive comparison.
  - Shared request-validation extensions belong under `RecipeManager.API/Features/Validation`, following the `UnitValidationExtensions.cs` pattern.

### Meal planning

- **R-16 — Meal-category assignments** *(Entities: Meal-plan entry, Dish, meal category; Source: D-16)*
  - A day may have multiple Dish assignments in the same meal category.
  - Each Dish assignment has exactly one meal category.
- **R-28 — Meal plans per day** *(Entities: User, meal plan, meal-plan entry; Source: D-30)*
  - Each user has exactly one meal plan per calendar day; a plan contains any number of categorized Dish entries.
- **R-29 — Meal-plan date** *(Entities: Meal plan; Source: D-31)*
  - A meal-plan date represents a calendar date only, with no time or timezone.

Dish ownership, preparation selection, and nutrition behavior are described in [Dishes](../dishes/prd.md#domain-rules).

## User stories

### US-10 — Plan Dishes by meal category
As a user, I want to assign Dishes to meal categories on each day so that I can plan meals by time of day and include multiple Dishes in a category.

**Acceptance criteria**
- **AC-16:** Given a day has a meal plan, when a Dish is assigned to it, then the assignment has exactly one category from the global meal-category catalog and represents one serving.
- **AC-17:** Given a day already has a Dish in a category, when another Dish is assigned to that same category, then both assignments are retained.
- **AC-25:** Given a user creates or updates a meal plan, when the plan date is saved, then the user has no more than one plan for that calendar date and the date has no time or timezone component.

**Related domain rules:** R-15, R-16, R-25, R-28, R-29

### US-20 — Maintain the global meal-category catalog
As an administrator, I want to maintain the global meal-category catalog so that users share consistent categories.

**Acceptance criteria**
- **AC-23 (meal-category catalog):** Given an administrator adds a category to the global meal-category catalog, when a regular user selects a meal category, then the added category is available; regular users cannot create, rename, soft-delete, hard-delete, or restore entries in that catalog.
- **AC-56:** Given a meal category is not assigned to a meal-plan entry, when an administrator confirms hard deletion, then the category is permanently removed from the catalog.
- **AC-57:** Given a meal category is assigned to one or more meal-plan entries, when an administrator attempts hard deletion, then hard deletion is blocked, the category remains in its current state, and the administrator sees a message that it is in use.
- **AC-58:** Given an administrator views the global catalog, when the list is displayed, then all categories appear in one unpaged list sorted by name A–Z; the administrator can filter by name and toggle between A–Z and Z–A sorting.
- **AC-60:** Given an administrator soft-deletes any category, when the change is saved, then existing meal-plan entries retain the category, the category is marked soft-deleted in the admin catalog, and it is unavailable for new meal-plan selections.
- **AC-61:** Given a soft-deleted category exists, when an administrator restores it, then it becomes available for new meal-plan selections again.
- **AC-62:** Given an administrator adds a category, when its trimmed name is empty, longer than 100 characters, or duplicates an active or soft-deleted category using case-insensitive comparison, then the change is rejected with a validation message.
- **AC-63:** Given an administrator opens the catalog, while categories are loading a table skeleton is shown; if loading fails, an inline error and Retry action are shown, and retry preserves the active filter.
- **AC-64:** Given the catalog has no categories, the administrator sees “No available categories” and an Add action; when a filter has no matches, the administrator sees a distinct no-match message and a Clear filter action.
- **AC-65:** Given category creation fails validation or submission, the administrator sees field validation at the name input or an inline submission error, and the entered name and active filter are preserved for retry.
- **AC-66:** Given a lifecycle action fails, the administrator sees an inline action error and the catalog/filter remain unchanged; a soft-delete or hard-delete confirmation remains open so the action can be retried or canceled.
- **AC-67:** Given category creation, soft deletion, restoration, or hard deletion succeeds, the catalog updates in place without a toast and an accessible status announcement reports the result.
- **AC-68:** Given an administrator uses the catalog on desktop, tablet, or mobile, the same responsive view remains usable; controls and dialogs are keyboard-operable, labeled, and announce relevant status changes.

**Related domain rules:** R-15, R-25, R-53, R-54

## UI and UX needs

- US-20 uses one admin catalog list without paging.
- Admins add categories inline with Save and Cancel actions.
- The list supports filtering by category name and toggling name sort between A–Z and Z–A.
- The admin list includes active and soft-deleted categories and visibly identifies soft-deleted entries.
- The admin list has no rename or edit action.
- Soft deletion and hard deletion use distinct app-styled confirmation dialogs.
- A soft-deleted category has a Restore action.
- Hard deletion is unavailable when the category is assigned to meal-plan entries, and the UI explains why.
- On initial load, the admin list shows a table skeleton. Load failures show an inline error with Retry and retain the current filter.
- An empty catalog shows “No available categories” with an Add action; a filter with no matches has a separate message and Clear filter action.
- Create validation errors appear at the name input. Failed submissions preserve the entered name and filter; lifecycle errors appear inline and preserve the current catalog state.
- Successful actions update the list in place without a toast and use an accessible status announcement.
- Use the responsive rules in `Documentation/MVP/UI-Specification.md` and keyboard-operable, labeled controls and dialogs. No WCAG conformance level is asserted here.

## Impact on existing system
The current `MealPlan` stores a timestamp and Recipe references without meal categories. The target uses one date-only plan per user per day, containing any number of Dish entries, each assigned to one global meal category and representing one serving. A Dish with associated Recipes identifies the selected preparation; nutrition behavior is defined in the [Dishes PRD](../dishes/prd.md).

## Documentation targets
- Update the MealPlan section in `Documentation/MVP/Domain.md` for categories, entries, and dates.
- Create or update `Documentation/ADR` records for significant meal-planning choices after deferred and open questions are resolved.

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
  - Regular users cannot create, rename, or delete entries in the catalog.

- **R-53 — Meal-category deletion in use** *(Entities: Meal category, meal-plan entry; Source: User-approved catalog behavior)*
  - A meal category cannot be deleted while one or more meal-plan entries reference it.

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
- **AC-23 (meal-category catalog):** Given an administrator adds a category to the global meal-category catalog, when a regular user selects a meal category, then the added category is available; regular users cannot create, rename, or delete entries in that catalog.
- **AC-55:** Given an administrator renames an existing meal category, when the change is saved, then the renamed category appears in the global catalog and is available for regular users to select.
- **AC-56:** Given a meal category is not assigned to a meal-plan entry, when an administrator confirms its deletion, then the category is removed from the global catalog and is no longer available for selection.
- **AC-57:** Given a meal category is assigned to one or more meal-plan entries, when an administrator attempts to delete it, then deletion is blocked, the category remains in the catalog, and the administrator sees a message that it is in use.
- **AC-58:** Given an administrator views the global catalog, when the list is displayed, then all categories appear in one unpaged list sorted by name A–Z; the administrator can filter by name and toggle between A–Z and Z–A sorting.
- **AC-59:** Given an administrator adds or renames a category, when editing it in the catalog, then the name is edited inline with Save and Cancel actions.

**Related domain rules:** R-15, R-25, R-53

## UI and UX needs

- US-20 uses one admin catalog list without paging.
- Admins add and rename categories inline with Save and Cancel actions.
- The list supports filtering by category name and toggling name sort between A–Z and Z–A.
- Deletion uses an app-styled confirmation dialog; categories assigned to meal-plan entries cannot be deleted, and the UI explains why.

## Impact on existing system
The current `MealPlan` stores a timestamp and Recipe references without meal categories. The target uses one date-only plan per user per day, containing any number of Dish entries, each assigned to one global meal category and representing one serving. A Dish with associated Recipes identifies the selected preparation; nutrition behavior is defined in the [Dishes PRD](../dishes/prd.md).

## Documentation targets
- Update the MealPlan section in `Documentation/MVP/Domain.md` for categories, entries, and dates.
- Create or update `Documentation/ADR` records for significant meal-planning choices after deferred and open questions are resolved.

---
status: approved
topic: Domain redesign — Ingredients
source: decisions.md
---
# Ingredients

## Summary
Provide a shared global ingredient catalog alongside user-owned private ingredients. A private ingredient may map to a global ingredient to reuse its identity and conversion information. Ingredient classification categories remain separate from shopping-list categories.

## Users and permissions
See the shared roles and permissions in the [domain redesign overview](../overview.md#users-and-permissions).

## Domain rules

### Ingredient catalog and lifecycle

- **R-02 — Ingredient catalog ownership** *(Entities: Ingredient; Source: D-02, D-22)*
  - The catalog contains admin-managed global ingredients and user-owned private ingredients.
- **R-03 — Private-to-global ingredient mapping** *(Entities: Private ingredient, global ingredient; Source: D-03)*
  - A private ingredient may optionally be mapped to a global ingredient.
- **R-22 — Global ingredient governance** *(Entities: Admin, user, ingredient; Source: D-22)*
  - Admins maintain global ingredients; users may add private ingredients.
- **R-05 — Global ingredient conversions** *(Entities: Global ingredient, private ingredient, conversion, shopping list; Source: D-05)*
  - Global ingredient conversions are admin-managed.
  - A private ingredient mapped to a global ingredient uses that global ingredient's conversions.
  - Available conversion information is shown during ingredient creation; shopping-list totals explain the conversions used.
- **R-07 — Global ingredient conversion target** *(Entities: Global ingredient, unit conversion; Source: D-07, D-26)*
  - A global ingredient conversion maps an alternate unit directly to that ingredient's primary unit.
  - Cross-group conversions are defined for a specific global ingredient, not by the unit catalog. See [Units](../units/prd.md#domain-rules).
- **R-21 — Ingredient package data** *(Entities: Ingredient; Source: D-21)*
  - Ingredients do not have package information, and users do not define package sizes.
- **R-35 — Unmapped private ingredient conversions** *(Entities: Private ingredient, unit conversion; Source: D-35)*
  - An unmapped private ingredient has no alternate-unit conversions.
- **R-36 — Ingredient primary unit** *(Entities: Ingredient, unit; Source: D-36)*
  - Every ingredient has a primary unit.
- **R-37 — Mapped private ingredient primary unit** *(Entities: Private ingredient, global ingredient, unit; Source: D-37)*
  - A private ingredient mapped to a global ingredient uses that global ingredient's primary unit.
- **R-38 — Ingredient archival and deletion** *(Entities: Ingredient, recipe; Source: Product decision)*
  - An ingredient referenced by any recipe ingredient entry cannot be permanently deleted; it must be archived instead.
  - Archived ingredients remain available to existing recipe references but cannot be added to new recipe ingredient entries.
  - Permanent deletion is allowed once no recipe ingredient entries reference the ingredient.

### Ingredient categories

- **R-33 — Ingredient classification categories** *(Entities: Ingredient, classification category, shopping-list category; Source: D-33)*
  - Ingredient classification categories and shopping-list categories are separate concepts and catalogs.
  - The global classification-category catalog is maintained by administrators.
  - Category names are required, are at most 100 characters, and are unique using case-insensitive comparison.
  - Soft-deleted categories become inactive; existing assignments remain valid, but inactive categories cannot be assigned to new ingredients. An inactive category can be restored and can be permanently deleted only when no Global or Private Ingredient uses it.

## User stories

### US-01 — Maintain the global ingredient catalog
As an administrator, I want to maintain shared ingredients so that users can select them from a common catalog.

**Acceptance criteria**
- **AC-01:** Given an administrator creates a global ingredient, when a user browses the catalog, then that ingredient is available as a shared catalog item.

**Related domain rules:** R-02, R-22

### US-02 — Create private ingredients
As a user, I want to create private ingredients so that I can track ingredients that are not in the shared catalog.

**Acceptance criteria**
- **AC-02:** Given a user creates a private ingredient, when the ingredient is saved, then it remains user-owned and may optionally be mapped to a global ingredient.
- **AC-29:** Given a private ingredient is not mapped to a global ingredient, when its available conversions are considered, then it has no alternate-unit conversions.
- **AC-30:** Given an ingredient is created or updated, when its unit is saved, then it has a primary unit; if it is a private ingredient mapped to a global ingredient, then it uses that global ingredient's primary unit.

**Related domain rules:** R-02, R-03, R-35, R-36, R-37

### US-03 — Map a private ingredient to a global ingredient
As a user, I want to map a private ingredient to a global ingredient so that it can use the shared ingredient's conversion information.

**Acceptance criteria**
- **AC-05:** Given a private ingredient is mapped to a global ingredient, when its conversion information is used, then the global ingredient's conversions are used; available conversion information is shown during ingredient creation.

**Related domain rules:** R-03, R-05, R-37

### US-04 — Categorize ingredients for shopping lists
As a user, I want global ingredients and private ingredients without preparation recipes to have a shopping-list category so that they can be included in shopping lists.

**Acceptance criteria**
- **AC-03:** Given a global ingredient is used for a shopping list, then it has an assigned category from the global shopping-list catalog; given a private ingredient has no preparation recipe, when it is used for a shopping list, then it has an assigned category from that catalog.

**Related domain rules:** R-04 (Shopping Lists), R-17 (Shopping Lists)

### US-06 — Keep ingredient classification separate from shopping-list categories
As a user, I want ingredient classification and shopping-list grouping to remain separate so that each serves its distinct purpose.

**Acceptance criteria**
- **AC-28:** Given an ingredient has classification categories and a shopping-list category, when it is classified and grouped on a shopping list, then the classification categories and shopping-list category remain separate and neither substitutes for the other.

**Related domain rules:** R-33

### US-07 — Archive or delete ingredients according to their recipe use
As a user, I want to remove unused ingredients and archive ingredients still used by recipes so that existing recipes remain valid.

**Acceptance criteria**
- **AC-32:** Given a global or private ingredient is referenced by a recipe ingredient entry, when it is removed from active use, then it is archived rather than permanently deleted; existing recipe references remain valid, and the archived ingredient cannot be added to new recipe ingredient entries. When no recipe ingredient entries reference the ingredient, it may be permanently deleted.

**Related domain rules:** R-38

### US-17 — Maintain global ingredient conversions
As an administrator, I want to maintain global ingredient conversions so that quantities can be normalized consistently for each ingredient.

**Acceptance criteria**
- **AC-07:** Given an administrator defines a conversion for a global ingredient, when the conversion is used, then it maps an alternate unit directly to that ingredient's primary unit; if the units belong to different groups, the conversion is specific to that ingredient.

**Related domain rules:** R-05, R-07, R-26 (Units)

### US-21 — Maintain global ingredient classification categories
As an administrator, I want to maintain global ingredient classification categories so that ingredients can be classified consistently.

**Acceptance criteria**
- **AC-48:** Given an administrator adds a classification category, when an ingredient is classified, then the new category is available for assignment and remains separate from shopping-list categories.
- **AC-49:** Given a category is renamed, when the change is saved, then its existing ingredient assignments remain attached to that category.
- **AC-50:** Given a category is soft-deleted, when any global or private ingredient already uses it, then those assignments remain attached, the category is shown as deprecated, and it cannot be used for a new assignment. An administrator can restore it, and can permanently delete it only while it is inactive and has no assignments.
- **AC-51:** Given a user is not an administrator, when they access the global classification catalog, then they cannot add, rename, or delete categories.
- **AC-52:** Given an administrator adds or edits a category, when the inline row is opened, then Save applies the change and Cancel leaves the catalog unchanged.
- **AC-53:** Given an administrator views the catalog, when they filter, sort, or page through categories, then the status filter supports All, Active, and Inactive; name filtering works; the name header toggles A–Z/Z–A; and bottom controls provide page sizes of 5, 10, and 20 with Previous/Next navigation.
- **AC-54:** Given an administrator adds or renames a category, when its name is empty, longer than 100 characters, or duplicates another category using case-insensitive comparison, then saving is rejected and the validation reason is shown.

**Related domain rules:** R-33

## UI and UX needs

- The Admin Panel shows the global ingredient-classification catalog in a table. A create form appears above the table; editing opens the selected row inline with Save and Cancel. Row actions use icons with accessible names.
- Admins can add, rename, soft-delete, restore, and permanently delete eligible categories. Soft-delete keeps existing ingredient assignments and marks the category inactive/deprecated. Permanent deletion requires an inactive category with no global or private ingredient assignments. Destructive actions use a shared, app-styled confirmation dialog, not a browser-native prompt.
- The table filters by All/Active/Inactive status and category name, sorts A–Z/Z–A through the name-column header and direction icon, and has bottom pagination with page sizes 5, 10, and 20 plus Previous/Next controls.
- Classification categories remain separate from shopping-list categories. New entries are available for ingredient classification.

## Impact on existing system
The current `Ingredient` model includes nutritional values, a base unit, an optional shopping-list category, package information, ingredient-level unit conversions, classification categories, and recipe links. The target introduces global and private catalog ownership, optional private-to-global mapping, global ingredient conversions, and a required shopping-list category for every Global Ingredient and every Private Ingredient without a preparation recipe. Only Private Ingredients may use an owner-matched Recipe as a preparation recipe. Ingredient classification categories remain distinct from shopping-list categories. Package information and ingredient-level nutrition are removed; each ingredient has a primary unit, and a mapped private ingredient uses its global ingredient's primary unit and conversions. Ingredients referenced by recipes are archived rather than permanently deleted, preserving existing recipe references while preventing new references. See [Shopping Lists](../shopping-lists/prd.md#domain-rules) for shopping-list categories and [Recipes](../recipes/prd.md) for recipe-owned nutrition.

## Documentation targets
- Update the Ingredients sections in `Documentation/MVP/Domain.md`.

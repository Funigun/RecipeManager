# MVP Domain

## Table of Contents

- [Unit](#unit)
- [Aggregates](#aggregates)
  - [Global Ingredient](#global-ingredient-aggregate)
  - [Private Ingredient](#private-ingredient-aggregate)
  - [Ingredient Classification Category](#ingredient-classification-category)
  - [Shopping-List Category](#shopping-list-category)
  - [Recipe](#recipe-aggregate)
  - [Dishes](#dishes-aggregate)
  - [Recipe Category](#recipe-category)
  - [Cookbook](#cookbook-aggregate)
  - [Meal Plan](#meal-plan-aggregate)
  - [Meal Category](#meal-category-aggregate)
- [Shopping-list derivation](#shopping-list-derivation)
- [Identity domain](#identity-domain)
- [Cross-aggregate references](#cross-aggregate-references)
- [Open questions](#open-questions)

## Unit

### Purpose

A globally available, admin-maintained measurement unit.

### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the unit | Yes | Unique |
| `Name` | Singular display name | Yes | Unique; maximum 50 characters |
| `ShortName` | Optional abbreviated name | No | Unique when present; maximum 25 characters |
| `PluralName` | Plural display name | Yes | Maximum 55 characters |
| `PluralShortName` | Optional plural abbreviation | No | Maximum 30 characters |
| `Group` | Unit's group | Yes | Classification: `Weight`, `Volume`, or `Quantity`; not a separate entity |
| `IsReferenceUnit` | Indicates that this is the reference unit for its group | Yes | Boolean |
| `ConversionFactor` | Number of reference-unit amounts represented by one amount of this unit | Yes | Decimal; greater than 0; maximum 2 decimal places |

### Relationships

- Each Unit has exactly one group classification: `Weight`, `Volume`, or `Quantity`.
- Each group classification has zero or one reference Unit; the classification is not a separate entity.
- A cross-group conversion is specific to a global ingredient and maps an alternate unit to that ingredient's primary unit.

### Rules

- Units are global and maintained by admins.
- The Unit catalog does not define conversions between different groups.
- A within-group factor means `1 current unit = factor reference units`. To convert an amount to the reference Unit, multiply the amount by `ConversionFactor`; for example, `1 kg = 1000 g` when gram is the reference.
- A group may temporarily have no reference Unit.
- The reference Unit's `ConversionFactor` is always `1`.

## Aggregates

### Global Ingredient Aggregate

#### Global Ingredient (Aggregate Root)

##### Purpose

A shared catalog ingredient maintained by admins.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the ingredient | Yes | Unique |
| `Name` | Display name | Yes | Maximum 100 characters |
| `PrimaryUnit` | Unit used as the ingredient's primary unit | Yes | References one Unit |
| `Status` | Whether the ingredient is available for new use | Yes | `Active` or `Archived` |

##### Relationships

- Has zero or more ingredient classification categories.
- Has one shopping-list category.
- Contains zero or more Global Ingredient Conversions.
- May be referenced by recipe ingredient entries.

##### Rules

- Admins maintain the global ingredient catalog.
- It must have a shopping-list category from the global catalog maintained by admins.
- Ingredient classification categories and shopping-list categories are separate.
- Ingredient data has no package information or ingredient-level nutrition.
- If recipe ingredient entries reference it, it must be archived rather than deleted. Existing entries remain valid, archived ingredients cannot be added to new entries, and permanent deletion is allowed once no entries reference it.

#### Global Ingredient Conversion (Child Entity)

##### Purpose

A conversion from an alternate Unit to the owning Global Ingredient's primary Unit.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the conversion within its owning aggregate | Yes | Unique |
| `AlternateUnit` | Unit being converted from | Yes | References one Unit |
| `Ratio` | Amount ratio to the owning ingredient's primary unit | Yes | Numeric; precision not specified |

##### Relationships

- Belongs to one Global Ingredient.
- References one Unit for the alternate unit.

##### Rules

- Maps directly to its owning Global Ingredient's primary unit.

### Private Ingredient Aggregate

#### Private Ingredient (Aggregate Root)

##### Purpose

An ingredient owned by one user for their private catalog.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the ingredient | Yes | Unique |
| `Name` | Display name | Yes | Maximum 100 characters |
| `PrimaryUnit` | Unit used as the ingredient's primary unit | Yes | References one Unit |
| `MappedGlobalIngredient` | Optional global ingredient this private ingredient uses | No | References one Global Ingredient aggregate |
| `Status` | Whether the ingredient is available for new use | Yes | `Active` or `Archived` |

##### Relationships

- References one owning User aggregate.
- May have zero or more ingredient classification categories.
- May have one shopping-list category.
- May be produced by one Recipe aggregate owned by the same User.
- May be referenced by Recipe Ingredient entities.

##### Rules

- A private ingredient may optionally map to a Global Ingredient aggregate.
- If mapped, it uses that global ingredient's primary unit and conversions. If unmapped, it has no alternate-unit conversions.
- If it has no preparation recipe, it must have a shopping-list category from the global catalog maintained by admins.
- Ingredient classification categories and shopping-list categories are separate.
- Ingredient data has no package information or ingredient-level nutrition.
- If recipe ingredient entries reference it, it must be archived rather than deleted. Existing entries remain valid, archived ingredients cannot be added to new entries, and permanent deletion is allowed once no entries reference it.

### Ingredient Classification Category

#### Ingredient Classification Category (Ingredient-Domain Catalog Entity)

##### Purpose

A category used to classify ingredients independently of their shopping-list grouping.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the category | Yes | Unique |
| `Name` | Category name | Yes | Required; maximum 100 characters; unique using case-insensitive comparison across active and inactive categories |
| `Status` | Whether the category is available for new classifications | Yes | `Active` or `Inactive` |

##### Relationships

- May classify multiple Global or Private Ingredients; each ingredient may reference multiple classification categories.

##### Rules

- Ingredient classification categories are maintained by admins.
- Ingredient-category management belongs to the Ingredients feature context; it is not a separate product domain.
- Soft-deleted categories become inactive; existing ingredient assignments remain valid, but inactive categories cannot be assigned to new ingredients.
- An inactive category can be restored. Permanent deletion is allowed only for an inactive category with no ingredient assignments.
- Classification categories and shopping-list categories are separate concepts.

### Shopping-List Category

#### Shopping-List Category (Catalog Entity)

##### Purpose

A global category used to group ingredients on shopping lists.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the category | Yes | Unique |
| `Name` | Category name | Yes | Maximum 100 characters; unique using case-insensitive comparison across active and inactive categories |
| `Position` | Admin-defined default display order | Yes | Unique non-negative integer across active and inactive categories |
| `Status` | Whether the category is available for new assignments | Yes | `Active` or `Inactive` |

##### Relationships

- May be assigned to multiple Global or Private Ingredients.
- Has an admin-defined display position.

##### Rules

- Shopping-list categories are maintained by admins; users cannot create custom categories.
- Every Global Ingredient and every Private Ingredient without a preparation recipe must have a shopping-list category.
- Admin-defined position is the default category order.
- Administrators can create, reorder, soft-delete, restore, and permanently delete categories.
- Soft deletion is allowed even while Global or Private Ingredients reference the category. It changes the category to `Inactive`, excludes it from new assignment choices, and moves it to the end of the inactive group while all positions remain unique.
- Inactive categories remain valid for existing ingredient assignments and shopping-list grouping.
- Restore changes an inactive category to `Active` and places it at the end of the active group. It does not remove or change existing assignments.
- Permanent deletion is allowed only when no Global or Private Ingredient references the category.
- Active categories appear before inactive categories in the admin catalog's default position order.
- The admin catalog supports All, Active, and Inactive filters. Regular-user category selection returns active categories only.
- Shopping-list categories are distinct from ingredient classification categories.
- The "Dishes" category used for planned Dishes without a selected Recipe (see [Shopping-list derivation](#shopping-list-derivation)) is a fixed, code-defined constant, not a catalog row admins create or edit. It is not listed or manageable on the admin shopping-list category UI.

#### Shopping-List View Ordering

##### Purpose

Non-persisted presentation choice for ordering categories in the current generated list.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Mode` | Current category ordering choice | Yes | `Default`, `Alphabetical`, or `ItemCount` |

##### Relationships

- Applies to a generated shopping-list view.

##### Rules

- Default uses admin-defined category positions.
- Alphabetical sorts category names.
- ItemCount sorts categories by the number of shopping-list items in each category.
- The selected mode is not persisted.

### Recipe Aggregate

#### Recipe (Aggregate Root)

##### Purpose

A user-owned recipe with instructions and ingredient amounts, a stated serving yield, and a total output amount.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the recipe | Yes | Unique |
| `Title` | Recipe name | Yes | Maximum 100 characters |
| `Description` | Additional recipe description | No | Maximum 500 characters |
| `ImageUrl` | Recipe image location | No | Maximum 2,000 characters |
| `VideoUrl` | Recipe video location | No | Maximum 2,000 characters |
| `Difficulty` | Recipe difficulty | Yes | `Easy`, `Medium`, `Advanced`, or `Expert` |
| `NumberOfServings` | Serving yield of the recipe | Yes | 1-255 |
| `OutputAmount` | Total physical amount produced, with its Unit | Yes | Amount is greater than 0 |
| `Nutrition` | Nutritional values for a stated amount and Unit | Yes | See Recipe Nutrition |

##### Relationships

- Owned by one User aggregate.
- Contains zero or more Recipe Ingredient entities and Recipe Sections.
- References Recipe Category aggregates.
- A Recipe Section contains ordered Recipe Steps.
- May be referenced as the preparation recipe by a Private Ingredient owned by the same User.
- May be associated with at most one Dish as one of that Dish's alternative preparations.

##### Rules

- Saved ingredient amounts make the recipe's stated number of servings.
- `OutputAmount` is the physical amount produced by the saved ingredients for all `NumberOfServings`; one serving therefore represents `OutputAmount / NumberOfServings`.
- Recipe nutrition is mandatory and complete.
- Preparation-recipe quantities scale by required ingredient amount divided by the preparation recipe's output amount.
- When a Recipe is associated with a Private Ingredient as its preparation recipe, `OutputAmount.Unit` must be convertible to the ingredient's primary unit.
- Recipe visibility, sharing, permissions, and independent copies are not part of this model.

#### Recipe Ingredient (Child Entity)

##### Purpose

An ingredient line in a recipe.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the recipe ingredient entry | Yes | Unique |
| `Ingredient` | Global or private ingredient used | Yes | References one ingredient |
| `Unit` | Unit used for the amount | Yes | References one Unit |
| `Amount` | Quantity of the ingredient | Yes | Numeric; greater than 0 |

##### Relationships

- Belongs to one Recipe aggregate.
- References one Global Ingredient or one Private Ingredient aggregate and one Unit.

##### Rules

- Archived ingredients remain valid in existing recipe entries but cannot be added to new entries.
- A Recipe has at least one ingredient entry.
- Ingredient entries are unique by Ingredient.
- A Recipe that prepares an Ingredient cannot also include that Ingredient in its own ingredient entries.

#### Recipe Section (Value Object)

##### Purpose

A typed group of steps within a Recipe.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Type` | Section kind | Yes | `PreCooking`, `IngredientsPreparation`, `Cooking`, or `Serving` |

##### Relationships

- Owned by one Recipe aggregate.
- Contains zero or more Recipe Steps.

##### Rules

- Steps in a section have unique consecutive order starting from 1, and each section has at least one step.
- Section types are unique within a Recipe.
- A Recipe must contain at least the `IngredientsPreparation` and `Cooking` sections.

#### Recipe Step (Value Object)

##### Purpose

An ordered instruction within a Recipe Section.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Order` | Position of the step within its section | Yes | Integer |
| `Description` | Instruction text | Yes | Maximum 1,000 characters |
| `ImageUrl` | Optional image for the step | No | Maximum 2,000 characters |

##### Relationships

- Owned by one Recipe Section value object.

##### Rules

#### Recipe Nutrition (Value Object)

##### Purpose

Nutritional values owned by a Recipe.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Calories` | Energy value | Yes | Integer |
| `Carbohydrates` | Carbohydrate value | Yes | Numeric |
| `Fats` | Fat value | Yes | Numeric |
| `Proteins` | Protein value | Yes | Numeric |
| `BasisAmount` | Amount for which the values are given | Yes | Greater than 0 |
| `BasisUnit` | Unit for the basis amount | Yes | References one Unit |

##### Relationships

- Owned by one Recipe aggregate.

##### Rules

- Nutritional values belong to Recipes, not Ingredients.
- Calories and macronutrient values are non-negative.
- Recipe nutrition is complete and mandatory. Its basis amount and unit are used to calculate the nutrition for one planned serving.
- The nutrition basis unit must be convertible to `OutputAmount.Unit`. One-serving nutrition is calculated from the complete Recipe nutrition in proportion to `OutputAmount / NumberOfServings` relative to the converted basis amount.

### Dishes Aggregate

#### Dish (Aggregate Root)

##### Purpose

A user-owned item that can be planned independently of a Recipe, with optional alternative preparation Recipes.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the Dish | Yes | Unique |
| `Name` | Display name of the Dish | Yes | Maximum 250 characters |
| `ImageUrl` | Image for the Dish | Yes | Valid URL; maximum 2,000 characters |
| `Nutrition` | Nutritional values for one serving | Conditional | Optional when the Dish has associated Recipes; required and complete for a standalone Dish |

##### Relationships

- Owned by one User aggregate.
- May have zero or more associated Recipe aggregates; associated Recipes are alternative preparations, not components combined into the Dish.
- May have per-serving nutritional values; complete values are required when the Dish has no associated Recipes.
- May be referenced by Meal-Plan Entries.

##### Rules

- Dish nutrition describes one serving.
- A Dish with no associated Recipes must have nutrition values for calories, protein, fat, and carbohydrates.
- A Meal-Plan Entry for a Dish contributes one serving.
- When a planned Dish has associated Recipes, the user must select exactly one Recipe being prepared, and that Recipe's nutrition is used for the day's calculation. When it has no associated Recipes, the Dish's nutrition is used.
- If nutrition is unavailable because planned data is incomplete or invalid, mark daily nutrition totals incomplete rather than treating missing values as zero. A valid planned Recipe is required to have complete nutrition, so this is an error/defensive state rather than normal Recipe behavior.

#### Dish Nutrition (Value Object)

##### Purpose

The nutritional values for one serving of a Dish.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Calories` | Energy value | Yes | Integer |
| `Carbohydrates` | Carbohydrate value | Yes | Numeric |
| `Fats` | Fat value | Yes | Numeric |
| `Proteins` | Protein value | Yes | Numeric |

##### Relationships

- Owned by one Dish aggregate.

### Recipe Category

#### Recipe Category (Recipe-Domain Catalog Entity)

##### Purpose

A category used to classify recipes.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the category | Yes | Unique |
| `Name` | Category name | Yes | Required; maximum 100 characters; unique using case-insensitive comparison across all types and statuses |
| `Type` | Category classification | Yes | `Events`, `Cuisine`, `Course`, `MealType`, or `CookingMethod` |
| `Status` | Whether the category is available for new recipe classifications | Yes | `Active` or `Inactive` |

##### Relationships

- May classify multiple Recipe aggregates; each Recipe may reference multiple Recipe Category aggregates.

##### Rules

- Recipe categories are maintained by admins.
- Recipe-category management belongs to the Recipes feature context; it is not a separate product domain.
- Inactive categories remain attached to existing Recipes but are not available for new classifications.
- Admins can create, rename, soft-delete, restore, and permanently delete categories. Permanent deletion is allowed only for an inactive category with no Recipe assignments.

### Cookbook Aggregate

#### Cookbook (Aggregate Root)

##### Purpose

A user's collection of recipes organized into categories.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the cookbook | Yes | Unique |
| `Title` | Cookbook name | Yes | Maximum 100 characters |
| `Description` | Cookbook description | Yes | Maximum 1,000 characters |
| `CoverImageUrl` | Optional cookbook cover image | No | Maximum length not specified |

##### Relationships

- Owned by one User aggregate.
- Contains zero or more Cookbook Category entities.

##### Rules
- Cookbook Category nesting has a maximum depth of 5 levels, including the root-level category.

#### Cookbook Category (Child Entity)

##### Purpose

A named group of recipes within a Cookbook, optionally nested under another category.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the category | Yes | Unique |
| `Name` | Category name | Yes | Maximum 100 characters |
| `ParentCategory` | Optional parent category | No | References one Cookbook Category |

##### Relationships

- Belongs to one Cookbook aggregate.
- May contain subcategories and Recipes.

##### Rules

### Meal Plan Aggregate

#### Meal Plan (Aggregate Root)

##### Purpose

A user's plan for one calendar day.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the meal plan | Yes | Unique |
| `Date` | Calendar day of the plan | Yes | Date only; no time or timezone |

##### Relationships

- Owned by one User aggregate.
- Contains zero or more Meal-Plan Entries.

##### Rules

- Each user has exactly one Meal Plan per calendar date.

#### Meal-Plan Entry (Child Entity)

##### Purpose

One assignment of a Dish to a meal category in a Meal Plan, optionally identifying the preparation Recipe being used.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the entry | Yes | Unique |
| `Dish` | Assigned Dish | Yes | References one Dish |
| `Recipe` | Preparation Recipe being used | Conditional | Required when the Dish has associated Recipes; references one of them |
| `MealCategory` | Category for the assignment | Yes | References one Meal Category |

##### Relationships

- Belongs to one Meal Plan aggregate.

##### Rules

- Each entry represents one serving of its Dish.
- Multiple entries in one Meal Plan may use the same Meal Category.
- When the Dish has associated Recipes, the entry identifies the Recipe being prepared; the selected Recipe's nutrition is used for the day's calculation.
- When the Dish has no associated Recipes, the Dish's nutrition is used for the day's calculation.

### Meal Category Aggregate

#### Meal Category (Aggregate Root)

##### Purpose

A shared category for meal-plan entries, such as breakfast, lunch, dinner, or snack.

##### Fields

| Field | Meaning | Required | Constraints |
|---|---|---:|---|
| `Id` | Stable identity of the category | Yes | Unique |
| `Name` | Category name | Yes | Trimmed; maximum 100 characters; case-insensitively unique across active and soft-deleted categories |
| `Status` | Whether the category is available for new meal-plan entries | Yes | `Active` or `SoftDeleted` |

##### Relationships

- May be used by multiple Meal-Plan Entries.

##### Rules

- Meal Categories form the global catalog maintained by admins (R-15, R-25).
- An admin may soft-delete any Meal Category. Soft-deleted categories remain valid in existing Meal-Plan Entries but cannot be selected for new entries.
- An admin may restore a soft-deleted Meal Category and make it selectable again.
- A Meal Category may be hard-deleted only when no Meal-Plan Entries reference it (R-53).

## Shopping-list derivation

A shopping list is a derived result generated on demand; it is not a persisted aggregate.

- A planned Dish with a selected Recipe contributes that Recipe's ingredients, scaled by planned servings divided by the Recipe's saved serving count. Each Dish entry represents one serving.
- If no Recipe is selected for a planned Dish, list the Dish under a dedicated "Dishes" category. This category is a fixed, code-defined constant rather than an admin-managed catalog entry, and it is not shown on the admin shopping-list category UI.
- A list generated from directly selected Recipes uses their saved ingredient amounts without scaling.
- A Private Ingredient with a preparation recipe is expanded into that recipe's ingredients. The amounts scale by the required prepared-ingredient amount divided by the preparation recipe's total output amount; expansion may continue through nested preparation recipes.
- When an applicable conversion is available, amounts normalize to the global ingredient's primary unit and the result includes information about the conversions used.
- When no applicable conversion is available, the original amount and unit are retained, the amount is marked unconverted, and it is not combined with amounts in other units.

## Identity domain

The identity account model and its email/password lifecycle are defined by the approved identity-management PRD under `Documentation/ProductBacklog/users-domain/identity-management/`. This document references `User` as the owner of private ingredients, recipes, Dishes, cookbooks, and meal plans.

## Cross-aggregate references

Aggregate members reference other aggregate roots by identity; they do not contain those aggregates.

- Global and Private Ingredients reference Units, ingredient classification categories, and shopping-list categories. Private Ingredients may also reference a Global Ingredient and an owner-matched Recipe as a preparation recipe. Global Ingredients do not reference Recipes.
- Shopping-list categories have admin-defined display positions and support non-persisted user view ordering. The "Dishes" category is a code-defined constant outside the managed catalog.
- Recipe Ingredients reference a Global or Private Ingredient and a Unit. Recipes reference their owner and Recipe Categories.
- Cookbook Categories reference Recipes.
- Dishes reference their owner and may reference zero or more alternative Recipes. Each associated Recipe belongs to at most one Dish. A Dish has a required name and image URL.
- Meal Plans reference their owner; Meal-Plan Entries reference a Dish, exactly one selected Recipe when that Dish has associated Recipes, and a Meal Category.
- User and Unit group classifications are references rather than aggregates defined in this document. The catalog-entity boundaries for ingredient classification and shopping-list categories are not further specified.

## Open questions

- No additional domain questions are currently recorded in this document.

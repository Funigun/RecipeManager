# MVP Specification

## Table of Contents

- [Product purpose](#product-purpose)
- [MVP scope](#mvp-scope)
- [Users and roles](#users-and-roles)
- [Core workflows](#core-workflows)
- [Feature requirements](#feature-requirements)
- [Additional rules and constraints](#additional-rules-and-constraints)
- [Out of scope](#out-of-scope)
- [Open questions](#open-questions)

## Product purpose

Help users organize their ingredients and recipes, collect recipes into cookbooks, plan meals, and create shopping lists.

## MVP scope

The MVP includes the following capabilities:

- **Accounts**
  - Retain registration and the existing Regular/Admin roles.
  - Let account holders change their sign-in email after verifying the new address, recover access with a new password, and change their password.
  - Limit self-service operations to the account holder's own account.
  - Support account security emails through shared email infrastructure. The infrastructure is a separate requirement from registration, password recovery, and email-change features.
- **Ingredients and shared catalogs**
  - Let admins maintain global ingredients, units, unit conversions, ingredient conversions, ingredient and recipe categories, shopping-list categories, and meal categories.
  - Let users manage private ingredients, optionally map them to global ingredients, and choose shopping-list category ordering for the current view.
  - Require a primary unit for every ingredient; keep classification categories separate from shopping-list categories.
  - Archive ingredients referenced by recipes rather than deleting them.
- **Recipes**
  - Let users manage recipes, including ingredient amounts, serving counts, nutrition, sections, and steps.
  - Retain existing cookbook behavior; this MVP defines no cookbook changes.
- **Dishes**
  - Let users create and manage their own Dishes, each with a required name of at most 250 characters and a valid image URL of at most 2,000 characters.
  - Allow zero or more alternative preparation Recipes. When a Dish has associated Recipes, require the user to select exactly one when planning it.
  - Each Recipe belongs to at most one Dish; Dishes do not share Recipes as alternative preparations.
  - Dish nutrition is optional when Recipes are associated; standalone Dishes require complete per-serving nutrition for calories, protein, fat, and carbohydrates.
- **Meal planning**
  - Let users maintain one plan per calendar day and assign Dishes to global meal categories.
  - Allow multiple Dishes in the same category; each assignment represents one serving.
  - When a Dish has associated Recipes, require the user to select exactly one Recipe being prepared and use its nutrition for the day's calculation. Use a standalone Dish's nutrition when it has no associated Recipes.
- **Shopping lists**
  - Generate lists on demand from a meal plan or directly selected recipes.
  - Use saved recipe amounts for direct selections.
  - For a planned Dish with a selected Recipe, use that Recipe's ingredients and scale quantities by planned servings divided by the Recipe's saved serving count.
  - If no Recipe is selected, list the Dish under the dedicated "Dishes" category, a fixed, code-defined constant that is not shown or manageable on the admin shopping-list category UI.
  - Expand preparation ingredients into their component ingredients.
  - Normalize amounts when conversions are available; otherwise retain original units and do not combine amounts across units.
  - Include information about conversions used and do not persist lists.
- **Data transition**
  - Start the redesigned domain with a clean database.
  - Allow obsolete test data to be discarded without migration or manual recreation.

Friend management, recipe visibility, sharing permissions, and copying recipes between users are not part of this MVP.

## Users and roles

| Role | Capabilities | Restrictions |
|---|---|---|
| Regular user | Manage private ingredients, recipes, Dishes, cookbooks, and meal plans; generate shopping lists; use global catalogs; optionally map private ingredients to global ingredients; order shopping-list categories for themselves; manage their own sign-in email and password and recover their account. | Cannot create or maintain global catalogs or manage another user's account, recipes, Dishes, or permissions. |
| Admin | All regular-user capabilities; create and maintain global ingredients, units and conversions, ingredient and recipe categories, shopping-list categories, and meal categories. | Cannot manage other users' accounts, roles, or permissions through this MVP. |

## Core workflows

1. **Manage an account**
   - A user registers and signs in.
   - A user who cannot sign in can request recovery from the shared authentication dialog by entering their email address.
   - If an account can be recovered, the user receives a time-limited link that opens a dedicated reset-password form.
   - After a successful reset, the new password works for subsequent sign-in.
   - The user can change their password while signed in.
   - The user can request a sign-in email change; the current address remains active until the replacement is verified, then the new address becomes active.
2. **Build a personal recipe collection**
   - A user selects shared or private ingredients.
   - The user creates recipes with ingredient amounts and preparation steps.
   - The user organizes recipes in cookbooks.
3. **Manage Dishes**
   - A user creates and manages their own Dishes.
   - A Dish may have zero or more associated Recipes as alternative preparations.
4. **Maintain shared catalogs**
   - An admin manages global ingredients, measurement units and conversions, ingredient and recipe categories, shopping-list categories, and meal categories.
   - Users select from the shared catalogs.
5. **Plan meals and shop**
   - A user assigns Dishes to meal categories on a calendar day and must select exactly one preparation Recipe when one or more are associated.
   - The user generates a shopping list from the plan, using the selected Recipe's ingredients or listing the Dish under the dedicated "Dishes" category.
6. **Generate a list from recipes**
   - A user selects recipes directly.
   - The user generates a shopping list using the recipes' saved ingredient amounts.

## Feature requirements

- **Accounts**
  - Preserve registration and sign-in.
  - Let account holders change their own password; the new password must work for subsequent sign-in.
  - Let a visitor request password recovery by email from the shared authentication dialog. The request response must not reveal whether an account exists for the submitted address.
  - Send a time-limited, single-use recovery link to the account email when the address belongs to a recoverable account.
  - The recovery link opens a dedicated set-password form; after successful completion, the new password works for subsequent sign-in and the recovery link cannot be reused.
  - Keep the current sign-in email active until the account holder verifies the replacement; only then make the new address active.
- **Email infrastructure**
  - Provide one shared mechanism for requesting and delivering account-related emails.
  - Email delivery must be reliable and asynchronous from the user's account action; transient provider failures must be retried and permanent failures must be observable.
  - Registration, password recovery, and email change own their event-specific message purpose, recipient, template, variables, and user-visible outcome.
  - Concrete identity features do not prescribe the queue, worker, storage, provider, or retry implementation.
  - Email templates are code-owned for the initial implementation. Admin template management and user-editable template content are out of scope.
- **Ingredient catalogs**
  - Support admin-maintained global ingredients and user-owned private ingredients.
  - Allow a private ingredient to map to a global ingredient; mapped private ingredients use the global ingredient's primary unit and conversions.
  - Show the mapped global ingredient's available conversion information during private-ingredient creation.
  - Retain the admin-managed ingredient and recipe category catalogs.
- **Ingredient organization**
  - Keep ingredient classification and shopping-list grouping as distinct concepts.
  - Require every Global Ingredient to have a shopping-list category; a Private Ingredient requires one when it has no preparation recipe.
  - Allow only a Private Ingredient to use its owner's Recipe as a preparation recipe.
  - Admins create, reorder, soft-delete, restore, and permanently delete shopping-list categories. Names are unique case-insensitively across active and inactive records. Positions are unique across both states, with active categories before inactive categories.
  - Soft-deleted categories remain valid for existing assignments and shopping-list grouping but cannot be selected for new assignments. Permanent deletion is allowed only when no Global or Private Ingredient references the category.
  - The admin catalog supports All, Active, and Inactive filters. Users may choose default, alphabetical, or item-count ordering for the current generated shopping-list view; the choice is not persisted.
- **Units and conversions**
  - Provide global units maintained by admins.
  - Support within-group unit conversions and ingredient-specific conversions from alternate units to a global ingredient's primary unit.
  - A factor defines how many reference-unit amounts equal one current-unit amount; converting to the reference multiplies by the factor. The reference unit's factor is exactly `1`.
- **Recipes and cookbooks**
  - Let users manage recipes, including ingredient amounts, serving count, nutrition, sections, and steps.
  - Require a total physical output amount and complete nutrition for every Recipe. The output covers all saved servings.
  - Let users organize recipes using existing cookbook functionality.
- **Dishes**
  - Let users create and manage their own Dishes, each with a required name of at most 250 characters and a valid image URL of at most 2,000 characters, optionally associating alternative Recipes.
  - Require standalone Dish nutrition values for calories, protein, fat, and carbohydrates, expressed per serving.
- **Meal planning**
  - Let users create a date-only plan for each calendar day and assign Dishes to global meal categories.
  - Allow multiple Dishes in the same category; each entry represents one serving.
  - For a Dish with associated Recipes, let the user select the Recipe being prepared and use that Recipe's nutrition in the day's calculation. For a Dish without Recipes, use the Dish's nutrition.
  - If nutrition is unavailable because planned data is incomplete or invalid, mark the daily nutrition total incomplete rather than treating missing values as zero. Valid Recipes and standalone Dishes require complete nutrition.
- **Shopping lists**
  - Generate lists on demand from meal plans or directly selected recipes.
  - Use saved quantities for directly selected Recipes.
  - For a planned Dish with a selected Recipe, use that Recipe's ingredients and scale quantities by planned servings divided by the Recipe's saved serving count.
  - If no Recipe is selected, list the Dish under the dedicated "Dishes" category, a fixed, code-defined constant that is not shown or manageable on the admin shopping-list category UI.
  - Expand Private Ingredients with preparation recipes according to their required output amount.
- **Shopping-list quantities**
  - Normalize amounts when an applicable conversion is available.
  - Otherwise preserve the original unit, mark the amount unconverted, and do not combine it with amounts in other units.
  - Include information about conversions used.
- Each planned Dish entry represents one serving; selected Recipe ingredients are scaled by planned servings divided by the Recipe's saved serving count.

## Additional rules and constraints

- An unmapped private ingredient has no alternate-unit conversions.
- Each unit group has at most one reference unit with factor `1`; a group may temporarily have no reference unit. For other units, `current amount × factor = reference amount`; for example, kilogram has factor `1000` when gram is the reference. Conversions between unit groups are ingredient-specific, not part of the global unit catalog.
- An ingredient referenced by a recipe remains available to existing recipes when archived and cannot be added to new recipes. It may be permanently deleted once no recipe references it.
- A plan date has no time or timezone, and each Dish entry has exactly one meal category.
- Meal-category names are required, trimmed before validation and storage, case-insensitively unique across active and soft-deleted categories, and limited to 100 characters. Admins may soft-delete any category; existing plan entries retain it, but new entries cannot select it until an admin restores it. A category may be hard-deleted only when no plan entry references it.
- Private-ingredient preparation quantities scale by the required prepared-ingredient amount divided by the preparation recipe's total output amount.
- Cookbook categories may nest to a maximum depth of 5 levels, including the root-level category.
- Ingredients have no package information.
- Meal plans are refactored to use Dishes without preserving or transitioning existing recipe-based meal-plan behavior.

## Out of scope

- Friend management, recipe visibility levels (private, public, or friends-only), recipe sharing permissions, and copying recipes between users.
- Admin tools for managing user accounts, roles, or permissions; account closure and personal-data deletion.
- User-defined units and custom shopping-list or meal-category catalogs.
- Admin management of email templates and user-editable email content.
- Persisting shopping lists or specifying the detailed presentation of conversion information.
- Migrating or manually recreating obsolete test data for the domain redesign.
- Detailed UI requirements are outside the scope of this product specification; see the separate [UI specification](UI-Specification.md).

## Open questions

- What exact verification and password-recovery token lifetimes, retry limits, retention period, email provider, and detailed security controls are required?
- What performance, availability, hosting, or data-retention targets apply? None are specified in the source PRDs.

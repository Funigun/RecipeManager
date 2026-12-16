---
status: approved
topic: Domain redesign — Recipes
source: decisions.md
---
# Recipes

## Summary
Keep recipe serving counts and nutrition on recipes. Recipe visibility, sharing, permissions, and independent copies remain deferred.

## Users and permissions
See the shared roles and permissions in the [domain redesign overview](../overview.md#users-and-permissions).

## Domain rules

### Recipe scope and ownership

- **R-13 — Recipe visibility** *(Entities: Recipe; Source: D-13)*
  - Recipe visibility is deferred; visibility levels are not part of this redesign's target.
- **R-14 — Recipe sharing and copies** *(Entities: Recipe; Source: D-14)*
  - Recipe sharing, friend permissions, and independent recipe copies are deferred and are not part of this redesign's target.
- **R-27 — Recipe serving count** *(Entities: Recipe, meal-plan entry, shopping list; Source: D-27)*
  - A recipe's saved ingredient amounts make its stated number of servings.
  - Every Recipe requires a total physical output amount for all saved servings.
  - One serving represents the total output amount divided by the saved serving count.
  - Plan-based quantities scale by planned servings divided by the recipe's saved serving count. See [Shopping lists](../shopping-lists/prd.md#user-stories).
  - If the Recipe prepares an Ingredient, its output unit must be convertible to that Ingredient's primary unit.
- **R-34 — Nutrition ownership** *(Entities: Ingredient, recipe, nutrition; Source: D-34)*
  - Complete nutrition belongs to and is mandatory for every Recipe; ingredients do not have ingredient-level nutrition.
  - Nutrition is stated for an explicit basis amount and unit that must be convertible to the Recipe output unit.
  - Nutrition for one serving is proportional to `OutputAmount / NumberOfServings` relative to the converted nutrition basis amount.

### Retained existing Recipe behavior

These rules document the existing Recipe implementation and remain in force unless a later approved decision changes them:

- **R-49 — Recipe identity and media** *(Source: Current implementation)*
  - Title is required and has a maximum of 100 characters.
  - Description is optional in the domain and has a maximum of 500 characters.
  - Main image and video URLs are optional and have a maximum of 2,000 characters each.
  - Difficulty is one of `Easy`, `Medium`, `Advanced`, or `Expert`.
- **R-50 — Recipe ownership, ingredients, and categories** *(Source: Current implementation)*
  - A Recipe is user-owned.
  - It contains at least one ingredient entry.
  - Ingredient entries have a referenced Ingredient, Unit, and positive amount, and duplicate Ingredients are not allowed.
  - A preparation Recipe cannot contain the Ingredient it prepares.
  - Recipe categories are optional, must exist, and cannot be duplicated on a Recipe. Only active categories are available for new classifications; inactive categories remain attached to existing Recipes.
  - Recipe categories are a global admin-maintained catalog. Names are required, at most 100 characters, and unique case-insensitively across all category types and statuses. Admins can create, rename, soft-delete, restore, and permanently delete categories; permanent deletion requires an inactive category with no Recipe assignments.
- **R-51 — Recipe sections and steps** *(Source: Current implementation)*
  - Section types are `PreCooking`, `IngredientsPreparation`, `Cooking`, and `Serving`; section types cannot repeat within a Recipe.
  - A Recipe requires at least `IngredientsPreparation` and `Cooking` sections.
  - Every included section has at least one step.
  - Step orders are unique and consecutive from 1 within a section.
  - Step description is required and has a maximum of 1,000 characters; step image URL is optional and has a maximum of 2,000 characters.
- **R-52 — Recipe nutrition input** *(Source: Current implementation plus approved MVP direction)*
  - Calories, carbohydrates, fats, and proteins are complete and non-negative.
  - The nutrition basis amount must be greater than 0 and references an existing Unit.
  - Existing implementation divides stored Recipe nutrition by serving count; the MVP direction is to calculate one-serving nutrition from `OutputAmount / NumberOfServings` and the converted nutrition basis amount.

## Product constraints (not user stories)
- **AC-13 (deferred):** This redesign does not add recipe visibility levels.
- **AC-14 (deferred):** This redesign does not add friend sharing or sharing-permission behavior.
- **AC-15 (deferred):** This redesign does not add an independent-copy capability for another user's recipe.
- **AC-31:** Complete nutrition belongs to every Recipe, is stated for an explicit basis amount and unit, and is not stored on ingredients.
- **AC-42:** Every Recipe has a physical output amount for all saved servings; one serving represents the total output divided by the serving count. A preparation Recipe's output unit is convertible to the prepared Ingredient's primary unit.
- **AC-43:** Existing Recipe field, ingredient, category, section, and step constraints continue to apply while the MVP output/nutrition behavior is implemented.

**Related domain rules:** R-13, R-14, R-27, R-34, R-49, R-50, R-51, R-52

## Impact on existing system
The current `Recipe` model already includes the retained identity/media fields, difficulty, serving count, ingredient entries, nutrition, recipe categories, sections, steps, and an optional Ingredient prepared by the Recipe. The redesign preserves these structures and their current constraints while making total output and complete nutrition explicit for serving calculations. Recipe visibility, sharing, permissions, and copies remain deferred.

## Documentation targets
- Update the Recipe sections in `Documentation/MVP/Domain.md`.
- Create or update `Documentation/ADR` records for significant recipe-domain choices after deferred and open questions are resolved.

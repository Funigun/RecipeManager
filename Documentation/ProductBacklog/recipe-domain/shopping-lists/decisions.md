---
status: approved
topic: Domain redesign — Shopping lists
---
# Shopping-List Decisions

## Decisions

### Shopping-list categories

- <u>D-04 — Shopping-list categories (User)</u>

  **Decision:** Use a global shopping-list category catalog. Every Global Ingredient must have an assigned category; a Private Ingredient without a preparation recipe must also have one. Admins define the default category positions. Users cannot create custom categories, but may order the current generated view by admin default, alphabetically, or by the number of items in each category. This view choice is not persisted.

  **Reason:** This gives users a consistent admin-managed category set and flexible view presentation without adding user-preference persistence.

- <u>D-25 — Global category catalog ownership (User)</u>

  **Decision:** Admins create and maintain the global shopping-list category catalog and its default display order.

  **Reason:** Central administration is consistent with the existing ownership of shared catalogs.

- <u>D-54 — Shopping-list category lifecycle and ordering (User)</u>

  **Decision:** Admins can create, reorder, soft-delete, restore, and permanently delete shopping-list categories. Soft deletion is allowed regardless of existing ingredient assignments; permanent deletion is allowed only when no Global or Private Ingredient is assigned to the category. Names are required, have at most 100 characters, and are unique using case-insensitive comparison across active and inactive records. Every category has a unique position across both active and inactive records. Active categories precede inactive categories by default. Soft deletion moves a category to the end of the inactive group. Restore makes it active at the end of the active group. Inactive categories remain valid for existing assignments and generated lists but cannot be selected for new assignments. The administrator catalog can filter All, Active, or Inactive categories.

  **Reason:** This preserves existing ingredient references while allowing administrators to retire categories, recover accidental removals, manage default ordering, and distinguish active catalog choices from historical assignments.

### Shopping-list generation

- <u>D-16 — Meal-plan shopping lists use the selected preparation (User)</u>

  **Decision:** For a planned Dish with a selected Recipe, use that Recipe's ingredients and scale quantities by planned servings divided by the Recipe's saved serving count. Each Dish entry represents one serving. If no Recipe is selected, list the Dish under the dedicated "Dishes" category. Admins cannot manage this category.

  **Reason:** Shopping lists reflect the chosen preparation while keeping Dishes without a selected Recipe visible.

- <u>D-17 — Prepared-ingredient shopping behavior (Recommended)</u>

  **Decision:** Expand Private Ingredients that have preparation recipes into their recipe ingredients. Global Ingredients and Private Ingredients without preparation recipes appear as shopping-list items and require a shopping-list category.

  **Reason:** This preserves the existing recursive shopping-list behavior and matches the category assignment rule.

- <u>D-18 — Plan-based shopping quantities (User)</u>

  **Decision:** Each Dish entry in a day represents one serving. For a Dish with a selected Recipe, plan-based shopping lists scale the Recipe's quantities to the total planned servings.

  **Reason:** This enables shopping totals to reflect planned servings.

- <u>D-19 — Direct recipe shopping quantities (User)</u>

  **Decision:** When generating a list by selecting a recipe directly, use its saved amounts without scaling.

  **Reason:** There is no plan serving count to scale to, and direct selection should preserve the recipe's saved quantities.

- <u>D-29 — Preparation-recipe expansion (User)</u>

  **Decision:** Scale a Private Ingredient's preparation recipe saved ingredient amounts by the required prepared-ingredient amount divided by the preparation recipe's total output amount. Serving count applies to meal portions, not this physical output conversion.

  **Reason:** Proportional scaling preserves quantities when only part of a prepared ingredient is needed.

- <u>D-20 — Shopping-list conversion explanation (User)</u>

  **Decision:** Include supporting information explaining how shopping-list totals were calculated using available conversions; defer the detailed presentation.

  **Reason:** This supports transparency while leaving presentation and persistence choices for later.

- <u>D-28 — Shopping-list persistence (User)</u>

  **Decision:** Shopping lists are derived on demand and are not persisted.

  **Reason:** This matches the current generator and avoids adding list ownership, lifecycle, history, and stale-data rules to the redesign.

- <u>D-32 — Missing ingredient-unit conversion (User)</u>

  **Decision:** Include an amount in its original unit, mark it as unconverted, and do not aggregate it with amounts in another unit when no conversion is available.

  **Reason:** This preserves quantities when conversion data is unavailable and follows the requirement to use available conversions.

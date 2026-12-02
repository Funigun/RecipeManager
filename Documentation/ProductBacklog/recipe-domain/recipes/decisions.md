---
status: approved
topic: Domain redesign — Recipes
---
# Recipe Decisions

## Decisions

### Recipes and product scope

- <u>D-13 — Recipe visibility (User)</u>

  **Decision:** Defer recipe visibility; recipes will not have visibility levels in the current target.

  **Reason:** The user later deferred recipe visibility, superseding the earlier approved scope.

- <u>D-14 — Recipe sharing and copies (User)</u>

  **Decision:** Defer friend sharing, permissions, and independent recipe copies; they are out of scope for this redesign.

  **Reason:** The user later deferred recipe sharing and copies, superseding the earlier approved scope.

- <u>D-27 — Recipe serving count (User)</u>

  **Decision:** A recipe's saved ingredient amounts and physical output amount make its stated number of servings. `OutputAmount` is required for every Recipe and describes the total output for all saved servings. Plan-based quantities scale by planned servings divided by the saved serving count; one serving represents `OutputAmount / NumberOfServings`. When the Recipe prepares an Ingredient, its output unit must be convertible to that Ingredient's primary unit.

  **Reason:** This defines the recipe yield and provides the denominator for plan-based shopping-list scaling and preparation-recipe expansion.

- <u>D-34 — Nutrition ownership (User)</u>

  **Decision:** Complete nutrition belongs to Recipes and is mandatory; remove ingredient-level nutrition. Recipe nutrition has an explicit basis amount and unit. The basis unit must be convertible to the Recipe output unit, and nutrition for one serving is proportional to `OutputAmount / NumberOfServings` relative to the converted basis amount.

  **Reason:** This matches the proposed domain shape, keeps nutrition attached to the preparation, and makes nutrition selection for planned Dishes deterministic.

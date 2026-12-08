# Meal-category code review

## Change requests

### Create category: validate the request without copying it — Addressed

- Validate `command.Request` directly; do not make a trimmed request copy.
- Pass the request name to `MealCategory.Create`, which trims it before storage.
- Keep validation aligned with the trimmed value: reject null/blank names, apply the 100-character limit after trimming, and check uniqueness case-insensitively after trimming.
- Cover blank and runtime-null names, padded duplicate names, and stored-name trimming in tests.

### Other category commands — No change requested

Reviewed `HardDeleteMealCategory`, `RestoreMealCategory`, and `SoftDeleteMealCategory`. They accept only a category ID and have no similar nullable string handling, request copy, or trim-before-validation cleanup.

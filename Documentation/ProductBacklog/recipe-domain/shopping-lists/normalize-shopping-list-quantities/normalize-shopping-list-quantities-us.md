---
status: ready
depends_on:
  - Documentation/ProductBacklog/recipe-domain/ingredients/create-private-ingredients/create-private-ingredients-us.md
  - Documentation/ProductBacklog/recipe-domain/ingredients/map-private-ingredient-to-global/map-private-ingredient-to-global-us.md
  - Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-conversions/maintain-global-ingredient-conversions-us.md
  - Documentation/ProductBacklog/recipe-domain/units/use-global-units/use-global-units-us.md
---
# Normalize shopping-list quantities when conversions are available

As a user, I want shopping-list quantities normalized when possible and explained so that I can understand the resulting totals.

## Inputs and selection modes
- Ingredient amounts may use different units.
- A private ingredient mapped to a global ingredient uses that global ingredient's primary unit and conversions. An unmapped private ingredient has no alternate-unit conversions.

## Calculation and aggregation rules
- When an applicable conversion is available, normalize amounts to the global ingredient's primary unit and combine them there. The unit group's reference unit is not necessarily the normalization target.
- Include supporting information explaining conversions used.

## Conversion and fallback behavior
- When no conversion to the applicable primary unit is available, retain the original amount and unit, mark it as unconverted, and do not combine it with an amount in another unit.
- Cross-group conversions are specific to a global ingredient.

## Acceptance criteria
- **AC-21:** Combined amounts for a global ingredient are normalized to its primary unit when conversions are available and include supporting information explaining the conversions used.
- **AC-27:** When an amount has no available conversion to the applicable primary unit, retain its original amount and unit, mark it as unconverted, and do not combine it with an amount in another unit.

## Traceability
- Acceptance criteria: AC-21, AC-27
- Domain rules: R-20, R-32; R-03, R-05, R-06, R-07, R-26, R-35, R-36, R-37 (Ingredients and Units contexts)

## Open questions
- The detailed presentation of shopping-list conversion information remains deferred.

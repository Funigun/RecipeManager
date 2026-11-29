---
status: ready
depends_on: []
---
# Maintain global ingredient conversions

As an administrator, I want to maintain global ingredient conversions so that quantities can be normalized consistently for each ingredient.

## Ownership and scope
- Global ingredient conversions are maintained by administrators and belong to a specific global ingredient.

## Lifecycle behavior
- A conversion maps an alternate unit directly to the global ingredient's primary unit.

## Validation and edge cases
- A conversion between different unit groups is specific to that global ingredient, not the unit catalog.

## Acceptance criteria
- **AC-07:** Given an administrator defines a conversion for a global ingredient, when the conversion is used, then it maps an alternate unit directly to that ingredient's primary unit; if the units belong to different groups, the conversion is specific to that ingredient.

## Traceability
- Acceptance criteria: AC-07
- Domain rules: R-05, R-07, R-26 (Units)

---
status: ready
depends_on: []
---
# Create private ingredients

As a user, I want to create private ingredients so that I can track ingredients that are not in the shared catalog.

## Ownership and scope
- Private ingredients remain user-owned and may optionally map to a global ingredient.

## Lifecycle behavior
- A user's private ingredient remains private when saved.

## Validation and edge cases
- An unmapped private ingredient has no alternate-unit conversions.
- Every ingredient has a primary unit; a mapped private ingredient uses its global ingredient's primary unit.

## Acceptance criteria
- **AC-02:** Given a user creates a private ingredient, when the ingredient is saved, then it remains user-owned and may optionally be mapped to a global ingredient.
- **AC-29:** Given a private ingredient is not mapped to a global ingredient, when its available conversions are considered, then it has no alternate-unit conversions.
- **AC-30:** Given an ingredient is created or updated, when its unit is saved, then it has a primary unit; if it is a private ingredient mapped to a global ingredient, then it uses that global ingredient's primary unit.

## Traceability
- Acceptance criteria: AC-02, AC-29, AC-30
- Domain rules: R-02, R-03, R-35, R-36, R-37

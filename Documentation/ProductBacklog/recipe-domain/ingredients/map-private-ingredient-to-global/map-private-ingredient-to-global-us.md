---
status: ready
depends_on: []
---
# Map a private ingredient to a global ingredient

As a user, I want to map a private ingredient to a global ingredient so that it can use the shared ingredient's conversion information.

## Ownership and scope
- A private ingredient may map to a global ingredient and use its primary unit and conversions.

## Lifecycle behavior
- Available conversion information is shown during ingredient creation.

## Acceptance criteria
- **AC-05:** Given a private ingredient is mapped to a global ingredient, when its conversion information is used, then the global ingredient's conversions are used; available conversion information is shown during ingredient creation.
- **AC-30:** Given an ingredient is created or updated, when its unit is saved, then it has a primary unit; if it is a private ingredient mapped to a global ingredient, then it uses that global ingredient's primary unit.

## Traceability
- Acceptance criteria: AC-05, AC-30
- Domain rules: R-03, R-05, R-36, R-37

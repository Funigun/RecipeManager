---
status: ready
depends_on: []
---
# Maintain global unit groups

As an administrator, I want to maintain global unit groups and their reference units so that within-group conversions are consistent.

## Collection rules
- Units and unit conversions are global; users cannot define their own.

## Membership behavior
- Administrators maintain global unit groups and their reference units.

## Constraints
- Each unit group has exactly one reference unit.
- The reference unit's conversion factor is `1`.
- Every other unit defines how many reference-unit amounts equal one current-unit amount; conversion to the reference multiplies by the factor.
- The unit catalog does not define conversions between different groups.

## Acceptance criteria
- **AC-24:** Given units belong to the same group, when their conversions are defined, then exactly one unit in the group is its reference with factor `1`; every other factor means `1 current unit = factor reference units`, and the catalog does not define conversions between different groups.

## Traceability
- Acceptance criteria: AC-24
- Domain rules: R-06, R-26

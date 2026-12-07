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
- **AC-44:** Given an administrator opens the unit catalog, when units are displayed, then they appear in separate Weight, Volume, and Quantity sections; each table shows unit name, conversion factor, and reference status with consistent column widths, and action icons have accessible names.
- **AC-45:** Given an administrator adds or edits a unit, when the form opens, then it appears in a modal and exposes the fields defined by the approved Units contract; validation failures are shown to the administrator.
- **AC-46:** Given an administrator replaces a group's reference unit, when the guided flow is used, then it collects a new factor for every other unit in the group, presents the factors for review before confirmation, and refreshes the group with the result.
- **AC-47:** Given an administrator attempts to delete a reference or in-use unit, when deletion is rejected, then the UI shows the returned reason.

## Traceability
- Acceptance criteria: AC-24, AC-44, AC-45, AC-46, AC-47
- Domain rules: R-06, R-26

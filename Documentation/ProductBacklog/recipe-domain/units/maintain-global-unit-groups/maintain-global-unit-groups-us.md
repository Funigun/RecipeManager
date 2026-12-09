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
- Each unit group has at most one reference unit and may temporarily have none.
- The reference unit's conversion factor is `1`.
- Every other unit defines how many reference-unit amounts equal one current-unit amount; conversion to the reference multiplies by the factor.
- The unit catalog does not define conversions between different groups.

## Acceptance criteria
- **AC-24:** Given units belong to the same group, then zero or one unit is its reference with factor `1`; when a reference exists, every other factor means `1 current unit = factor reference units`, and the catalog does not define conversions between different groups.
- **AC-44:** Given an administrator opens the unit catalog, when units are displayed, then they appear in separate Weight, Volume, and Quantity sections; each table shows unit name, conversion factor, and reference status with consistent column widths, and action icons have accessible names.
- **AC-45:** Given an administrator adds or edits a unit, when the form opens, then it appears in a modal and exposes the fields defined by the approved Units contract; validation failures are shown to the administrator.
- **AC-46:** Given an administrator changes a group's reference unit, when ordinary add or edit operations are used, then the previous reference can be demoted, another unit can be promoted, and any affected factors can be updated while validation prevents more than one active reference.
- **AC-47:** Given an administrator attempts to delete a reference or in-use unit, when deletion is rejected, then the UI shows the returned reason.

## Traceability
- Acceptance criteria: AC-24, AC-44, AC-45, AC-46, AC-47
- Domain rules: R-06, R-26

---
status: approved
topic: Domain redesign — Units
source: decisions.md
---
# Units

## Summary
Make units global and define within-group conversions relative to one reference unit. Cross-group conversions belong to global ingredients rather than the unit catalog.

## Users and permissions
See the shared roles and permissions in the [domain redesign overview](../overview.md#users-and-permissions).

## Domain rules

### Units and conversions

- **R-06 — Global units** *(Entities: Unit; Source: D-06)*
  - Units and unit conversions are global; users cannot define their own units.
- **R-26 — Unit groups and conversion scope** *(Entities: Unit, unit group, global ingredient conversion; Source: D-26)*
  - Each unit group has one reference unit.
  - The reference unit has conversion factor `1`.
  - Conversion factors have at most 2 decimal places.
  - For another unit, the factor is the number of reference-unit amounts in one current-unit amount. Conversion to the reference unit multiplies by the factor.
  - Conversion between different groups is ingredient-specific.

## User stories

### US-08 — Use global units
As a user, I want to use the global unit catalog so that I can use consistent units without defining my own.

**Acceptance criteria**
- **AC-06:** Given a user is managing their own data, when they need a unit or unit conversion, then they can use the global catalog but cannot create a user-specific unit or conversion.

**Related domain rules:** R-06

### US-09 — Maintain global unit groups
As an administrator, I want to maintain global unit groups and their reference units so that within-group conversions are consistent.

**Acceptance criteria**
- **AC-24:** Given units belong to the same group, when their conversions are defined, then exactly one unit in the group is its reference with factor `1`; every factor has at most 2 decimal places; for every other unit, `1 current unit = factor reference units`, and conversion to the reference multiplies by the factor; the unit catalog does not define conversions between different groups.
- **AC-44:** Given an administrator opens the unit catalog, when units are displayed, then they appear in separate Weight, Volume, and Quantity sections; each table shows unit name, conversion factor, and reference status with consistent column widths, and action icons have accessible names.
- **AC-45:** Given an administrator adds or edits a unit, when the form opens, then it appears in a modal and exposes the fields defined by the approved Units contract; validation failures are shown to the administrator.
- **AC-46:** Given an administrator replaces a group's reference unit, when the guided flow is used, then it collects a new factor for every other unit in the group, presents the factors for review before confirmation, and refreshes the group with the result.
- **AC-47:** Given an administrator attempts to delete a reference or in-use unit, when deletion is rejected, then the UI shows the returned reason.

**Related domain rules:** R-06, R-26

## UI and UX needs

- The Admin Panel presents Weight, Volume, and Quantity in separate sections. Each section uses a table with the same column layout and shows each unit's name, conversion factor, and reference status.
- Add and edit forms open in modal dialogs. Row actions use icons with accessible names.
- Replacing a reference unit uses a guided dialog: enter a new factor for every other unit in the group, review the factors, then confirm. The current reference is not demoted through ordinary edit.
- Show clear validation and deletion errors, including attempts to delete a reference or in-use unit.

## Impact on existing system
The current `Unit` model has a unit group, base-unit flag, primary-unit reference, and conversion factor. Units become global. Each group has one reference unit, and within-group conversion factors are relative to it. Cross-group conversions are specific to a global ingredient and map an alternate unit to its primary unit; see [Ingredients](../ingredients/prd.md#domain-rules).

## Documentation targets
- Update the Units section in `Documentation/MVP/Domain.md`.

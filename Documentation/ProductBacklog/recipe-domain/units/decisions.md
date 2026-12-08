---
status: approved
topic: Domain redesign — Units
---
# Unit Decisions

## Decisions

### Units and conversions

- <u>D-06 — Global units (User)</u>

  **Decision:** Units and unit conversions are global; users cannot define their own units.

  **Reason:** The target state explicitly removes user-defined unit catalogs.

- <u>D-26 — Unit conversion scope and model (User)</u>

  **Decision:** Each unit group has at most one reference unit; a group may temporarily have no reference unit. The reference unit has conversion factor `1`. Administrators can change or remove reference status through ordinary unit create/update operations, but cannot activate a reference while another unit in the group is already the reference. Factors are decimals with at most 2 decimal places. Every other unit defines how many reference-unit amounts equal one amount of the current unit, so conversion to the reference unit multiplies by the factor. For example, when gram is the reference, kilogram has factor `1000`. Cross-group conversions are defined per global ingredient and map an alternate unit to that ingredient's primary unit.

  **Reason:** Zero or one reference unit supports initial setup and simple reference changes without a separate endpoint. The one-reference maximum, fixed reference factor, and one conversion direction keep active within-group conversions unambiguous; ingredient-specific cross-group mappings avoid assuming a universal relationship such as cup-to-gram.

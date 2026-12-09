---
status: approved
story: Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md
---
# Contract: Maintain global unit groups

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Group classification is `Weight`, `Volume`, or `Quantity`; not a separate entity | `Documentation/MVP/Domain.md` (Unit > Fields, Relationships) | Defines the `Group` field already used by existing Unit endpoints; new contract keeps the same enum. |
| Each group has zero or one reference unit; when present, within-group conversions are relative to it; catalog does not define cross-group conversions | `Documentation/MVP/Domain.md` (Unit > Rules) and `Documentation/ProductBacklog/recipe-domain/units/decisions.md` (D-26) | Drives the field rename (`IsBaseUnit` → `IsReferenceUnit`) and the new "at most one reference unit per group" validation rule. |
| Users managing their own data can use the global catalog but cannot create/edit units | `Documentation/ProductBacklog/recipe-domain/units/use-global-units/use-global-units-us.md` (AC-06) | Confirms read endpoints stay open to all authenticated users while create/update/delete stay Admin-only — matches the existing `ItemActionDto`/`CollectionActionDto` pattern, kept unchanged here. |
| `ConversionFactor` is `decimal` with at most 2 decimal places. The reference unit's factor is exactly `1`; every other factor means `1 current unit = factor reference units`, so `current amount * factor = reference amount`. A reference can be changed only after the current reference is demoted, and all factor changes use ordinary unit updates. | Approved product decision, resolving the `Documentation/MVP/Domain.md` questions on factor type, precision, direction, and reference-unit transitions | Required to finalize the DTOs and validators without a separate replacement endpoint. |
| Deleting a unit referenced by ingredients/recipes is blocked (no cascade); `GetPrimaryUnits` now returns units where `IsReferenceUnit == true` instead of units with no `PrimaryUnit` FK | User decision (this session), resolving the remaining `Documentation/MVP/Domain.md` open question on delete-in-use and the `PrimaryUnit` FK removal's impact on `GetPrimaryUnits` | Required to finalize the Delete error case and the `GetPrimaryUnits` query logic so the contract has no outstanding open questions. |

## Endpoints

All routes below already exist under `UnitsGroup.Route = "/api/units"` (see `RecipeManager.API/Features/Units/UnitsGroup.cs`). This contract changes their request/response shape and validation; it does not add or remove routes.

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| CreateMeasurementUnit | POST `/api/units` | `RecipeManagerPolicy`; handler-level Admin check | `CreateUnitRequest` | `CreateUnitResponse` | 201, 400 (validation), 401, 403 | Existing — **breaking change** (field rename/removal, new cross-field rule) |
| UpdateMeasurementUnit | PUT `/api/units/{unitId}` | `RecipeManagerPolicy`; handler-level Admin check | `UpdateUnitRequest` | 204 (no body) | 204, 400 (validation), 401, 403, 404 | Existing — **breaking change** (same as above) |
| DeleteMeasurementUnit | DELETE `/api/units/{unitId}` | `RecipeManagerPolicy`; handler-level Admin check | route `unitId` | 204 (no body) | 204, 400 (is group reference, or in use), 401, 403, 404 | Existing — unchanged response shape; **new rules**: deleting the current group reference unit is rejected (demote it with an update first), and deleting a unit referenced by any ingredient or recipe is rejected (no cascade). |
| GetAllUnits | GET `/api/units` | `RecipeManagerPolicy` (any authenticated user; Admin gets edit actions) | — | `GetAllUnitsCollectionResponse` | 200, 401 | Existing — **breaking change** (field rename/removal) |
| GetUnitById | GET `/api/units/{unitId}` | `RecipeManagerPolicy` | route `unitId` | `GetUnitByIdResponse` | 200, 401, 404 | Existing — **breaking change** (field rename/removal, and Group now returned as friendly string to match GetAllUnits) |
| GetUnitsForDropdown | GET `/api/units/dropdown` | `RecipeManagerPolicy` | — | `IEnumerable<GetUnitsForDropdownResponse>` | 200, 401 | Existing — unchanged |
| GetPrimaryUnits | GET `/api/units/primary-units` | `RecipeManagerPolicy` | — | `IEnumerable<GetPrimaryUnitsResponse>` | 200, 401 | Existing — **behavior change**: now returns units where `IsReferenceUnit == true` (zero or one per `Group`) instead of units with no `PrimaryUnit` FK (removed). |

## DTOs

### `CreateUnitRequest` (was: `Name, ShortName, PluralName, PluralShortName, Group, IsBaseUnit, PrimaryUnit, ConversionFactor`)

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `Name` | string | No | Not empty; max 50 chars; unique across units (unchanged) |
| `ShortName` | string | Yes | Max 25 chars when present; unique across units when present (unchanged) |
| `PluralName` | string | No | Not empty; max 55 chars (unchanged) |
| `PluralShortName` | string | Yes | Max 30 chars when present (unchanged) |
| `Group` | int (enum: `Weight=0, Volume=1, Quantity=2`) | No | Must be a defined `UnitGroup` value (unchanged) |
| `IsReferenceUnit` | bool | No | **Renamed from `IsBaseUnit`.** When `true` and another unit in the same `Group` already has `IsReferenceUnit = true`, the request is **rejected** (new rule, AC-24). When `true` and no reference exists for that `Group`, this unit becomes it. A group is allowed to have no reference unit. |
| `ConversionFactor` | decimal | No | **`PrimaryUnit` (Guid?) removed.** Factor means `1 current unit = factor reference units` and has at most 2 decimal places. When `IsReferenceUnit = true`, it must equal `1`. When `false`, it must be `> 0`. |

### `UpdateUnitRequest`
Same shape and rules as `CreateUnitRequest`, plus:
- The "at most one reference unit per group" check excludes the unit being updated (its own prior `IsReferenceUnit` value does not count against itself).
- A request may flip the current group reference unit's `IsReferenceUnit` from `true` to `false`, leaving the group temporarily with no reference.
- A different unit can then be promoted in a later ordinary update. That update is rejected while any other unit remains the group's reference.

### `CreateUnitResponse` / `GetUnitByIdResponse` / `GetAllUnitsResponse`
All three drop `PrimaryUnit` (Guid or `GetAllUnitsPrimaryUnitDto`) and rename `IsBaseUnit` → `IsReferenceUnit`. `Group` is returned as the friendly string (`"Weight"`/`"Volume"`/`"Quantity"`) consistently across all three responses (today `GetUnitByIdResponse` returns the raw int — aligned here for consistency, flagged as a breaking change).

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `UnitId` / `Id` | Guid | No | unchanged |
| `Name`, `ShortName`, `PluralName`, `PluralShortName` | string/string? | per above | unchanged |
| `Group` | string | No | friendly string, consistent across responses |
| `IsReferenceUnit` | bool | No | renamed from `IsBaseUnit` |
| `ConversionFactor` | decimal | No | `1 current unit = factor reference units`; exactly `1` for the reference unit |
| `Actions` | `ItemActionDto` (`CanView, CanEdit, CanDelete`) / `CollectionActionDto` (`CanAdd`) | No | unchanged — Admin-only edit/delete/add |

`GetAllUnitsResponse` no longer needs the per-row `GetAllUnitsPrimaryUnitDto` lookup; the UI can instead group rows client-side by `Group` to show each group's reference unit, or the endpoint can add a convenience flag — left to UI planning once this contract is approved.

## Validators (Shared Contracts / `Features/Validation/UnitValidationExtensions.cs`)

- Keep: `ValidateUnitName`, `MustHaveUniqueUnitName`, `ValidateUnitShortName`, `MustHaveUniqueUnitShortName`, `ValidateUnitPluralName`, `ValidateUnitPluralShortName`, `Group` enum check.
- Rename: `ValidateUnitIsBaseUnit` → `ValidateUnitIsReferenceUnit` (same `NotNull` rule, new name).
- Remove: `MustReferenceExistingUnit` usage for `PrimaryUnit` in Create/Update policies (the FK is gone); the general-purpose `MustReferenceExistingUnit` extension itself can stay for other features that still use it.
- Add: `MustBeOnlyReferenceUnitInGroup(dbContext, group, excludedIdSelector, message)` — async rule checked when `IsReferenceUnit == true`: no other unit with the same `Group` and `IsReferenceUnit == true` exists (excluding self on update). Message: `"Group already has a reference unit"`. Zero reference units are valid.
- Add: `ValidateConversionFactor` — `decimal`, at most 2 decimal places; when `IsReferenceUnit == true`, must equal `1`; otherwise must be `> 0`.
- Add (`DeleteUnitCommand`): `MustNotBeCurrentGroupReference(dbContext, message)` — fails with `"Cannot delete a group's reference unit; demote it first"` if the target unit is its group's current reference.
- Add (`DeleteUnitCommand`): `MustNotBeReferencedByIngredientsOrRecipes(dbContext, message)` — fails with `"Cannot delete a unit that is in use"` if any ingredient (global/private) or recipe ingredient/basis references the unit. Delete is blocked, no cascade.

## Action DTOs
- The collection response's `CollectionActionDto.CanAdd` is true for Admin users.
- Item responses use `ItemActionDto`: `CanView` is always true; `CanEdit` and `CanDelete` are true for Admin users.
- These flags guide which UI actions are available; backend authorization remains authoritative.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| Create/Update | Name/ShortName/PluralName/PluralShortName rule violations | 400 `ValidationProblem` (existing `BaseValidator` → `ValidationError` mapping) |
| Create/Update | `Group` not a defined enum value | 400 `ValidationProblem`, message "Invalid unit group" (unchanged) |
| Create/Update | `ConversionFactor <= 0` | 400 `ValidationProblem` (new) |
| Create/Update | Reference unit has `ConversionFactor != 1` | 400 `ValidationProblem` (new) |
| Create/Update | `IsReferenceUnit = true` but another unit in the same `Group` is already the reference | 400 `ValidationProblem`, message "Group already has a reference unit" (new) |
| Create | Non-Admin caller | 403 `ProblemHttpResult` (unchanged — handler-level `AuthorizationError`) |
| Update/Delete | Unit id not found | 404 `ProblemHttpResult` (unchanged — handler-level `NotFoundError`) |
| Delete | Target unit is its group's current reference | 400 `ValidationProblem`, message "Cannot delete a group's reference unit; demote it first" (new) |
| Delete | Unit referenced by ingredients/recipes | 400 `ValidationProblem`, message "Cannot delete a unit that is in use" (new — block, no cascade) |

## Open questions
None outstanding.

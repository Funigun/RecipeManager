---
status: approved
story: Documentation/ProductBacklog/recipe-domain/units/User stories/maintain-global-unit-groups.md
---
# Contract: Maintain global unit groups

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Group classification is `Weight`, `Volume`, or `Quantity`; not a separate entity | `Documentation/MVP/Domain.md` (Unit > Fields, Relationships) | Defines the `Group` field already used by existing Unit endpoints; new contract keeps the same enum. |
| Each group has exactly one reference unit; within-group conversions are relative to it; catalog does not define cross-group conversions | `Documentation/MVP/Domain.md` (Unit > Rules) and `Documentation/ProductBacklog/recipe-domain/units/decisions.md` (D-26) | Drives the field rename (`IsBaseUnit` → `IsReferenceUnit`) and the new "one reference unit per group" validation rule. |
| Users managing their own data can use the global catalog but cannot create/edit units | `Documentation/ProductBacklog/recipe-domain/units/User stories/use-global-units.md` (AC-06) | Confirms read endpoints stay open to all authenticated users while create/update/delete stay Admin-only — matches the existing `ItemActionDto`/`CollectionActionDto` pattern, kept unchanged here. |
| `ConversionFactor` is `decimal` with at most 2 decimal places. The reference unit's factor is exactly `1`; every other factor means `1 current unit = factor reference units`, so `current amount * factor = reference amount`. Setting a new reference while one exists is blocked; replacing a group's reference requires supplying every other unit's new conversion factor. | Approved product decision, resolving the `Documentation/MVP/Domain.md` questions on factor type, precision, direction, and reference-unit transitions | Required to finalize the DTOs, validators, and the new reference-replacement endpoint below. |
| Deleting a unit referenced by ingredients/recipes is blocked (no cascade); `GetPrimaryUnits` now returns units where `IsReferenceUnit == true` instead of units with no `PrimaryUnit` FK | User decision (this session), resolving the remaining `Documentation/MVP/Domain.md` open question on delete-in-use and the `PrimaryUnit` FK removal's impact on `GetPrimaryUnits` | Required to finalize the Delete error case and the `GetPrimaryUnits` query logic so the contract has no outstanding open questions. |

## Endpoints

All routes below already exist under `UnitsGroup.Route = "/api/units"` (see `RecipeManager.API/Features/Units/UnitsGroup.cs`). This contract changes their request/response shape and validation; it does not add or remove routes.

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| CreateMeasurementUnit | POST `/api/units` | `RecipeManagerPolicy`; handler-level Admin check | `CreateUnitRequest` | `CreateUnitResponse` | 201, 400 (validation), 401, 403 | Existing — **breaking change** (field rename/removal, new cross-field rule) |
| UpdateMeasurementUnit | PUT `/api/units/{unitId}` | `RecipeManagerPolicy`; handler-level Admin check | `UpdateUnitRequest` | 204 (no body) | 204, 400 (validation), 401, 403, 404 | Existing — **breaking change** (same as above) |
| DeleteMeasurementUnit | DELETE `/api/units/{unitId}` | `RecipeManagerPolicy`; handler-level Admin check | route `unitId` | 204 (no body) | 204, 400 (is group reference, or in use), 401, 403, 404 | Existing — unchanged response shape; **new rules**: deleting the current group reference unit is rejected (call `ReplaceGroupReferenceUnit` first), and deleting a unit referenced by any ingredient or recipe is rejected (no cascade). |
| GetAllUnits | GET `/api/units` | `RecipeManagerPolicy` (any authenticated user; Admin gets edit actions) | — | `GetAllUnitsCollectionResponse` | 200, 401 | Existing — **breaking change** (field rename/removal) |
| GetUnitById | GET `/api/units/{unitId}` | `RecipeManagerPolicy` | route `unitId` | `GetUnitByIdResponse` | 200, 401, 404 | Existing — **breaking change** (field rename/removal, and Group now returned as friendly string to match GetAllUnits) |
| GetUnitsForDropdown | GET `/api/units/dropdown` | `RecipeManagerPolicy` | — | `IEnumerable<GetUnitsForDropdownResponse>` | 200, 401 | Existing — unchanged |
| GetPrimaryUnits | GET `/api/units/primary-units` | `RecipeManagerPolicy` | — | `IEnumerable<GetPrimaryUnitsResponse>` | 200, 401 | Existing — **behavior change**: now returns units where `IsReferenceUnit == true` (one per `Group`) instead of units with no `PrimaryUnit` FK (removed). |
| ReplaceGroupReferenceUnit | POST `/api/units/{unitId}/reference` | `RecipeManagerPolicy`; handler-level Admin check | `ReplaceGroupReferenceUnitRequest` | `ReplaceGroupReferenceUnitResponse` | 200, 400 (validation), 401, 403, 404 | **New** — the only way to promote a unit to its group's reference when one already exists (demotes the current reference and reprices every other unit in the group in the same transaction). |

## DTOs

### `CreateUnitRequest` (was: `Name, ShortName, PluralName, PluralShortName, Group, IsBaseUnit, PrimaryUnit, ConversionFactor`)

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `Name` | string | No | Not empty; max 50 chars; unique across units (unchanged) |
| `ShortName` | string | Yes | Max 25 chars when present; unique across units when present (unchanged) |
| `PluralName` | string | No | Not empty; max 55 chars (unchanged) |
| `PluralShortName` | string | Yes | Max 30 chars when present (unchanged) |
| `Group` | int (enum: `Weight=0, Volume=1, Quantity=2`) | No | Must be a defined `UnitGroup` value (unchanged) |
| `IsReferenceUnit` | bool | No | **Renamed from `IsBaseUnit`.** When `true` and another unit in the same `Group` already has `IsReferenceUnit = true`, the request is **rejected** (new rule, AC-24; use `ReplaceGroupReferenceUnit` instead). When `true` and no reference exists yet for that `Group`, this unit becomes it. |
| `ConversionFactor` | decimal | No | **`PrimaryUnit` (Guid?) removed.** Factor means `1 current unit = factor reference units` and has at most 2 decimal places. When `IsReferenceUnit = true`, it must equal `1`. When `false`, it must be `> 0`. |

### `UpdateUnitRequest`
Same shape and rules as `CreateUnitRequest`, plus:
- The "one reference unit per group" check excludes the unit being updated (its own prior `IsReferenceUnit` value does not count against itself).
- A request that tries to flip the **current** group reference unit's `IsReferenceUnit` from `true` to `false` is **rejected** — demotion only happens through `ReplaceGroupReferenceUnit`, which guarantees a replacement and full re-pricing in the same transaction.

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

### `ReplaceGroupReferenceUnitRequest` (new — body of `POST /api/units/{unitId}/reference`)

The target unit is identified by the route `unitId`; it must belong to a `Group` that already has a different current reference unit (if the group has none yet, use `CreateUnitRequest`/`UpdateUnitRequest` with `IsReferenceUnit = true` directly instead).

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `OtherUnitConversions` | array of `{ UnitId: Guid, ConversionFactor: decimal }` | No | Must list **exactly** every other unit currently in the same `Group` as the target unit (including the unit being demoted) — no missing unit, no unit from a different `Group`, no duplicates. Each `ConversionFactor` must be `> 0`. |

### `ReplaceGroupReferenceUnitResponse` (new)

| Field | Type | Notes |
|---|---|---|
| `Group` | string | friendly string, the affected group |
| `Units` | array of `{ UnitId: Guid, IsReferenceUnit: bool, ConversionFactor: decimal }` | Full post-operation state of every unit in the group (the newly promoted one plus all repriced ones), so the UI can refresh without a second `GetAllUnits` round-trip. |

## Validators (Shared Contracts / `Features/Validation/UnitValidationExtensions.cs`)

- Keep: `ValidateUnitName`, `MustHaveUniqueUnitName`, `ValidateUnitShortName`, `MustHaveUniqueUnitShortName`, `ValidateUnitPluralName`, `ValidateUnitPluralShortName`, `Group` enum check.
- Rename: `ValidateUnitIsBaseUnit` → `ValidateUnitIsReferenceUnit` (same `NotNull` rule, new name).
- Remove: `MustReferenceExistingUnit` usage for `PrimaryUnit` in Create/Update policies (the FK is gone); the general-purpose `MustReferenceExistingUnit` extension itself can stay for other features that still use it.
- Add: `MustBeOnlyReferenceUnitInGroup(dbContext, group, excludedIdSelector, message)` — async rule checked when `IsReferenceUnit == true`: no other unit with the same `Group` and `IsReferenceUnit == true` exists (excluding self on update). Message: `"Group already has a reference unit"`.
- Add: `MustNotDemoteCurrentGroupReference` — on `UpdateUnitRequest`, if the unit being updated is currently its group's reference and the incoming `IsReferenceUnit` is `false`, fail with `"Use the replace-reference operation to change a group's reference unit"`.
- Add: `ValidateConversionFactor` — `decimal`, at most 2 decimal places; when `IsReferenceUnit == true`, must equal `1`; otherwise must be `> 0`.
- Add (`ReplaceGroupReferenceUnitRequest`): `MustMatchGroupMembersExactly(dbContext, targetUnitId, message)` — `OtherUnitConversions` unit-id set must equal "every unit in the target's `Group` except the target itself", no more, no fewer. Each per-item `ConversionFactor` must be `> 0`. The promoted unit's factor is set to `1` by the operation.
- Add (`DeleteUnitCommand`): `MustNotBeCurrentGroupReference(dbContext, message)` — fails with `"Cannot delete a group's reference unit; replace it first"` if the target unit is its group's current reference.
- Add (`DeleteUnitCommand`): `MustNotBeReferencedByIngredientsOrRecipes(dbContext, message)` — fails with `"Cannot delete a unit that is in use"` if any ingredient (global/private) or recipe ingredient/basis references the unit. Delete is blocked, no cascade.

## HATEOAS links

Unchanged from today's pattern — no link/action depends on `IsReferenceUnit` or `Group`:
- `CollectionActionDto.CanAdd` = current user has Admin role.
- `ItemActionDto.CanView` = always `true`; `CanEdit`/`CanDelete` = current user has Admin role.
- `ReplaceGroupReferenceUnitResponse` carries no separate action flags; it reuses the same Admin-gated access as the mutation endpoint that produced it.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| Create/Update | Name/ShortName/PluralName/PluralShortName rule violations | 400 `ValidationProblem` (existing `BaseValidator` → `ValidationError` mapping) |
| Create/Update | `Group` not a defined enum value | 400 `ValidationProblem`, message "Invalid unit group" (unchanged) |
| Create/Update | `ConversionFactor <= 0` | 400 `ValidationProblem` (new) |
| Create/Update | Reference unit has `ConversionFactor != 1` | 400 `ValidationProblem` (new) |
| Create/Update | `IsReferenceUnit = true` but another unit in the same `Group` is already the reference | 400 `ValidationProblem`, message "Group already has a reference unit" (new) |
| Update | Request sets `IsReferenceUnit = false` on the unit that is currently the group's reference | 400 `ValidationProblem`, message "Use the replace-reference operation to change a group's reference unit" (new) |
| Create | Non-Admin caller | 403 `ProblemHttpResult` (unchanged — handler-level `AuthorizationError`) |
| Update/Delete/ReplaceGroupReferenceUnit | Unit id not found | 404 `ProblemHttpResult` (unchanged — handler-level `NotFoundError`) |
| Delete | Target unit is its group's current reference | 400 `ValidationProblem`, message "Cannot delete a group's reference unit; replace it first" (new) |
| Delete | Unit referenced by ingredients/recipes | 400 `ValidationProblem`, message "Cannot delete a unit that is in use" (new — block, no cascade) |
| ReplaceGroupReferenceUnit | `OtherUnitConversions` does not exactly match the group's other members | 400 `ValidationProblem` (new) |
| ReplaceGroupReferenceUnit | Any `ConversionFactor <= 0` | 400 `ValidationProblem` (new) |
| ReplaceGroupReferenceUnit | Non-Admin caller | 403 `ProblemHttpResult` (new, same pattern as Create/Update/Delete) |

## Open questions
None outstanding.

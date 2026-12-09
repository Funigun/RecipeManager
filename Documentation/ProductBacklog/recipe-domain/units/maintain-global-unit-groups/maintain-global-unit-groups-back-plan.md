---
status: draft
story: Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-contracts.md]
---
# Backend plan: Maintain global unit groups

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Maintain global `Unit` groups, allow zero or one reference, use factor `1`, and keep cross-group conversion out of the catalog | `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md` (AC-24, AC-46); PRD R-26 | Defines the behavior this backend slice must enforce. |
| Backend-relevant presentation contracts: readable unit data, contract fields, returned validation/deletion reasons | `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md` (AC-44, AC-45, AC-47) | Limits backend work to DTO/action data and problem responses; modal, tables, columns, and icons remain UI work. |
| Units are global and admin-maintained | `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md` (Collection rules, Membership behavior), PRD R-06 | Confirms write authorization remains Admin-only and read access uses the authenticated Recipe Manager policy. |
| Authenticated users may use the global catalog but cannot create/edit it | `Documentation/ProductBacklog/recipe-domain/units/use-global-units/use-global-units-us.md` (AC-06) | This dependent-domain behavior confirms existing read/write action and authorization boundaries remain unchanged. |
| Exact existing routes, DTO shapes, validation, reference transitions, delete errors, and no replacement endpoint | `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-contracts.md` | Approved, authoritative API contract; no route is added or removed. |
| Factor precision/direction and ordinary PUT reference promotion/demotion | `Documentation/ProductBacklog/recipe-domain/units/prd.md` (R-26, AC-24, AC-46); `Documentation/ProductBacklog/recipe-domain/units/decisions.md` (D-26) | Determines validator and update behavior; a separate replacement operation must not be planned. |
| `Unit` fields, group relationships, precision, and invariants | `Documentation/MVP/Domain.md` (`Unit`) | Domain/persistence source of truth. Existing `Unit`, domain validator, precision, and unique filtered reference index already match. |
| Catalog owns Units; Recipes depends on Catalog, not reverse | `Documentation/ADR/0001-modular-monolith-module-boundaries.md` | Prevents moving delete-in-use checks or unit ownership into a new cross-module service. |
| REPR layout, handler order, `IAppDbContext`, FluentValidation, and narrow verification | `.github/copilot-instructions.md`; `.github/instructions/backend.instructions.md`; `.github/skills/backend-feature-slice/SKILL.md` | Governs task layout and implementation order. |
| Existing backend behavior and reusable work | `RecipeManager.API/Features/Units/`, `Features/Validation/UnitValidationExtensions.cs`, `Domain/Units/`, `Persistance/Configuration/Units/`, `RecipeManager.Tests/CoreApi/Units/`, `RecipeManager.Unit.Tests/CoreApi/Domain/TargetDomainInvariantTests.cs` | Shows which contract pieces already exist and prevents duplicate endpoints, domain model, or migrations. |

## Scope

In scope:

- Keep the seven existing Units routes and their existing authentication policies.
- Apply the approved breaking request/response changes to create, update, list, and get-by-id DTOs.
- Keep `GetPrimaryUnits` unchanged in shape and verify it selects `IsReferenceUnit == true`.
- Enforce zero or one reference per group, factor `> 0`, at most two decimal places, and active reference factor exactly `1`.
- Support demotion of the current reference and later promotion of another unit through ordinary PUT requests, with no `ReplaceGroupReferenceUnit` endpoint.
- Reject deletion of an active group reference or a unit used by ingredients/recipes, returning the approved validation reason before database deletion.
- Preserve Admin-only writes and authenticated reads/action DTO behavior (R-06, AC-06).

Out of scope:

- UI grouping, table layout, column widths, accessible icon names, modal rendering, and display of returned errors.
- New routes, cross-group catalog conversions, user-owned units, or automatic redistribution of factors during reference changes.
- New `Unit` entity, group entity, or schema migration unless a later implementation check proves the already-matching EF model is insufficient.

Backend coverage for presentation acceptance criteria is:

- AC-44: return friendly `Group`, name, conversion factor, reference status, and unchanged action DTOs; section/table/icon work is UI.
- AC-45: accept exactly the approved fields and return `ValidationProblem`; modal field presentation is UI.
- AC-47: return the exact reference/in-use deletion validation reason and leave error display to UI.

## Domain and data changes

No new entity or migration is needed. Reuse:

- `RecipeManager.API/Domain/Units/Unit.cs`, which already stores `IsReferenceUnit` and `ConversionFactor`.
- `RecipeManager.API/Domain/Units/UnitDomainValidator.cs`, which already enforces positive, two-decimal factors and reference factor `1`.
- `RecipeManager.API/Persistance/Configuration/Units/UnitsConfiguration.cs`, which already has decimal precision `(18,2)`, the positive/reference check constraint, and a unique filtered index on `Group` where `IsReferenceUnit = 1`.
- `RecipeManager.API/Features/Validation/UnitValidationExtensions.cs`, which already has `MustBeOnlyReferenceUnitInGroup` and `ValidateUnitConversionFactor`.
- `GetPrimaryUnitsQueryHandler`, which already filters `IsReferenceUnit`.

The database index is the final concurrency backstop for the at-most-one-reference invariant. Friendly validation still runs in the create/update policies before save.

Deletion must inspect existing Unit relationships with `IAppDbContext`: global/private ingredient primary units, global ingredient conversion alternate units, recipe ingredient units, recipe output units, and recipe nutrition basis units. These relationships are already persisted with restrictive delete behavior; the application check supplies the contract's stable 400 reason instead of relying on a database exception.

## Endpoints

No new endpoint definition is required. Use the approved contract at `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-contracts.md`.

## Tasks

| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Extend the existing Units validation extensions for delete use. Reuse `ValidateUnitIsReferenceUnit`, `MustBeOnlyReferenceUnitInGroup`, and `ValidateUnitConversionFactor`; add the reference-delete and in-use checks with the exact approved messages. Keep queries asynchronous and cancellation-token aware. | `RecipeManager.API/Features/Validation/UnitValidationExtensions.cs`; `RecipeManager.API/Features/Units/Command/DeleteUnit/DeleteUnitPolicies.cs` | - | AC-24, AC-47, R-26 |
| B-2 | Change `CreateUnitRequest` and `CreateUnitResponse`: replace `IsBaseUnit` with `IsReferenceUnit`, remove `PrimaryUnit`, return friendly `Group`, and remove the post-save primary-unit lookup. Preserve the existing create handler order: Admin authorization, validation, create/save. Remove obsolete "group must already have a reference" and `PrimaryUnit` validation; permit a group with no reference. | `RecipeManager.API/Features/Units/Command/CreateUnit/CreateUnitCommand.cs`; `CreateUnitPolicies.cs`; `CreateUnitEndpoint.cs` (metadata only if required) | B-1 | AC-24, AC-45, AC-46, R-06, R-26 |
| B-3 | Change `UpdateUnitRequest` to `IsReferenceUnit` and remove `PrimaryUnit`. Keep handler order: Admin authorization, target lookup/404, validation, mutate/save. Remove validation that blocks demoting a current reference, blocks moving/demoting as an alleged replacement flow, requires an existing reference for non-reference units, or validates `PrimaryUnit`. Exclude the target ID from the one-reference check. | `RecipeManager.API/Features/Units/Command/UpdateUnit/UpdateUnitCommand.cs`; `UpdateUnitPolicies.cs`; `UpdateUnitEndpoint.cs` (metadata only if required) | B-1 | AC-24, AC-45, AC-46, R-06, R-26 |
| B-4 | Align `GetAllUnits` and `GetUnitById` with the approved response: `IsReferenceUnit`, no `PrimaryUnit`, friendly `Group`, and unchanged action DTOs. Remove now-unused per-row reference lookup/DTO and preserve no-tracking projections. Keep `GetPrimaryUnits` behavior/query shape as-is because it already selects reference units; verify no transport change. | `RecipeManager.API/Features/Units/Query/GetAllUnits/GetAllUnitsQuery.cs`; `GetUnitById/GetUnitByIdQuery.cs`; review `GetPrimaryUnits/GetPrimaryUnitsQuery.cs` | B-2, B-3 | AC-24, AC-44, AC-45, R-06, R-26 |
| B-5 | Add a delete validator and inject it into the existing handler. Keep order: Admin authorization, load target/404, validation, remove/save. Reject an active reference with `Cannot delete a group's reference unit; demote it first` and an in-use unit with `Cannot delete a unit that is in use`; do not cascade. Ensure the existing 400 problem response metadata remains discoverable. | `RecipeManager.API/Features/Units/Command/DeleteUnit/DeleteUnitCommand.cs`; `DeleteUnitPolicies.cs`; `DeleteUnitEndpoint.cs` | B-1 | AC-47, R-06 |
| B-6 | Update focused domain/unit invariant coverage for reference factor `1`, positive non-reference factors, and two-decimal precision. Add no persistence test that duplicates `UnitsConfiguration`; integration tests will exercise the index/check constraints through the API. | `RecipeManager.Unit.Tests/CoreApi/Domain/TargetDomainInvariantTests.cs` or a focused sibling under `RecipeManager.Unit.Tests/CoreApi/Domain/` | B-1 | AC-24, R-26 |
| B-7 | Update create integration tests for renamed fields, absent `PrimaryUnit`, zero-reference groups, one-reference-per-group rejection, reference factor `1`, and two-decimal/positive factors. Preserve non-Admin 403 coverage. | `RecipeManager.Tests/CoreApi/Units/CreateUnitTests.cs` | B-2 | AC-24, AC-45, AC-46, R-06, R-26 |
| B-8 | Update update integration tests to prove ordinary PUT can demote the current reference, leave zero references, then promote one other unit; reject a second active reference, invalid factor precision/reference factor, non-Admin access, and missing IDs. Do not introduce or call a replacement endpoint. | `RecipeManager.Tests/CoreApi/Units/UpdateUnitTests.cs` | B-3, B-7 | AC-24, AC-45, AC-46, R-06, R-26 |
| B-9 | Expand delete integration tests to assert exact 400 reasons for reference and in-use units and no deletion; cover global/private primary usage, global ingredient conversion usage, and recipe line/output/basis usage where the fixture can represent each persisted reference. Preserve non-Admin 403, 404, and successful unused-unit deletion. | `RecipeManager.Tests/CoreApi/Units/DeleteUnitTests.cs` | B-5 | AC-47, R-06, R-26 |
| B-10 | Update query integration tests to assert list/get-by-id field names, friendly group strings, no serialized `PrimaryUnit`, factor/reference data, and Admin/non-Admin action DTOs. Assert `GetPrimaryUnits` returns only active references, including a group with no reference. These tests supply the backend half of AC-44/AC-45; they do not test UI markup or accessibility. | `RecipeManager.Tests/CoreApi/Units/GetUnitsTests.cs` | B-4 | AC-24, AC-44, AC-45, R-06, R-26 |
| B-11 | Verify the implementation diff contains no new Units route, no replacement endpoint, no `PrimaryUnit`/`IsBaseUnit` in approved Units DTOs, and no unrelated schema change. Keep the existing domain/EF configuration and migration untouched unless a real compile/runtime check identifies a mismatch. | `RecipeManager.API/Features/Units/`; `Domain/Units/`; `Persistance/Configuration/Units/`; `Persistance/Migrations/` (inspection only) | B-2, B-3, B-4, B-5 | AC-24, AC-46, R-06, R-26 |

## Test plan

| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| Unit | `UnitDomainValidator` accepts positive non-reference factors with at most two decimals and rejects zero/negative, excess precision, and reference factor not equal to `1`. | AC-24, R-26 | B-6 |
| Integration | Create accepts a group with no reference, enforces one reference per group, and validates factor shape/value and Admin authorization. Response uses `IsReferenceUnit`, friendly `Group`, and no `PrimaryUnit`. | AC-24, AC-45, AC-46, R-06, R-26 | B-7 |
| Integration | Update demotes a current reference without a special endpoint, permits zero references, promotes a later unit, rejects simultaneous second-reference promotion, and preserves 403/404 ordering. | AC-24, AC-45, AC-46, R-06, R-26 | B-8 |
| Integration | Delete returns the exact reference or in-use reason and leaves the row intact; unused deletion succeeds. Each persisted ingredient/recipe Unit reference used by the backend check is represented. | AC-47, R-06, R-26 | B-9 |
| Integration | List/get-by-id return the fields needed for grouped presentation and action visibility without obsolete `PrimaryUnit`; `GetPrimaryUnits` returns active references only. UI-only section/table/icon behavior is not asserted. | AC-24, AC-44, AC-45, R-06, R-26 | B-10 |

Narrow verification commands for the implementer:

1. `dotnet build RecipeManager.API\RecipeManager.Api.csproj --no-restore`
2. `dotnet test RecipeManager.Unit.Tests\RecipeManager.Unit.Tests.csproj --no-restore --filter "FullyQualifiedName~RecipeManager.Unit.Tests.CoreApi.Domain.TargetDomainInvariantTests"`
3. `dotnet test RecipeManager.Tests\RecipeManager.Integration.Tests.csproj --no-restore --filter "FullyQualifiedName~RecipeManager.Integration.Tests.CoreApi.Units"`

No architecture suite is required for these tasks unless implementation introduces a dependency across the Catalog/Recipes boundary. No builds or tests are run as part of this planning task.

## Risks and open questions

- Risk: A delete check that misses one restrictive Unit FK could leak a database exception instead of the approved `ValidationProblem`; B-5/B-9 must cover every current ingredient and recipe reference path.
- Risk: The one-reference database index protects concurrent writes, but a concurrent promotion can still surface a uniqueness exception after validator success. The approved sources do not define a concurrency error contract; this plan must not invent one.
- Risk: Existing integration fixtures were designed around `PrimaryUnit` and blocked demotion. They need isolated arrangement/data changes so tests prove the new zero-reference transition without affecting unrelated tests.
- AC-44, AC-45, and AC-47 contain UI-only behavior (layout/icons/modal/error display). Backend tasks cover only the contract data and error responses; UI verification belongs to the UI plan.
- Open questions: none. The approved contract explicitly has no outstanding questions.

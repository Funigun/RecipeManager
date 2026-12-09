---
status: draft
story: Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-contracts.md]
---
# UI plan: Maintain global unit groups

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Administrator maintenance, zero-or-one reference invariant, factor meaning, grouped catalog, modal fields, ordinary reference transition, and rejected-delete feedback (AC-24, AC-44 through AC-47; R-06, R-26) | `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-us.md` | Defines the complete target UI behavior and traceability. |
| Users may use the global catalog but may not create a user-specific unit or conversion (AC-06) | `Documentation/ProductBacklog/recipe-domain/units/use-global-units/use-global-units-us.md` | Confirms this admin workflow must not expose create/edit actions to regular users; needed for authorization and action-flag behavior. |
| Approved routes, request/response shapes, validation, action flags, and expected error reasons; ordinary POST/PUT implement all create/edit and reference changes | `Documentation/ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-contracts.md` (`status: approved`) | Governs the API client and modal without a reference-replacement endpoint. |
| R-06 global ownership and R-26 optional-reference/conversion-scope rules; separate Weight, Volume, and Quantity UI presentation | `Documentation/ProductBacklog/recipe-domain/units/prd.md` | Supplies the approved domain rules and UI/UX needs referenced by the target Story. |
| Page/root/component, API-client, localization, responsive, and state ownership conventions | `.github/instructions/blazor.instructions.md` | Required repository UI architecture. |
| Existing route placeholder, MudBlazor providers, page-heading pattern, identity client registration, authentication state, and admin-only navigation | `RecipeManager.UI/Features/Units/UnitsPage.razor`, `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/Program.cs`, `RecipeManager.UI/Features/Account/Shared/UiAuthenticationStateProvider.cs`, `RecipeManager.UI/Shared/Components/PageHeading.razor` | Establishes the implementation conventions and existing integration points. |
| Updated endpoint routes, DTOs, validators, and integration-test coverage | `RecipeManager.API/Features/Units/**`, `RecipeManager.API/Features/Validation/UnitValidationExtensions.cs`, `RecipeManager.Tests/CoreApi/Units/**` | Confirms the current unit API implements the approved request/response shapes, reference-unit rules, and delete validation consumed by this UI slice. |
| No UI/component test project or browser-test harness exists; only API and architecture test projects are present | `RecipeManager.Unit.Tests/*.csproj`, `RecipeManager.Tests/*.csproj`, `RecipeManager.Architecture.Tests/*.csproj` and the `RecipeManager.UI` project tree | Prevents inventing automated UI test infrastructure. |

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| `GET /api/units` | Approved `maintain-global-unit-groups-contracts.md`; `RecipeManager.API/Features/Units/Query/GetAllUnits/` | `GetAllUnitsCollectionResponse`, `GetAllUnitsResponse`, `CollectionActionDto`, `ItemActionDto` | Load Weight, Volume, and Quantity sections and action availability; each row includes its conversion factor. |
| `GET /api/units/{unitId}` | Approved `maintain-global-unit-groups-contracts.md`; `RecipeManager.API/Features/Units/Query/GetUnitById/` | `GetUnitByIdResponse`, `ItemActionDto` | Load a complete edit modal from a row action; `Group` is returned as its friendly string. |
| `POST /api/units` | Approved `maintain-global-unit-groups-contracts.md`; `RecipeManager.API/Features/Units/Command/CreateUnit/` | `CreateUnitRequest`, `CreateUnitResponse` | Add a unit, including promotion to the group's reference when no other reference exists. |
| `PUT /api/units/{unitId}` | Approved `maintain-global-unit-groups-contracts.md`; `RecipeManager.API/Features/Units/Command/UpdateUnit/` | `UpdateUnitRequest` | Edit a unit, demote/promote reference status, and update affected factors through ordinary edits. No replacement-reference call is used. |
| `DELETE /api/units/{unitId}` | Approved `maintain-global-unit-groups-contracts.md`; `RecipeManager.API/Features/Units/Command/DeleteUnit/` | No request DTO; `ValidationProblem` when deletion is rejected | Delete an eligible unit and display a rejected reference/in-use reason. |

## Backend gaps
- None identified. The current endpoint and DTO changes align with the approved contract for the fields, reference transitions, and delete validation used by this UI slice.

## Scope
- Admin-only `/admin/units` page and existing admin navigation entry.
- One list workflow root that owns loading, error, empty, create/edit modal, delete, refresh, and success state.
- Three responsive catalog sections: Weight, Volume, and Quantity. Wide layout uses same-width tables; narrow layout uses stacked rows/cards rather than horizontal-only interaction.
- Shared ordinary create/edit modal. It exposes `Name`, `ShortName`, `PluralName`, `PluralShortName`, `Group`, `IsReferenceUnit`, and `ConversionFactor`, with server `ValidationProblem` errors shown by field and a form-level message for unmapped failures.
- Action icons use visible tooltips and localized `aria-label` text. Actions still follow returned `CanAdd`, `CanEdit`, and `CanDelete`; backend authorization remains authoritative.
- No separate replacement-reference workflow, endpoint, or cross-group conversion editor.

## File structure
```text
RecipeManager.UI/
├── Program.cs [modify] — register the Recipe API base address and scoped `UnitsApiClient` while preserving the identity API client setup.
├── Shared/Navigation/UiRoutes.cs [modify] — add the single `AdminUnits` route constant.
├── Layout/MainLayout.razor [modify] — use `UiRoutes.AdminUnits` for the existing admin Units navigation entry.
├── Features/Units/UnitsPage.razor [modify] — keep `/admin/units`, require the Admin role, localize page metadata, and render `UnitsView`.
├── Features/Units/UnitsView.razor [create] — list workflow root; own API calls, group mapping, loading/empty/load-error state, dialogs, submit/delete errors, success feedback, and refresh.
├── Features/Units/Components/UnitGroupTable.razor [create] — present one Weight/Volume/Quantity section with consistent columns, responsive narrow layout, reference status, factor, and accessible edit/delete icon actions.
├── Features/Units/Components/UnitDialog.razor [create] — presentation-only full-width/small responsive modal for shared create/edit fields, field errors, submitting state, and callbacks.
├── Features/Units/Models/UnitListItemViewModel.cs [create] — UI row model including friendly group, reference state, factor, and item actions.
├── Features/Units/Models/UnitFormModel.cs [create] — modal values matching the approved request fields, with no `PrimaryUnit`.
├── Features/Units/Shared/UnitsApiClient.cs [create] — typed Recipe API transport, bearer-token attachment from `UiAuthenticationStateProvider`, approved DTO mapping, safe status/error interpretation, and get/create/update/delete operations.
└── Resources/Features/Units/UnitsPage.resx [create] — localized title, group names, labels, buttons, state text, accessible icon names, success text, and known validation/delete messages.
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Make the admin Units route a shared `UiRoutes.AdminUnits` constant and retain its existing navigation; give the page Admin authorization, localized metadata, and a `UnitsView` host without moving workflow code into the page. | `RecipeManager.UI/Shared/Navigation/UiRoutes.cs`; `RecipeManager.UI/Layout/MainLayout.razor`; `RecipeManager.UI/Features/Units/UnitsPage.razor`; `RecipeManager.UI/Resources/Features/Units/UnitsPage.resx`; `RecipeManager.UI/Features/Units/UnitsView.razor` | - | R-06, AC-44 |
| U-2 | Register a Recipe API typed client without changing identity client behavior. Add approved-contract UI DTOs, mappings to `UnitListItemViewModel`/`UnitFormModel`, bearer-token attachment, cancellation, transport error interpretation, and ValidationProblem extraction in `UnitsApiClient`. Do not define a reference-replacement method. | `RecipeManager.UI/Program.cs`; `RecipeManager.UI/Features/Units/Shared/UnitsApiClient.cs`; `RecipeManager.UI/Features/Units/Models/UnitListItemViewModel.cs`; `RecipeManager.UI/Features/Units/Models/UnitFormModel.cs` | U-1 | AC-45, AC-46, R-06 |
| U-3 | Implement list loading through GET-all, group rows by the returned friendly `Group`, always render Weight/Volume/Quantity sections in that order, and show per-section empty state plus page loading/load-error/retry states. Respect collection/item action flags and use common-width tables on wide screens and stacked row cards on phones. Add localized, accessible action names and keep `ConversionFactor` and `IsReferenceUnit` presentation independent of cross-group conversion. | `RecipeManager.UI/Features/Units/UnitsView.razor`; `RecipeManager.UI/Features/Units/Components/UnitGroupTable.razor`; `RecipeManager.UI/Features/Units/Models/UnitListItemViewModel.cs`; `RecipeManager.UI/Resources/Features/Units/UnitsPage.resx` | U-2 | AC-24, AC-44, R-26 |
| U-4 | Use the ordinary POST/PUT modal for add and edit. GET-by-id fills edit; expose only the seven approved fields and display field-level ValidationProblem messages plus a form-level error. Preserve form values on failure, reset submitting state on every exit, close/refresh only after success, show localized create/update success, and keep modal controls touch-friendly/full-width on phones. Server validators remain authoritative; no `PrimaryUnit` control or duplicated reference-unit endpoint is planned. | `RecipeManager.UI/Features/Units/UnitsView.razor`; `RecipeManager.UI/Features/Units/Components/UnitDialog.razor`; `RecipeManager.UI/Features/Units/Models/UnitFormModel.cs`; `RecipeManager.UI/Features/Units/Shared/UnitsApiClient.cs`; `RecipeManager.UI/Resources/Features/Units/UnitsPage.resx` | U-2, U-3 | AC-45, R-06, R-26 |
| U-5 | Exercise reference changes only through the ordinary edit modal: demote the current reference with PUT, refresh, then edit another unit to promote it; allow further normal edits to update each affected factor. Surface the returned at-most-one-reference validation while retaining the dialog and entered values. Do not add automatic batch mutation or a replacement UI. | `RecipeManager.UI/Features/Units/UnitsView.razor`; `RecipeManager.UI/Features/Units/Components/UnitDialog.razor`; `RecipeManager.UI/Features/Units/Shared/UnitsApiClient.cs`; `RecipeManager.UI/Resources/Features/Units/UnitsPage.resx` | U-4 | AC-24, AC-46, R-26 |
| U-6 | Gate delete by returned action, show a localized confirmation, call DELETE from the list root, keep the list unchanged on rejection, and display the mapped approved reference/in-use reason. On success, show localized success and reload the catalog. Unexpected/transport errors receive a separate localized generic error, not raw diagnostics. | `RecipeManager.UI/Features/Units/UnitsView.razor`; `RecipeManager.UI/Features/Units/Shared/UnitsApiClient.cs`; `RecipeManager.UI/Resources/Features/Units/UnitsPage.resx` | U-2, U-3 | AC-47, R-26 |

## Test plan
No UI/component test harness exists. Do not add a test project or browser framework for this plan; perform these checks as manual browser verification.

| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser verification | Admin sees the Units page; regular user has no admin navigation/action path. Verify `/admin/units` authorization fallback for both roles. | R-06 | U-1 |
| Manual browser verification | While GET-all is pending, loading appears; all three groups appear in fixed Weight/Volume/Quantity order; each section handles zero rows; retry recovers from load failure; name, factor, and reference columns align consistently on desktop and remain usable as stacked rows/cards on phone. | AC-24, AC-44, R-26 | U-3 |
| Manual browser verification | Row edit/delete icons and Add have localized accessible names/tooltips and appear only when returned action flags permit them; verify keyboard focus and phone tap targets. | AC-44, R-06 | U-3 |
| Manual browser verification | Add and edit open the same ordinary modal with exactly the seven approved fields and no Primary Unit/reference-replacement control. Server 400 errors appear at fields and as a summary, values remain, submitting resets, and valid POST/PUT closes the modal, announces success, and refreshes. | AC-45, R-26 | U-4 |
| Manual browser verification | Edit the current reference to `IsReferenceUnit = false` with PUT, then promote another unit in a later ordinary edit; also edit factors independently. Attempt a second active reference and verify the returned validation prevents it without clearing form values. Confirm a group may remain with none. | AC-24, AC-46, R-26 | U-5 |
| Manual browser verification | Delete a reference and an in-use unit; each rejected request keeps the row and shows its mapped returned reason. Delete an eligible unit, verify success feedback and refreshed list; verify generic transport-error feedback does not expose diagnostics. | AC-47 | U-6 |

## Risks and open questions
- The backend changes have been reviewed against the approved contract in the current worktree; run the existing CoreApi Units tests before UI integration to catch regressions.
- The existing UI has only a generic identity-API `HttpClient` and no shared authenticated HTTP handler. U-2 must preserve identity calls and attach `UiAuthenticationStateProvider.AccessToken` only to the Recipe API client; the exact bearer-header helper is an implementation choice within the planned API client, not a new shared infrastructure contract.
- The approved contract supplies server validation, but Unit validators are internal to `RecipeManager.API`; the UI has no referenced shared Unit validator. The planned form therefore maps server `ValidationProblem` responses and does not duplicate backend uniqueness, precision, reference-count, or delete-in-use rules.
- No product requirement defines an automatic multi-edit transaction, automatic factor recalculation, a reference-replacement dialog, or a specific success notification duration; the plan intentionally omits all of them.
- No open questions remain for this UI slice.

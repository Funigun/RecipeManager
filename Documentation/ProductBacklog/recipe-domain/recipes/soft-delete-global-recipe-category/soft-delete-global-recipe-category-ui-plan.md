---
status: draft
story: Documentation\ProductBacklog\recipe-domain\recipes\soft-delete-global-recipe-category\soft-delete-global-recipe-category-ui-us.md
depends_on: [Documentation\ProductBacklog\recipe-domain\recipes\soft-delete-global-recipe-category\soft-delete-global-recipe-category-contracts.md]
---
# UI plan: Soft-delete a global recipe category (UI)

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Target Story | `Documentation\ProductBacklog\recipe-domain\recipes\soft-delete-global-recipe-category\soft-delete-global-recipe-category-ui-us.md` — Ownership and scope, Lifecycle behavior, AC-1–AC-4 | Defines admin-only availability, confirmation, unchanged assignments, refresh, success announcement, and failure recovery. |
| Approved contract | `Documentation\ProductBacklog\recipe-domain\recipes\soft-delete-global-recipe-category\soft-delete-global-recipe-category-contracts.md` — status, Endpoints, DTOs, Request validation, Error cases | Defines the bodyless DELETE request, route, `204` success, expected failures, and required catalog refresh. |
| Blazor architecture | `.github\instructions\blazor.instructions.md` — sections 2–6 | Sets slice-root orchestration, component boundaries, API result handling, localization, and responsive/accessibility expectations. |
| Existing recipe-category UI | `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\ListRecipeCategoryCatalogView.razor`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\Components\RecipeCategoryCatalogTable.razor`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\Models\RecipeCategoryCatalogItemViewModel.cs`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\Shared\RecipeCategoryCatalogApiClient.cs`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\Shared\RecipeCategoryCatalogApiContracts.cs`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\Shared\RecipeCategoryCatalogApiPolicies.cs`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\ListRecipeCategoryCatalogView.resx` | Reuse the current admin catalog, its permission DTO, list workflow, paging/filter state, API result pattern, and localization. |
| Existing dialog and authorization | `RecipeManager.UI\Shared\Components\ConfirmationDialog.razor`; `RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\ListRecipeCategoryCatalogPage.razor` | Confirms the app dialog style and existing Admin page boundary. The generic confirmation dialog closes on confirmation, so it cannot meet the required stay-open-on-failure behavior without a feature dialog. |
| Existing API catalog and endpoint code | `RecipeManager.API\Features\RecipeCategories\RecipeCategoriesGroup.cs`; `RecipeManager.API\Features\RecipeCategories\Query\GetRecipeCategoryCatalog\GetRecipeCategoryCatalogEndpoint.cs`; `RecipeManager.API\Features\RecipeCategories\Query\GetRecipeCategoryCatalog\GetRecipeCategoryCatalogQuery.cs` | Confirms the catalog route already exposes `CanSoftDelete` and the category route. No recipe-category DELETE endpoint implementation was found. |
| UI test infrastructure | `RecipeManager.UI` and test-project file discovery | No UI/component test harness was found; verify UI behavior with manual browser checks rather than claiming automated component tests. |

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| `GET /api/recipe-categories` (existing catalog query with status, name, sort, page, and page-size parameters) | `RecipeManager.API\Features\RecipeCategories\Query\GetRecipeCategoryCatalog\GetRecipeCategoryCatalogEndpoint.cs`; current UI client | `GetRecipeCategoryCatalogResponse`, including item `Status` and `Actions.CanSoftDelete` | Existing catalog load and post-success refresh in `ListRecipeCategoryCatalogView`. |
| `DELETE /api/recipe-categories/{categoryId}` | Approved contract, Endpoints; the contract marks this endpoint New | Route `Guid categoryId`; no body or response DTO; success is `204 No Content` | Catalog soft-delete action through `RecipeCategoryCatalogApiClient`, after confirmation. |

## Backend gaps
- The approved contract defines `DELETE /api/recipe-categories/{categoryId}`, but no Recipe Categories soft-delete endpoint implementation was found. UI mutation wiring depends on that endpoint returning the contracted `204` and errors. Keep the dependent integration task blocked until backend delivery; do not add another route or infer a response DTO.

## Scope
Extend only the existing Admin recipe-category catalog at `/admin/recipe-categories`. Add a soft-delete action for catalog items whose API-provided `CanSoftDelete` capability is true. Show an app-styled, localized dialog that names the selected category and has confirm/cancel actions. Keep API orchestration, request state, refresh, and success announcement in the catalog view; the dialog is a focused presentation component. Preserve the current filter and `PageState`; do not add category operations, filters, routes, or navigation.

Reuse the current catalog loading, empty, and error presentation. Keep mutation state separate from catalog load state. On mutation failure, retain the loaded catalog and keep the dialog open with a localized retry/cancel path. On success, refresh the current catalog query and announce success through an accessible status message. Keep the existing feature-specific filter and shared `PageState`; no additional filter or workflow model is needed. The operation has no form, so no UI validator is needed.

## File structure
```text
RecipeManager.UI\Features\Recipes\Categories\ListRecipeCategoryCatalog\
├── ListRecipeCategoryCatalogView.razor [modify] — Own selected-category and mutation workflow state, open the dialog, call the API, refresh on success, and announce success.
├── ListRecipeCategoryCatalogView.resx [modify] — Add localized success and operation-policy messages.
├── Components\
│   ├── RecipeCategoryCatalogTable.razor [modify] — Render an accessible soft-delete action only when the item permits it; forward selection to the root.
│   ├── SoftDeleteRecipeCategoryDialog.razor [create] — Present category name and confirm/cancel; remain open after a failed callback and allow retry.
│   └── SoftDeleteRecipeCategoryDialog.resx [create] — Localize dialog title, prompt, confirm, and cancel text.
├── Models\
│   └── RecipeCategoryCatalogItemViewModel.cs [modify] — Map the existing `CanSoftDelete` API action capability.
└── Shared\
    ├── RecipeCategoryCatalogApiClient.cs [modify] — Send the contract-defined DELETE request and map `204` success to the existing UI result shape.
    └── RecipeCategoryCatalogApiPolicies.cs [modify] — Localize mutation success/failure policy, including authorization, not-found, validation, network, and unexpected errors.
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Map the existing `CanSoftDelete` capability to the item view model and show an accessible action only for eligible active rows. Preserve the current admin page authorization and disable actions while catalog or mutation work is active. | `RecipeCategoryCatalogItemViewModel.cs`; `RecipeCategoryCatalogTable.razor` | - | AC-1 |
| U-2 | Add a focused localized confirmation dialog that identifies the selected category and offers confirm and cancel. Cancel closes without invoking the mutation; keep dialog presentation separate from catalog workflow. | `SoftDeleteRecipeCategoryDialog.razor`; `SoftDeleteRecipeCategoryDialog.resx`; `ListRecipeCategoryCatalogView.razor` | U-1 | AC-1, AC-2 |
| U-3 | **Blocked by backend gap BG-1.** Connect confirmation to the contracted DELETE operation via the catalog API client and operation policy. On success refresh the current catalog and announce success; on failure leave catalog data unchanged and dialog open for retry or cancel. | `ListRecipeCategoryCatalogView.razor`; `ListRecipeCategoryCatalogView.resx`; `RecipeCategoryCatalogApiClient.cs`; `RecipeCategoryCatalogApiPolicies.cs`; `SoftDeleteRecipeCategoryDialog.razor` | U-2; BG-1 (backend endpoint implementation) | AC-3, AC-4 |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser verification | Sign in as Admin; verify only an active category with `CanSoftDelete` has the action. Open it and verify the dialog names that category and exposes accessible confirm/cancel controls. | AC-1 | U-1, U-2 |
| Manual browser verification | Cancel the dialog; verify it closes, the category remains active, and no DELETE request is sent. | AC-2 | U-2 |
| Manual browser verification | After BG-1 is delivered, confirm a category; verify the contracted DELETE succeeds, the same catalog query refreshes with the row inactive, and a screen-reader-visible success status is announced. | AC-3 | U-3 |
| Manual browser verification | After BG-1 is delivered, simulate a mutation failure; verify the catalog row remains unchanged, the dialog remains open, the localized error appears, and retry/cancel remains available. | AC-4 | U-3 |

## Risks and open questions
- BG-1 is an implementation dependency, not an open contract decision: the approved contract already fixes the route, success response, and failure shapes. U-3 and its end-to-end checks remain blocked until the backend endpoint is available.
- No UI/component test harness was found, so automated component coverage is not planned; use the browser checks above.

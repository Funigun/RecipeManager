---
description: 'Instructions for the Blazor UI architecture'
applyTo: '**/RecipeManager.UI/**/*.razor,**/RecipeManager.UI/**/*.cs,**/RecipeManager.UI.Blazor/**/*.razor,**/RecipeManager.UI.Blazor/**/*.cs'
---

# Blazor UI Instructions

## Architecture

- Keep the chosen hosting/rendering model; do not move server-only concerns into reusable or client-side components. Inspect existing UI infrastructure before adding to it; do not assume a service or component exists.
- Organize by module, aggregate, and action, not API boundary. Use action-specific pages and slice roots; do not combine Create/Read/Edit API workflows behind a mode parameter.
- Pages own routes, layout, authorization, localized title, and root rendering. Slice roots own loading, API calls, validation, workflow state, errors, authorization, and post-action navigation.
- Compose roots from focused presentation components. Children receive data, display state, and callbacks; they do not load data, call APIs, navigate, or choose operations.
- A child action/list component may own the presentation and open/close lifecycle of a confirmation dialog embedded in its UI. It calls the root through callbacks; the root retains action eligibility, stale-item checks, API calls and policies, mutation request state, and refresh. Preserve root-owned busy/disabled state while the dialog is open. Keep dialog components in the slice's `Components/`. Avoid both monolithic views and trivial component splits.
- Share forms only when fields and validation match. A shared Create/Read/Edit form may use mode for presentation only; Read is read-only and has no submit action. Keep action-specific forms/models separate when behavior or validation differs.
- Name folders for slices/actions; only routed components end in `Page`. Keep roots beside their pages, slice-specific resources beside their owners, and reusable clients/contracts/routes/components in `Shared/`. Use `Components/` and `Models/` only as needed. Register services per module.
- Keep shared models only when their meaning and lifecycle match. Use feature-specific filter state; separate draft from applied values when an Apply action exists. Derive state where possible instead of storing duplicate flags. Use `PageState` for paged UI and derive `TotalPages` from `TotalCount` and `PageSize`.

Use this as a naming reference, not a scaffold to create for every slice:

```text
Features/
└── {Module}/
    ├── DependencyInjection.cs
    ├── Shared/                              ← module-wide UI primitives, if needed
    └── {Aggregate}/
        ├── {Aggregate}Page.razor            ← aggregate entry page, if applicable
        ├── {Aggregate}View.razor            ← entry slice root, if applicable
        ├── Components/                      ← entry slice parts, if needed
        ├── Models/                          ← entry slice models, if needed
        ├── Shared/                          ← clients, contracts, routes, if shared
        ├── Create{Aggregate}/
        │   ├── Create{Aggregate}Page.razor
        │   ├── Create{Aggregate}View.razor
        │   ├── Components/
        │   └── Models/
        └── Edit{Aggregate}/
            ├── Edit{Aggregate}Page.razor
            ├── Edit{Aggregate}View.razor
            ├── Components/
            └── Models/
```

## Forms and validation

- Use `MudForm` with a UI-owned FluentValidation validator adapted through `BaseValidator<TModel>`. Set it as `Validation` and call `Validate()` before submit. Do not use forms for simple filters.
- Keep UI validators separate from API validators. Before changing form models or validators, use the table of contents to read only the relevant section of `Documentation/MVP/Domain.md`; do not load the full document for a single-feature task, and reuse a section already in context. Mirror applicable request constraints, but do not infer missing constraints or defaults; the API and domain remain authoritative.
- Keep validation errors in the form. Map API errors through `ApiResult<T>.ValidationErrorsFor(...)` and localized UI text; forms receive errors as parameters and do not call APIs.

## API clients and request handling

- Keep clients focused on HTTP/resource operations and exchange API contract DTOs: accept request contracts and return response contracts through `ApiResult<T>`. Shared infrastructure owns transport, authentication, and error mapping. API clients must not depend on UI view models. Slice roots map response contracts through slice-owned view-model factories such as `FromResponse`; do not map fields inline in Razor markup or share view models across features. Keep UI code independent of backend implementation and domain layers.
- Use `ApiRequestExecutor` for all UI API calls. It owns busy-state cleanup, exception handling/logging, session expiry, snackbars, and request-state rendering. Do not add API `try/catch`, HTTP status switches, exception lists, or cleanup-only `finally` blocks in slice roots.
- Let transport, network, timeout, malformed JSON, and cancellation exceptions reach the executor. Preserve user cancellation without snackbars.
- Keep load state in `ApiLoadState<T>` rendered by `ApiLoadContent`; use separate `ApiRequestState` for mutations so failures preserve loaded content and form state. Reset submitting state on success and failure.
- Put operation-specific messages, validation fields, display mode, and recovery policy in a feature `ApiOperationPolicy`. Keep shared policy code generic. The slice root still decides navigation, closing dialogs, refresh, reset, and stale-item replacement.
- Use request-state-free executor calls for transient actions. Use the global snackbar provider for transient results; reserve inline load/form errors for states needing recovery or corrected input. Never show raw exception or server diagnostics.

## Actions, navigation, and presentation

- Use `MudIconButton` in table/compact-list action cells, with localized `MudTooltip` and `aria-label`. Use visible-text `MudButton` for primary page/form actions.
- Use Material icons `Edit`, `DeleteOutline` (soft delete), `Restore`, `DeleteForever` (permanent delete), `Add`, `Save`, and `Cancel`.
- Confirm soft delete, permanent delete, and restore with `Shared/Components/ConfirmationDialog`, setting its matching `ActionKind`. Do not create another confirmation dialog for these actions. Edit needs no confirmation by default. Keep action availability tied to API capabilities and current state; confirmation does not replace authorization.
- `ConfirmationDialog` owns submit progress and inline confirmation errors. If a child owns its presentation, pass root callbacks for beginning the action, confirming through the root API workflow, and clearing pending state when the dialog closes.
- Define aggregate routes once in shared route definitions and reuse them. Add a navigation service only for real workflow behavior.
- Keep application text in `.resx` beside its owning component; use that component as `IStringLocalizer<T>` marker. Localize UI-owned text and user-facing errors, but keep user/domain data untranslated unless requirements call for it. Components receive ready-to-display data and do not load translations. Resolve translation/fallback behavior at the data boundary; make completeness and missing-translation behavior explicit in translation-management UI. Use stable IDs/codes—not translated labels—for authorization.
- Support desktop and phone layouts in one workflow. Use cards or compact actions when tables fail on narrow screens; use stacked forms, touch-friendly actions, full-screen phone dialogs, and no hover-only actions.

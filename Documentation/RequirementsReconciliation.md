# Requirements Reconciliation

This document reconciles:

- `Documentation/MVP/Specification.md`
- `Documentation/MVP/Domain.md`
- approved context decisions, PRDs, User Stories, contracts, and UI plans under `Documentation/ProductBacklog`

No conclusion in this document changes approved scope. Items below need review before requirements, domain documents, stories, or implementation are changed.

## Scope clarification

Password recovery is in scope.

The initial UI setup provides Profile navigation but does not implement the Profile feature. Profile will be one separate view containing account details, password change, and sign-in email change; recovery remains an unauthenticated feature.

Email is split by responsibility:

- Shared email infrastructure owns reliable asynchronous delivery, provider integration, retry, and observability.
- Registration, password recovery, and email change own when email is needed, recipient, semantic template, template content/variables, and user-visible outcome.
- Concrete features do not prescribe the queue, worker, storage, or provider.
- Initial templates are code-owned; admin template management is out of scope.

## Gaps and conflicts

| Severity | Topic | Gap or conflict | Reconciliation | Suggested slice |
|---|---|---|---|---|
| Resolved | Password recovery | Password recovery is required by the MVP, but the initial login/registration UI slice did not include it. | Recovery is a separate feature slice. It extends the shared authentication dialog with an email-only request action; a dedicated, time-limited, single-use link opens a reset-password form. | Identity API + recovery UI |
| High | Account/profile UI | MVP accounts require email change and authenticated password change. Initial UI backlog covers sign-in, registration, navigation, Profile access, and logout, but not the Profile feature. | Profile is one view that displays username and active email and contains inline password-change and email-change workflows. It shows pending email and verification status; neither workflow gets a separate page. Recovery remains an independent unauthenticated flow. Create Profile UI stories after the API contracts are ready. | UI: Profile |
| Resolved | Recipe nutrition | Complete Recipe nutrition was mandatory in Domain but the incomplete-total rule looked like normal missing-data behavior. | Recipe nutrition is mandatory and complete. Daily totals become incomplete only for incomplete or invalid planned data; this is defensive behavior, not a valid Recipe state. | Recipe nutrition model — resolved |
| Resolved | One-serving nutrition basis | Recipe nutrition has a stated basis amount and unit, but its relation to Recipe output and servings was implicit. | The nutrition basis unit must convert to the Recipe output unit. One-serving nutrition is calculated proportionally from `OutputAmount / NumberOfServings` relative to the converted basis amount. | Recipe nutrition calculation — resolved |
| Resolved | Ingredient and recipe category catalogs | Category capabilities were treated as possible separate product domains. | Ingredient-category management belongs under Ingredients, Recipe-category management belongs under Recipes, and shopping-list categories belong under Shopping Lists. Add stories within those feature contexts; no separate category domain is needed. | Domain-owned category stories — resolved |
| Resolved | Unit conversion semantics | Factor type, direction, reference value, replacement, and delete-in-use behavior were unresolved or inconsistent. | `ConversionFactor` is decimal with at most 2 decimal places and means `1 current unit = factor reference units`; conversion to reference multiplies by the factor. The reference factor is exactly `1`. Replacement must reprice other units, and units in use cannot be deleted. | Units: conversion contract — resolved |
| Resolved | Reference-unit factor | The unit contract allowed a reference factor other than `1`. | Reference-unit factor is fixed to `1`; admin override is removed. | Units: conversion formula — resolved |
| Resolved | Recipe output amount | It was unclear whether every Recipe required a physical output amount. | Every Recipe requires `OutputAmount` for all saved servings. One serving is `OutputAmount / NumberOfServings`; a preparation Recipe's output unit must convert to the prepared Ingredient's primary unit. | Recipe output model — resolved |
| Resolved | Recipe field traceability | Domain defined detailed Recipe fields while the redesign backlog covered only changed behavior. | Recipes PRD and `Documentation/MVP/Domain.md` now record the current implementation baseline for title, description, media, difficulty, servings, ingredients, categories, sections, steps, and nutrition. New stories are needed only for behavior that changes, especially output-based nutrition calculation and Dish association. | Recipe detail backlog — resolved |
| Resolved | Dish/recipe cardinality | A Dish may have alternative Recipes, and one Recipe must not prepare multiple Dishes. | One Dish may have zero or more alternative Recipes; each Recipe belongs to at most one Dish. Meal planning selects one associated Recipe. | Dishes relationship contract — resolved |
| Resolved | Conversion-factor precision | `ConversionFactor` needed an exact storage/API precision. | Use decimal with at most 2 decimal places. | Units: decimal precision — resolved |
| Resolved | Shopping-list Dish wording | Shopping-list rules say a planned Dish with no selected Recipe is listed as a Dish, while associated Recipes require a selection. | “No selected Recipe” means the Dish has no associated preparation Recipe in a valid plan. If associated Recipes exist, missing selection is invalid plan data and is handled as an error. | Dish planning terminology — resolved |
| Medium | Identity User Stories | The identity-management PRD contains email infrastructure and feature outcomes, but separate executable User Story files do not exist. | Split the work into one shared email-infrastructure story and separate stories for password recovery, password change, and verified email change. Recovery UI needs request and reset-form stories. Profile UI can use one shell story with inline password-change and email-change workflows, plus their API-dependent behavior. | Identity and Profile stories |
| Resolved | Dish constraints | Dish name and image URL validation were unresolved. | Name is required with maximum 250 characters. Image URL is required, valid, and has maximum 2,000 characters. | Dish API contract — resolved |
| Resolved | Cookbook nesting | Maximum Cookbook Category nesting depth was unresolved. | Cookbook categories may nest to depth 5, including the root-level category. | Existing cookbook behavior — resolved |
| Resolved | Shopping-list category order | Per-user persisted category order was unnecessary and its position representation was unresolved. | Admins define the default integer position. Users choose default, alphabetical, or category item-count ordering for the current generated view; the choice is not persisted. | Shopping-list ordering — resolved |
| Medium | Identity security mechanics | Email provider, verification/recovery-token lifetimes, retry limits, retention, and detailed security controls remain open. | Keep shared infrastructure separate from concrete account features. Close these implementation decisions during identity technical design; do not put them in each feature PRD. | Email infrastructure + identity security design |
| Resolved | Initial UI setup | UI backlog and implementation were inconsistent about Sign in/Register placement: the implementation and later accepted decision use public-header actions rather than hero actions. | The UI decisions, PRDs, Stories, plans, and `MVP/UI-Specification.md` now record the accepted public-header behavior. The initial shell is implemented; complete Profile/account-management and detailed feature-section work remain separate. | Initial UI setup — implemented |

## Reconciled areas

The following areas substantially match across the MVP documents and ProductBacklog:

- Registration and sign-in remain available, with existing Regular/Admin roles retained.
- Account self-service applies only to the authenticated user's own account.
- Admin account, role, and permission management is outside scope.
- Account closure and personal-data deletion are outside scope.
- Global and private ingredients, optional private-to-global mapping, primary units, and mapped conversions align.
- Ingredient classification categories are separate from shopping-list categories.
- Referenced ingredients are archived, remain valid in existing Recipes, and cannot be added to new Recipes.
- Units and standard catalogs are global and admin-maintained.
- Meal planning uses one date-only plan per user per day and Dish entries assigned to global meal categories.
- Meal-category names are trimmed and case-insensitively unique across active and soft-deleted entries. Categories support soft-delete, restore, and reference-safe hard-delete; soft-deleted categories remain in existing plans but cannot be selected for new entries.
- Multiple Dishes may share one meal category, and each entry represents one serving.
- A Dish with associated Recipes uses exactly one selected preparation Recipe when planned.
- Shopping lists are generated on demand and not persisted.
- Direct Recipe selection uses saved amounts; plan-based selection scales by planned servings divided by saved serving count.
- Preparation ingredients expand recursively and scale by prepared output amount.
- Available conversions normalize amounts; unavailable conversions preserve original units and stay separate.
- Recipe sharing, visibility, permissions, and independent copies remain out of scope.
- Cookbook behavior is unchanged.
- The redesigned data set starts from a clean database; obsolete test data does not need migration.
- Shared email infrastructure is separate from concrete identity features. Features own semantic email purpose, recipient, template, variables, copy, and outcome; infrastructure owns provider integration, delivery, retry, and observability.
- Email templates are code-owned initially, while admin template management is out of scope.
- Password recovery is an independent identity feature with a focused authentication-dialog entry and dedicated reset-password form; it does not depend on a complete Profile view.
- Password recovery uses the same neutral request response for known and unknown email addresses, and recovery links are time-limited and single-use.
- One Dish supports zero or more alternative Recipes so the same Dish can have different preparation-specific nutrition.
- Every Recipe has mandatory complete nutrition and total output for all saved servings.
- Recipe nutrition basis must convert to Recipe output; nutrition for one serving scales from `OutputAmount / NumberOfServings`.
- Unit conversion uses `1 current unit = factor reference units`; the reference factor is exactly `1`.
- Categories are capabilities of their consuming domains, not separate product domains.
- Dish name is limited to 250 characters and image URL to 2,000 characters.
- Cookbook categories have maximum nesting depth 5.
- Shopping-list category position is admin-defined; user ordering modes are non-persisted presentation choices.

## Suggested delivery split

1. **Close product decisions**
   - No unresolved Point 1 decisions remain.

2. **Build shared email infrastructure**
   - Semantic email request contract.
   - Reliable asynchronous delivery.
   - Provider abstraction, retry, terminal-failure handling, and observability.
   - Code-owned template rendering.
   - Provider, retry, retention, and security mechanics.

3. **Complete identity features**
   - Password recovery API and semantic template.
   - Authenticated password change.
   - Verified sign-in email change and semantic template.
   - Feature-specific token rules and email content.

4. **Initial UI setup — implemented**
   - Landing page shell and public-header account actions.
   - Shared sign-in/registration dialog.
   - Role-specific layouts and navigation.
   - Logout and post-sign-in destinations.
   - Detailed feature-section content and complete Profile/account-management UI remain separate work.

5. **Add recovery UI separately**
   - Password-recovery entry in the shared authentication dialog.
   - Email-only recovery request.
   - Dedicated reset-password form and invalid/expired/used-link states.

6. **Add Profile UI separately**
   - One Profile view showing username and active sign-in email.
   - Inline password-change workflow.
   - Inline email-change workflow with pending email and verification status.
   - No dedicated password-change or email-change pages.

7. **Cover missing domain contracts**
   - No unresolved Recipe field traceability remains.
   - Dish association and validation.
   - Ingredient- and Recipe-domain category stories.
   - Shopping-list default position and view-order behavior.

## Review decision

Each High and Medium item should have one explicit outcome before dependent implementation begins:

- accept as documented;
- resolve by changing the requirement;
- confirm as existing unchanged behavior; or
- defer to a named later slice.

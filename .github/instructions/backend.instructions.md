---
description: 'Instructions for the RecipeManager backend API feature architecture'
applyTo: '**/RecipeManager.API/**/*.cs'
---

# Backend API Instructions

## Architecture and slices

- Follow the existing .NET Minimal API and vertical-slice architecture; do not introduce a different hosting, mediator, or persistence pattern unless asked. Keep HTTP in endpoints, use cases in handlers, domain rules in the model, and persistence behind `IAppDbContext`.
- Organize by domain and operation. Keep each endpoint, input/command or query, response, handler, and policy together; split files only for size or reuse. Keep handlers focused on one use case.
- Define shared routes/builders on the domain group and reuse them. Inspect nearby code instead of assuming helpers or infrastructure exist.

```text
Features/
└── <Domain>/
    ├── <Domain>Group.cs
    ├── Command/
    │   └── <Operation>/
    │       ├── <Operation>Endpoint.cs
    │       ├── <Operation>Command.cs
    │       └── <Operation>Policies.cs       # when needed
    └── Query/
        └── <Operation>/
            ├── <Operation>Endpoint.cs
            ├── <Operation>Query.cs
            └── <Operation>Policies.cs        # when needed
```

## Endpoints and handlers

- Implement `IEndpoint` with `MapStandardGet`, `MapStandardPost`, `MapStandardPut`, or `MapStandardDelete`. Keep endpoints thin: bind inputs, build a command/query, invoke its handler, and return a typed result. Include the group route/tag, stable name, description, auth policy, success/problem responses, and correct status/location.
- Translate `Result<T>` with `ToHttpResult`; return direct typed results when no error translation is needed. Keep route templates and resource URL builders on the group.
- Map transport DTOs to domain types at the handler boundary and use domain methods/factories for changes. Inject only needed services. Pass `CancellationToken` to async validation and data access.
- Use async EF queries, ownership filters, `AsNoTracking()` for reads, focused projections, and existing paging/sorting helpers. Queries do not save; commands save via `IAppDbContext.SaveChangesAsync` only after checks pass. Use established errors such as `NotFoundError`.

## Validation and authorization

- Use FluentValidation and `BaseValidator<T>` where applicable; reuse `Features/Validation`. Keep validators and policies beside the operation, inject `IValidator<TRequest>`, and map failures with `ToValidationError`.
- Before changing domain fields, DTOs, or validators, use the table of contents in `Documentation/MVP/Domain.md` and read only relevant sections; reuse sections already in context. This document governs fields, ownership, relationships, and invariants. Do not invent constraints or initial values.
- Apply constraints at the correct layer: request validators for input feedback, domain behavior/`IDomainModelValidator<T>` for invariants, and EF configuration for database-enforceable rules.
- Require endpoint authentication and use `IAuthorizationPolicy<T>` for domain authorization. Never rely on UI visibility or request-supplied ownership. Generally check authorization → required existence/ownership → validation → mutation/save; authorize before revealing existence when required. Scope user-owned queries.

## Domain and persistence

- Use navigations, not public FK properties; configure shadow FKs where needed. Keep cross-aggregate references as relationships. Identity users are not EF navigations.
- Use existing entity and strongly typed ID patterns. Back aggregate `IReadOnlyList<T>` collections with private fields and configure EF field access. Map value objects as owned types.
- Add `IEntityTypeConfiguration<T>` under `Persistance/Configuration`. Match domain requiredness, lengths, precision, enums, uniqueness, checks, relationships, and delete behavior. Enforce database rules in EF and domain behavior where applicable; identify application-only invariants.
- Generate migrations from the current model and keep snapshots in sync; do not hand-edit generated migrations or snapshots.

## Discovery and checks

- Endpoint discovery uses assembly-based `MapEndpoints`; do not map endpoints manually. Register handlers as scoped in the existing location; use assembly registration for validators/policies.
- For behavior changes, update dependent API contracts/tests. Build the API and run the narrowest relevant tests; verify route/contract/auth/results, cancellation, ownership, validation, and no writes before checks.
- For domain refactors, also build architecture tests, confirm current features compile against the target model and a clean database can be created from migrations, and preserve the Units → Ingredients → Recipes/Dishes → MealPlan dependency direction.
- Keep endpoints free of obsolete package data, ingredient-level nutrition, and old recipe-list meal-plan fields.

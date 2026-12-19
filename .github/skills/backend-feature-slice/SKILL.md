---
name: backend-feature-slice
description: Implement a backend vertical feature slice in RecipeManager.API using the Units feature conventions.
---

# Backend feature slice

Implement or restructure a backend feature in `RecipeManager.API/Features`. Follow the Units slice and existing `IAppDbContext`, `Result<T>`, endpoint, authorization, and FluentValidation patterns.

## Before editing

- Read `.github/instructions/backend.instructions.md`; follow its scoped lookup of the relevant `Documentation/MVP/Domain.md` section and reuse it if already in context.
- Enforce domain rules at the right layer: request feedback in FluentValidation, invariants in domain behavior or `IDomainModelValidator<T>`, and database rules in EF configuration. Do not infer missing constraints or initial values.
- Use established patterns or reversible defaults for low-risk choices and report them. Ask only when a missing choice blocks correctness or materially changes product behavior, data, security, or architecture.

## Feature layout

Keep each operation together in this layout; do not create unused folders:

```text
Features/<Domain>/
  <Domain>Group.cs
  Command/<Operation>/
    <Operation>Endpoint.cs
    <Operation>Command.cs
    <Operation>Policies.cs        # when authorization or validation policies are needed
  Query/<Operation>/
    <Operation>Endpoint.cs
    <Operation>Query.cs
    <Operation>Policies.cs        # when authorization or validation policies are needed
```

Keep an operation's request, response, and handler together unless size or reuse justifies separate files.

## Endpoint file

Implement `IEndpoint` with `MapEndpoint` followed by a private static handler. Use the standard route helpers and metadata:

```csharp
public sealed class GetThingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<GetThingResponse>(ThingsGroup.Route, Handle)
                 .WithName("GetThings")
                 .WithTags(ThingsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy");
    }

    private static async Task<Ok<GetThingResponse>> Handle(
        [FromServices] GetThingQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        GetThingResponse response = await queryHandler.Handle(cancellationToken);
        return TypedResults.Ok(response);
    }
}
```

Bind inputs, construct the command/query, call its handler, and translate `Result<T>` with `ToHttpResult`. Match route, authorization, HTTP results, and documented problems to the operation.

## Command/query file declaration order

In an operation file, declare input DTOs, command/query, internal projections, response/mapping, then handler. Omit unused wrappers; pass `CancellationToken` to async validation and data access.

## Handler check and execution order

For commands targeting an existing entity, check in this order:

1. Authorization; return `AuthorizationError` when denied.
2. Load the target entity; return `NotFoundError` when absent.
3. Validate the input; convert failures with `BaseValidator<T>.ToValidationError`.
4. Apply the change and persist only after all checks pass.

Create: authorize, validate, create, save. Delete: authorize, load/check, delete, save. Queries must enforce ownership and return not-found when needed. Never mutate or save before checks pass.

## Policy file

When needed, keep authorization (`IAuthorizationPolicy<T>`) and validation (`IValidator<T>`, usually `BaseValidator<T>`) separate; declare authorization first. Register them using feature conventions. Runtime order is authorize → required not-found check → validate.

## Verification checklist

- Check route, request/response, authorization, HTTP results, and handler check order.
- Build the API and run the narrowest relevant feature tests.

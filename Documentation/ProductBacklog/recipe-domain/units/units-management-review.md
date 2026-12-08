# Units Management Review

## Validation constants and messages

**Status: Review pending.** This note records the validation-design discussion. It does not approve a global rule.

### Integer constants

The numeric limits in `UnitDomainValidator` are the subject to align on: unit name, short name, plural name, and plural short name maximum lengths. FluentValidation should use the same integer constants as the domain validator so the API and domain cannot enforce different limits.

### Validation message placement

Message ownership is still undecided. These options were discussed:

1. Keep fixed messages inside reusable validation extensions. This is simple when every caller should show the same message.
2. Keep a message parameter on an extension and pass the text at the policy call site. This keeps operation-specific wording visible beside the policy rule.
3. Store shared messages as constants in the extension class or in a separate message-constants file. This avoids repeating strings, but adds a central owner and indirection.

An earlier suggestion was to keep generic shared-rule messages with the extension and policy-specific messages with the policy. That was a recommendation, not an agreed decision. The main agreement so far was about sharing the **integer length constants**, not where messages should live.

### Current implementation to review

The current worktree adds message constants to `UnitDomainValidator` and uses them from the API validation extensions and create/update policies. This was an implementation choice made before message placement was agreed; review it before treating it as the intended pattern.

The short-name behavior was separately clarified: a short name remains optional, but an explicitly supplied blank value should be rejected. The domain validator and API validation were adjusted to match that choice.

## Decision needed

Before making a broader validation rule, decide whether messages should be:

- defined by each reusable extension,
- supplied by each policy, or
- centralized as shared message constants (and, if so, where they belong).

Keep the integer length constants and the validation-message placement decision as separate concerns.

---
name: create-prd
description: Promote an approved `.work/<id>/decisions.md` (from grill-me) into a ProductBacklog context with `decisions.md` and a high-level `prd.md` story map. Use when the user says "create PRD" or after grill-me is approved. Writes requirements only; never plans or writes code. Refuses to run on a non-approved decisions file.
---

# Create PRD

Convert resolved decisions into a product requirements document and promote the approved requirements into `Documentation/ProductBacklog`. The PRD says **what and why**, never **how**. It maps likely user stories at a high level; `prd-to-items` works with the user later to define story behavior and acceptance criteria. `domain-designer` may use the PRD to update an explicitly named target-domain document; planning skills consume it later.

## Before writing

1. Locate `.work/<id>/decisions.md` (ask for `<id>` if unknown). If missing or `status` is not `approved`, stop and suggest `grill-me`.
2. Determine the ProductBacklog destination:
   - Existing related context: update `Documentation/ProductBacklog/<Domain>/<Context>/` or `Documentation/ProductBacklog/<Context>/`.
   - New context: ask for the domain and context paths; do not create a domain or context hierarchy silently.
3. Copy the approved decisions file to `<context>/decisions.md`. Keep its IDs and approval status unchanged.
4. Read `.github\copilot-instructions.md`, and relevant code to align terminology and to fill the "Impact on existing system" section.
5. If `<context>/prd.md` exists, update it instead of overwriting; keep IDs stable.

## Rules

- Invent nothing. Record unresolved product or domain decisions in **Open questions** and return to `grill-me` when they block approval. Leave story-level fields, UI interactions, and other detailed behavior for `prd-to-items` to resolve with the user.
- Keep each PRD scoped to the feature or context represented by its decisions. Reference cross-context requirements and their owning PRDs instead of combining separate contexts into one PRD.
- Every domain rule and scope constraint must appear in the PRD. Group domain rules under concise model/category headings that follow the decisions document; do not put domain rules in a table. Keep the approved `decisions.md` as the source for interaction-level decisions that are not repeated in the high-level PRD; `prd-to-items` must consult it during story preparation.
- Give each domain rule a stable ID (`R-01`), a short title, its relevant entities, and source decision IDs; mark approved assumptions as assumptions. Keep each rule concise and use nested bullets when it contains distinct statements.
- Keep existing `R-` and `AC-` IDs stable when updating an approved PRD. Never reuse or renumber them. Preserve existing approved acceptance criteria when maintaining a legacy PRD unless the user asks to revise them.
- For new PRDs, do not create `AC-` criteria for candidate stories. `prd-to-items` gathers and writes concrete acceptance criteria with the user.
- Use concise candidate story cards. Each card names one likely user outcome, its actor, a short value statement, and related `R-` rules. Split candidates when actors or independently demonstrable outcomes differ; don't combine unrelated behavior just because it concerns the same model.
- For entity-management contexts, list likely separate candidates for browsing/listing, creating, editing, and each approved lifecycle action (such as archive, restore, or permanent delete). Include only operations supported by the decisions; leave their detailed behavior and the final story boundaries for `prd-to-items` to confirm with the user.
- Story cards are a high-level map, not finalized backlog requirements. Do not specify field-by-field behavior, filtering, sorting, pagination, UI interaction patterns, confirmations, navigation, validation/error details, or API contracts. Do not decide whether a detail view is part of a list story or separate; leave that to story preparation with the user.
- Keep **UI and UX needs** concise and context-local. Give only broad screen/flow context that is already established. Do not make an exhaustive screen inventory or infer behavior from design references. Leave lower-level interaction details for story preparation or optional prototyping.
- Keep the PRD story format lightweight and consistent. Reference related `R-` rules rather than repeating their full text. Do not use the detailed work-item templates in `.github/templates/user story/` in the PRD; `prd-to-items` chooses those later.
- Put deferred, scope, transition, and cross-cutting requirements that have no user outcome under **Product constraints (not user stories)**. Keep existing `AC-` IDs and reference the related `R-` rules when updating a legacy PRD.
- Do not invent field constraints, error behavior, security policy, or workflow mechanics. Record unresolved product decisions under **Open questions and assumptions**; leave detailed story behavior for `prd-to-items`.
- No implementation detail: no class names, endpoints, table schemas or task breakdowns.
- Use the glossary from `decisions.md` and the existing domain terms.

## Output: `Documentation/ProductBacklog/.../<Context>/`

The promoted context contains the canonical `decisions.md` and `prd.md`. `.work/<id>/` is only the raw interview source and is not read by later skills.

```markdown
---
status: draft            # draft | approved
topic: <topic>
source: decisions.md
---
# <Title>

## 1. Summary
<2-3 sentences: problem and desired outcome.>

## 2. Goals and non-goals
- Goals:
- Non-goals:

## 3. Users and permissions
| Role | Can | Cannot |
|------|-----|--------|
| <role> | <ul><li><capability></li><li><capability></li></ul> | <ul><li><restriction></li></ul> |

## 4. Domain rules
### <Model or category from decisions.md>
- **R-01 — <short rule title>** *(Entities: <entities>; Source: D-01, D-02)*
  - <Concise rule statement>
  - <Additional distinct rule statement, if needed>

## 5. Candidate user stories
Each candidate has one actor and likely outcome. These are story candidates, not detailed requirements; `prd-to-items` will confirm the story set and gather behavior with the user.

### US-01 — <likely user outcome>
As a <role>, I want <capability> so that <value>.

**Related domain rules:** R-01, R-02

### Product constraints (not user stories)
- <Deferred, scope, transition, or cross-cutting requirement without a distinct user outcome>

**Related domain rules:** R-03

## 6. UI and UX needs
<Broad screen and flow context for this PRD. Reference candidate stories; include only established role differences and states. Leave field-level and interaction details for story preparation or optional prototyping.>

## 7. Non-functional requirements
<Security, performance, availability, data retention, hosting or Azure constraints.>

## 8. Impact on existing system
<Affected features, data migration, breaking changes, refactoring needed.>

## 9. Open questions and assumptions

## 10. Documentation targets
<Existing release/context domain and Documentation/ADR files to update, and what changes. Name the exact path; do not propose a new parallel documentation hierarchy.>
```

## Finishing

1. Show a short summary: counts of rules, candidate stories, product constraints, plus open questions.
2. Ask for approval. On approval set `status: approved`; requested changes are applied and re-shown.
3. When the PRD names a domain-document update, suggest `domain-designer`; otherwise suggest `prd-to-items` directly. If it names ADR updates, handle those separately from domain design.

## Do not

- Run on non-approved decisions.
- Write plans, tasks or code.
- Silently resolve gaps or contradictions.

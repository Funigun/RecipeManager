---
status: ready
depends_on: []
---
# Archive or delete ingredients according to their recipe use

As a user, I want to remove unused ingredients and archive ingredients still used by recipes so that existing recipes remain valid.

## Ownership and scope
- The lifecycle rule applies to global and private ingredients referenced by recipe ingredient entries.

## Lifecycle behavior
- An ingredient referenced by a recipe ingredient entry is archived when removed from active use; existing references remain valid, and it cannot be added to new entries.
- An ingredient may be permanently deleted once no recipe ingredient entries reference it.

## Acceptance criteria
- **AC-32:** Given a global or private ingredient is referenced by a recipe ingredient entry, when it is removed from active use, then it is archived rather than permanently deleted; existing recipe references remain valid, and the archived ingredient cannot be added to new recipe ingredient entries. When no recipe ingredient entries reference the ingredient, it may be permanently deleted.

## Traceability
- Acceptance criteria: AC-32
- Domain rules: R-38

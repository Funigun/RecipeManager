---
status: ready
depends_on: []
---
# Archive or delete private ingredients according to their recipe use

As a user, I want to remove unused private ingredients and archive private ingredients still used by recipes so that existing recipes remain valid.

## Ownership and scope
- This Story covers private ingredients only. Global ingredient lifecycle behavior is covered by the separate Global Ingredient Stories.
- Users manage only their own private ingredients.

## Lifecycle behavior
- A private ingredient referenced by a recipe ingredient entry is archived when removed from active use; existing references remain valid, and it cannot be added to new entries.
- A private ingredient may be permanently deleted once no recipe ingredient entries reference it.

## Acceptance criteria
- **AC-32 (Private Ingredient scope):** Given a private ingredient is referenced by a recipe ingredient entry, when it is removed from active use, then it is archived rather than permanently deleted; existing recipe references remain valid, and the archived ingredient cannot be added to new recipe ingredient entries. When no recipe ingredient entries reference the private ingredient, it may be permanently deleted.

## Traceability
- Acceptance criteria: AC-32 (Private Ingredient scope; Global Ingredient behavior is covered by the new Global Ingredient Stories)
- Domain rules: R-38

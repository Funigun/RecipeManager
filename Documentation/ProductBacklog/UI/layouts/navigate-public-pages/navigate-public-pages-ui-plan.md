---
status: draft
story: Documentation/ProductBacklog/UI/layouts/navigate-public-pages/navigate-public-pages-us.md
---
# UI plan: Navigate public pages

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Shared authentication entry | `Documentation/ProductBacklog/UI/login-registration/choose-authentication-form/choose-authentication-form-us.md`, AC-01, AC-02 and AC-04: public-header actions select a mode in the shared dialog and legacy URLs do not open it. | The public navigation Story explicitly relies on the shared dialog behavior. |
| Account action and feature anchors | `Documentation/ProductBacklog/UI/landing-page/explore-landing-page/explore-landing-page-us.md`, AC-02 and AC-04: account actions open the dialog and Features navigation takes visitors to feature sections. | Defines where public account entry and Features navigation lead. |
| Public navigation rule | `Documentation/ProductBacklog/UI/layouts/prd.md`, R-04: base layout provides Home, Features, Sign in, and Register. | Supplies the approved public navigation model. |

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| None | This Story concerns public links and landing-page dialog entry; the dialog's form workflows consume identity APIs in separate Stories. | — | — |

## Backend gaps
- None identified.

## Scope
Public branch of `RecipeManager.UI/Layout/MainLayout.razor`, Home/Features navigation, and the public-header actions for the shared authentication dialog. Preserve Blazor WebAssembly and existing responsive desktop/mobile navigation patterns.

## File structure
```text
RecipeManager.UI/
├── Layout/MainLayout.razor [modify] — Home/Features public navigation and authentication actions
└── wwwroot/css/design-system.css [modify] — responsive desktop/mobile navigation styling
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Expose Home, Features, Sign in, and Register in desktop and mobile public navigation. Features targets the named landing-page section. | `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/wwwroot/css/design-system.css` | — | AC-01 |
| U-2 | Connect public-header Sign in and Register actions to the shared dialog in their corresponding modes; do not navigate to separate auth pages. | `RecipeManager.UI/Layout/MainLayout.razor` | U-1; dialog behavior from `choose-authentication-form` | AC-01 |
| U-3 | Verify responsive navigation and active/focus states without adding separate public routes. | `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/wwwroot/css/design-system.css` | U-1, U-2 | AC-01 |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser/UI | Base/public layout shows Home, Features, Sign in, and Register actions. | AC-01 | U-1 |
| Manual browser/UI | Public-header Sign in/Register actions open the shared dialog in the matching mode, without changing to `/login` or `/register`. | AC-01 | U-2 |
| Manual browser/UI | Features navigation moves to feature sections; mobile navigation exposes the same public destinations. | AC-01 | U-1, U-3 |
| Manual accessibility/responsive | Public navigation works on phone/desktop and is keyboard-operable. | AC-01 | U-3 |

## Risks and open questions
- The target specifies public Home and Features but not additional public destinations; do not add About or authentication links.
- Dialog error behavior is specified in the registration/sign-in Stories and remains an open product decision there.
- No UI localization resources or localization registration currently exist, while the Blazor instructions require resource-backed application text. Decide the resource setup before adding localized navigation labels.

# MVP UI Specification

This document describes the visual and interaction guidance for the MVP. Product capabilities and domain behavior are defined in [Specification.md](Specification.md). Detailed design tokens remain in the [UI mockup design reference](../../RecipeManager.UI/Mockups/design.md).

## Design principles

- Keep recipe and ingredient information organized, readable, and quick to scan while cooking.
- Use a bright, warm kitchen aesthetic with botanical colors, natural accents, food photography, and restrained shadows.
- Prioritize touch-friendly controls and legibility at arm's length.

## Approved application shell

The initial UI setup is implemented and applies these navigation rules:

- The public layout provides Home and Features navigation.
- Sign in and Register are public-header actions. Both open one shared authentication dialog in the selected mode; `/login` and `/register` are not supported.
- The landing page presents the product hero and labeled placeholder sections for Dishes, Recipes, Cookbooks, Meal Plan, and shared units and categories. Detailed feature content and component designs are separate work.
- Signed-in regular users can navigate to Dishes, Recipes, Ingredients, Cookbooks, Meal Planner, and Profile. Dishes is the default post-sign-in destination.
- Administrators receive the regular-user navigation plus Admin Panel. The Admin Panel is their default post-sign-in destination and retains the administration sidebar.
- Both signed-in layouts provide Logout.
- The Profile navigation entry belongs to the application shell. The Profile feature itself is separate from initial UI setup.

## Profile and authenticated account UI

The Profile feature uses one view:

- Display the signed-in account holder's username and active sign-in email.
- Change password within a Profile section or inline workflow; do not add a separate password-change page.
- Change sign-in email within a Profile section or inline workflow; do not add a separate email-change page.
- While a replacement email is awaiting verification, show the pending address and verification status.
- Keep the current sign-in email displayed as active until the replacement is verified.
- Password recovery remains an unauthenticated flow and is not part of Profile.

## Password recovery UI

Password recovery is a separate feature slice that extends the shared authentication dialog:

- Sign-in and registration modes provide a password-recovery action.
- Recovery mode asks for the account email address only.
- Submitting recovery always shows the same neutral completion message for known and unknown email addresses.
- The recovery email contains a dedicated, time-limited link.
- That link opens a dedicated set-password form outside the shared authentication dialog.
- A successful reset confirms completion and provides a route back to sign-in.
- Expired, invalid, or already-used links show a failure state and allow a new recovery request.
- This flow does not require the complete Profile/account-management view.

## Feature UI requirements and ownership

- `Specification.md` owns product capabilities and domain behavior. This document owns shared shell, visual, responsive, and cross-feature UI rules.
- Put feature-level UI context in the owning ProductBacklog PRD's **UI and UX needs** section when one exists. Put approved, testable visible behavior in the acceptance criteria of the related User Story.
- Keep each Story focused on a user outcome, not a screen or frontend layer. Create a UI-focused Story only when the approved PRD defines an independently demonstrable user outcome; do not create one Story per screen by default.
- Before UI planning, the relevant Story criteria must define the user's role and entry point, main flow and visible outcomes, and relevant loading, empty, validation, submission-error, success, and confirmation states.
- Criteria must also cover responsive behavior and needed accessibility behavior. Use the shared rules below; record any unresolved material requirement as an open question instead of guessing.
- When a response includes action capability DTOs, use their action flags to guide UI visibility or enabled state. They do not replace backend authorization.
- A UI plan maps approved Story criteria and the API contract to implementation work; it does not add requirements.
- Prototypes are optional and help resolve unclear flows. Treat unapproved details as proposals. After approval, record the resulting requirements in the owning PRD and Story; a mockup alone is not a requirement.

## Responsive layout

- **Mobile (< 768px):** Use a four-column layout, 1rem margins and gutters, edge-to-edge ingredient rows, and bottom-positioned primary actions.
- **Tablet (768px–1023px):** Use an eight-column layout and support split views with ingredients alongside scrollable preparation steps.
- **Desktop (≥ 1024px):** Use a twelve-column layout, 3rem margins, and a content width capped at 1320px.

## Visual system

- Use the colors and surface tokens in the design reference for light and dark surfaces, text, actions, and status indicators.
- Use Outfit for display and heading typography and Plus Jakarta Sans for body text and numerical values.
- Use clear elevation and rounded surfaces to distinguish cards, active steps, dialogs, and cooking controls without harsh shadows.
- Use botanical green for primary actions and positive states; use warm spice accents for active cooking and timer actions.

## Component guidance

- **Recipe cards:** Use prominent food photography, cook-time and difficulty indicators, and dietary badges where applicable.
- **Ingredient lists:** Use large touch targets (at least 44px high), interactive checkboxes, and clear measurement controls.
- **Recipe steps:** Use numbered steps with a distinct active state and readable instructions.
- **Cookbooks:** Present collections as customizable binders or covers with a title, recipe count, and recipe previews.
- **Cook mode:** Provide a high-contrast, full-screen cooking view with enlarged instructions, ingredient callouts, and gesture-friendly previous/next controls.
- **Timers:** Render recognized time references as interactive controls that can start a countdown.
- **Actions:** Distinguish primary, secondary, and active timer/cook-mode actions through color and shape.
- **Confirmation dialogs:** Use a shared, app-styled dialog for destructive actions; do not use browser-native confirm or prompt dialogs.

## Interaction details described by the design reference

- Ingredient checklists mark completed items with a check and strikethrough.
- A segmented control switches ingredient measurements between Metric and Imperial.
- Inline timer controls open a dockable countdown with audio-visual cues.
- Cook mode enables screen wake-lock by default.

These interactions are design-reference proposals; confirm their MVP product scope against [Specification.md](Specification.md) before implementation.

## Open UI decisions

- Resolve differences between the design reference's token values and its prose descriptions before treating either as canonical.
- Resolve feature-specific flows and accessibility requirements in the relevant Story before approving its UI plan. Do not assume an accessibility conformance level that has not been approved.

The Profile feature and detailed designs for the landing-page feature sections remain separate UI work. Password recovery is in MVP scope and is defined above as a separate slice that extends the authentication dialog.

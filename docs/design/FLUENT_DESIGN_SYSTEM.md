# Fluent-Inspired Design System

## Intent

Use Windows 11 Fluent Design as a visual reference while retaining the clarity and directness of Windows Phone. Materials must support content, never compete with it.

## Surface roles

- **Canvas:** Mica-inspired tonal background with subtle depth.
- **Base surface:** stable opaque or near-opaque surface for primary content.
- **Elevated surface:** cards and tiles with restrained separation from the canvas.
- **Overlay surface:** selective Acrylic-inspired treatment for transient panels, menus, and command surfaces.
- **Interactive surface:** clear pressed, focused, selected, and disabled states.

Blur and translucency are progressive enhancements. Every surface must remain readable with an opaque fallback.

## Geometry and spacing tokens

Use dp for Android design specifications.

| Token | Initial value | Use |
|---|---:|---|
| Spacing base | 4dp | foundational spacing increment |
| Component gap | 8dp | related controls and tile internals |
| Screen gutter | 16dp | standard horizontal page inset |
| Control radius | 14dp | buttons and compact controls |
| Card/tile radius | 20dp | standard tiles and cards |
| Major surface radius | 24dp | large sheets and major surfaces |
| Minimum touch target | 48dp | all primary interactive targets |
| Primary action height | 56dp | prominent touch actions |

Treat these as initial design tokens; validate against real device density, typography, and content.

## Color

Define semantic roles rather than hard-coding colors into components:
- Background / Canvas
- Surface / Surface Elevated
- Surface Overlay
- Primary / On Primary
- Secondary / On Secondary
- Accent
- Text Primary / Secondary / Disabled
- Outline / Divider
- Success / Warning / Error / Info

Provide complete light and dark palettes. Check contrast for text, icons, focus indicators, and disabled states. Accent color must not be the only carrier of meaning.

## Typography

Use a Segoe UI / Fluent-inspired typographic character where available, with platform-appropriate fallbacks. Establish semantic styles for display, title, section heading, body, label, caption, and numeric glanceable data. Preserve hierarchy through weight, spacing, and line length rather than excessive font-size jumps.

Support system font scaling and avoid clipping multi-line labels.

## Iconography

Use a consistent Fluent-inspired family with coherent stroke weight, optical sizing, and filled/outlined state pairing where useful. Icons supplement labels; avoid ambiguous icon-only actions unless the symbol is widely understood and has an accessible label.

## Motion

- Short, purposeful, interruptible transitions.
- Motion communicates hierarchy, continuity, and state changes.
- Avoid long choreography for routine actions.
- Respect reduced-motion preferences.
- Avoid continuous decorative animation and unnecessary tile refreshes.
- Use consistent easing and duration tokens once prototype testing establishes them.

## Accessibility

- Minimum 48dp touch targets.
- Strong contrast in both themes.
- TalkBack labels and meaningful traversal order.
- Support large fonts, display scaling, keyboard and switch access where feasible.
- No hover-only actions, tiny cascading menus, or stylus-only controls.
- Visible focus and pressed states.

## Performance and fallback

- Never require blur for readability.
- Prefer tonal overlays over expensive real-time blur on constrained devices.
- Reduce material effects and motion under low-power conditions.
- Avoid excessive shadows and nested layers.

# Core Wireframes

Low-fidelity structural wireframes for the first mobile prototype. These describe hierarchy and interaction, not final pixel styling.

## 1. Home — default

```text
┌──────────────────────────────┐
│  09:41       Tue, 18 Dec      │
│  Good morning                 │
├──────────────────────────────┤
│  [ Search apps and content ]  │
├──────────────────────────────┤
│  FAVORITES              Edit  │
│  ┌────────────┐ ┌───────────┐ │
│  │ Phone      │ │ Calendar  │ │
│  │            │ │ Today     │ │
│  └────────────┘ └───────────┘ │
│  ┌──────────────────────────┐ │
│  │ Weather / glance widget  │ │
│  └──────────────────────────┘ │
│  DAILY                        │
│  ┌────────────┐ ┌───────────┐ │
│  │ Photos     │ │ Music     │ │
│  └────────────┘ └───────────┘ │
│                               │
│       Home Search Apps Edit   │
└──────────────────────────────┘
```

The dock is floating and contextual. Home content scrolls behind/above it with sufficient bottom inset.

## 2. Home — edit mode

```text
┌──────────────────────────────┐
│  Arrange your Home            │
│  [ Select ]        [ Done ]   │
├──────────────────────────────┤
│  FAVORITES                    │
│  ┌────────────┐ ┌───────────┐ │
│  │ Tile       │ │ Tile      │ │
│  │  ↕ drag    │ │  ↕ drag   │ │
│  └────────────┘ └───────────┘ │
│  [ placement preview area ]   │
│                               │
├──────────────────────────────┤
│  [ Add ] [ Resize ] [ Group ] │
│  [ Undo ]             [ Done ]│
└──────────────────────────────┘
```

Long press enters edit mode. Dragging shows a placement preview. Resize is explicit; never rely on an undiscoverable gesture alone.

## 3. App Library — alphabetical

```text
┌──────────────────────────────┐
│  Apps                         │
│  [ Search apps ]              │
├──────────────────────────────┤
│  A                            │
│  App One                      │
│  App Two                      │
│  B                            │
│  Browser                      │
│  C                            │
│  Camera                       │
│                               │
│  Alphabet index               │
│       Home Search Apps Edit   │
└──────────────────────────────┘
```

Alphabetical list is the default; an adaptive icon grid may be offered as a preference.

## 4. Search — focused

```text
┌──────────────────────────────┐
│  [ Search apps and more   × ] │
│  Recent                       │
│  App results                  │
│  Settings results             │
│  Supported content results    │
│                               │
│                               │
├──────────────────────────────┤
│          On-screen keyboard   │
└──────────────────────────────┘
```

Search is keyboard-aware. Results remain available when the keyboard is dismissed. Providers are permission- and API-bounded.

## 5. Quick Panel / Notifications

Use distinct launcher-owned surfaces for supported shortcuts and notification access. Clearly label unavailable permissions and unsupported controls. Never imitate a privileged Android system panel in a way that suggests unsupported control.

## 6. App Switcher

Present recent app cards with clear app identity and a direct return action. Reflect only task information available through supported Android APIs. Do not claim arbitrary force-stop capability.

## 7. Customize Studio

```text
┌──────────────────────────────┐
│  Customize                    │
│  [ Live preview frame ]       │
├──────────────────────────────┤
│  Appearance                  >│
│  Experience                  >│
│  Layout                      >│
│  Materials                   >│
│  Icons                       >│
│  Gestures                    >│
│  Accessibility               >│
├──────────────────────────────┤
│       [ Cancel ] [ Apply ]    │
└──────────────────────────────┘
```

Experience switching changes presentation while preserving user content and core behavior. Provide a preview and a clear apply/cancel path.

## Primary interaction flows

1. Home → tap tile → launch destination → system Back returns to launcher.
2. Home → long press → edit mode → drag/resize → undo or Done.
3. Home → Search entry or swipe down → Search → select result.
4. Home → swipe up or Apps dock destination → App Library.
5. Customize → preview experience pack → apply → verify content remains intact.

## Gesture arbitration

- Swipe up on Home: App Library.
- Swipe down on Home: Search.
- Long press a tile: edit mode.
- Android Back and system edge navigation take priority.
- Every essential gesture action also has a visible control.

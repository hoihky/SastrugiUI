---
title: Sastrugi design tokens
order: 40
---

SastrugiUI separates **palette** (theme-specific colors), **semantic tokens** (stable public names), **visual presets** (control chrome), and **legacy aliases** (pre-rename resource keys and style classes).

## Naming (public brand: Sastrugi)

| Layer | Path / ID | Purpose |
|-------|-----------|---------|
| **Brand** | `sastrugi` style classes, `Sastrugi*` brushes | Public API — use in apps and docs |
| **Theme resources** | `Themes/SastrugiDark/` | Palettes, themed dictionaries, control templates |
| **Default preset** | `Presets/ContentFirstDark/` (`SastrugiPresetIds.ContentFirstDark`) | Content-first dark primitives (pill buttons, immersive surfaces) |
| **Studio preset** | `Presets/ForgeEmber/` (`SastrugiPresetIds.ForgeEmber`) | Charcoal + ember IDE chrome (6–10px radii, compact density) |
| **Legacy shims** | `Themes/Sastrugi/` | Redirects old `avares://…/Themes/Sastrugi/…` URIs |
| **Legacy brushes** | `SastrugiLegacyBrushAliases.axaml` | `Spotify*` keys → `SastrugiPalette*` (deprecated) |
| **Legacy classes** | `spotify*` | Aliased in primitives; use `sastrugi*` in new code |

See [rename-strategy.md](rename-strategy.md) for migration notes.

## Layering

```text
Themes/SastrugiDark/SastrugiPalette.{Dark|Light|HighContrast}.axaml  →  SastrugiPalette* slots
        ↓
SastrugiResources.Themed.axaml + SastrugiResources.Variant.axaml
        ↓
SastrugiTokens.axaml + SastrugiDensityTokens.axaml  →  Sastrugi* semantic brushes, spacing, density
        ↓
SastrugiLegacyBrushAliases.axaml  →  Spotify* brush aliases (backward compatible)
        ↓
Presets/ContentFirstDark/…  →  LOB control styles (default)
Presets/ForgeEmber/…         →  Studio / IDE styles (opt-in; own palette + density/radius)
```

Load order for the default preset is in `SastrugiResources.Themed.axaml`, included by **`ContentFirstDark.axaml`** (via `Themes/SastrugiTheme.axaml`). ForgeEmber uses `ForgeEmber.Resources.Themed.axaml` instead.

Set `Application.RequestedThemeVariant` to `Dark`, `Light`, or `HighContrast` to swap palette brush sets within a preset. See [ForgeEmber theme](forge-ember.md).

## C# API

| Type | Purpose |
|------|---------|
| `SastrugiPresetIds` | Preset identifiers (`ContentFirstDark`) |
| `SastrugiPaletteKeys` | Resource key names for palette slots |
| `SastrugiTokenKeys` | Resource key names for semantic tokens |
| `SastrugiTokenUris` | `avares://` URI for `SastrugiTokens.axaml` |
| `SastrugiPresetUris` | `Theme` (default), `ContentFirstDark`; use `RequestedThemeVariant` for Light / HC |
| `SastrugiThemeClasses` | Style class names (`sastrugi`, `sastrugi-primary`, …) |
| `SastrugiThemeUris` | App style includes (`Theme`, `ContentFirstDark`, `ThemeWithData`, …) |
| `ISastrugiColorPalette` | Strategy contract; `SastrugiDarkColorPalette`, `SastrugiLightColorPalette`, `SastrugiHighContrastColorPalette` |
| `SastrugiContrast` | WCAG contrast helpers (used by palette unit tests) |
| `SastrugiThemeVariants` | `SastrugiThemeVariants.HighContrast` custom variant for `RequestedThemeVariant` |
| `SastrugiDensity` / `SastrugiDensityKeys` | Comfortable vs compact control metrics |
| `SastrugiTokenKeys.Motion` | Shared duration keys for enter/exit transitions |
| `SastrugiMotionDurations` / `ISastrugiMotionAnimator` | C# motion helpers used by dialog, snackbar, sheet, navigation |
| `SastrugiResourceKeys` | Obsolete-friendly aliases over `SastrugiTokenKeys.Brush` |

## XAML

**Recommended (default Sastrugi theme):**

```xml
xmlns:sastrugi="https://sastrugiui.dev"
<Application sastrugi:SastrugiThemeProperties.AccentOverride="#1ED760">
  <Application.Styles>
    <StyleInclude Source="avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiTheme.axaml" />
  </Application.Styles>
</Application>
```

**Explicit preset include:**

```xml
<StyleInclude Source="avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ContentFirstDark/ContentFirstDark.axaml" />
```

**With data controls (grid, filter):**

```xml
<StyleInclude Source="avares://SastrugiUI.Data/Themes/SastrugiTheme.WithData.axaml" />
```

**Code:**

```csharp
SastrugiTheme.Apply(application, new SastrugiThemeOptions { AccentColor = Color.Parse("#1ED760") });
SastrugiTheme.Apply(application, new SastrugiThemeOptions { Density = SastrugiDensity.Compact });
```

Constants: `SastrugiTheme.IncludeUri`, `SastrugiPresetUris.ContentFirstDark`, `SastrugiThemeUris.Theme`, `SastrugiThemeUris.ThemeWithData`.

**On controls:** `Classes="sastrugi sastrugi-primary"` (legacy `spotify` classes still styled).

**Resources:** `{DynamicResource SastrugiTextPrimaryBrush}` (legacy `{DynamicResource SpotifyTextPrimaryBrush}` still works).

## Typography (`SastrugiUI.Fonts`)

1. Register fonts before the app starts:

```csharp
AppBuilder.Configure<App>()
    .ConfigureSastrugiFonts(); // Inter + embedded Noto Sans SC
```

2. Theme preset merges `SastrugiTypographyResources.axaml` (Inter / Noto stacks on `SastrugiFontFamilyUi` / `SastrugiFontFamilyTitle`).
3. Use role classes: `sastrugi-section-title`, `sastrugi-body`, `sastrugi-button-label-upper`, `sastrugi-nav-link-bold`, etc. (see `SastrugiTypographyClasses`).

## Motion tokens

Durations live in `SastrugiTokens.axaml` (`SastrugiMotionDurationFast`, `Enter`, `Exit`, …) and are consumed by:

- `SastrugiDialogHost` — scrim fade + dialog scale
- `SastrugiSnackbarHost` — slide-up enter / fade exit
- `SastrugiSheetHost` — bottom sheet slide
- `SastrugiNavigationView` — content cross-fade on selection change

Override durations in a merged resource dictionary if your product needs slower or faster motion.

## High contrast / forced colors

- Set `RequestedThemeVariant` to `SastrugiThemeVariants.HighContrast` for the WCAG-oriented palette.
- `SastrugiFeedbackBorderThickness` increases to **2** in the HighContrast theme dictionary (dialogs, snackbars, sheets).
- `SastrugiFocusRingThickness` increases to **3** for stronger keyboard focus rings.
- `SastrugiScrimBrush` is palette-driven (no hard-coded overlay hex).

See [legacy-sunset.md](legacy-sunset.md) for Spotify alias removal timeline.

## Extending palettes

1. Add or adjust `Themes/SastrugiDark/SastrugiPalette.*.axaml` with the same `SastrugiPaletteKeys` slots (keep `SastrugiPaletteContrastTests` passing).
2. Register the palette in `SastrugiResources.Themed.axaml` `ThemeDictionaries` if adding a new variant.
3. Extend semantics in `SastrugiTokens.axaml` only when adding new cross-theme roles.

Visual reference for the ContentFirstDark preset: `src/SastrugiUI.Themes.Sastrugi/DESIGN.md` (internal content-first dark spec).

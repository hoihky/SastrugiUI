---
title: Rename strategy (Sastrugi brand)
order: 100
---

## Goals

1. **Public brand** is **Sastrugi** — style classes (`sastrugi`), semantic brushes (`Sastrugi*`), packages (`SastrugiUI.*`).
2. **Internal paths** describe what they are, not a third-party product.
3. **Backward compatibility** — old `Themes/Sastrugi/` URIs and `Spotify*` resource keys keep working via shims.

## Layout (current)

```text
SastrugiUI.Themes.Sastrugi/
  Themes/
    SastrugiTheme.axaml                    ← public entry (unchanged URI)
    SastrugiDark/                          ← palettes, resources, control templates
      SastrugiPalette.{Dark,Light,HighContrast}.axaml
      SastrugiResources.*
      SastrugiLegacyBrushAliases.axaml     ← was SastrugiSpotifyLegacyResources
      Controls/
      Presets/
        ContentFirstDark/
          ContentFirstDark.axaml      ← default visual preset
          SastrugiPreset.Primitives.axaml
          SastrugiPreset.Focus.axaml
    Sastrugi/                              ← legacy redirects only (do not add new files here)
```

## Preset ID

| ID | URI constant | Description |
|----|--------------|-------------|
| `ContentFirstDark` | `SastrugiPresetUris.ContentFirstDark` | Default immersive dark UI (pill geometry, content-first surfaces) |

`SastrugiPresetUris.Theme` and `SastrugiTheme.IncludeUri` still point at `Themes/SastrugiTheme.axaml`, which loads ContentFirstDark.

## What to use in new code

| Prefer | Avoid |
|--------|--------|
| `Classes="sastrugi"` | `Classes="spotify"` |
| `{DynamicResource SastrugiAccentBrush}` | `{DynamicResource SpotifyAccentGreenBrush}` |
| `SastrugiThemeUris.Theme` | Hard-coded `Themes/Sastrugi/…` paths |
| `SastrugiPresetUris.ContentFirstDark` | `SastrugiPresetUris.Dark` (obsolete alias) |
| `Themes/SastrugiDark/…` when referencing palette files | `Themes/Sastrugi/…` (shim only) |

## Legacy compatibility

- **`Themes/Sastrugi/**`** — thin XAML shims that `ResourceInclude` / `StyleInclude` the `SastrugiDark` or `ContentFirstDark` targets.
- **`Spotify*` brushes** — defined in `SastrugiLegacyBrushAliases.axaml`; shim file `SastrugiSpotifyLegacyResources.axaml` remains under `Themes/Sastrugi/`.
- **`spotify*` style classes** — still matched in `SastrugiPreset.Primitives.axaml` alongside `sastrugi*`.
- **`SastrugiThemeClasses.LegacySpotify`** — documents deprecated class names.

## Future presets

Add siblings under `Themes/SastrugiDark/Presets/` (e.g. `ContentFirstLight`) and new `SastrugiPresetIds` constants. Keep `Themes/SastrugiTheme.axaml` as the default bundle or expose separate includes per preset.

## DESIGN.md

`src/SastrugiUI.Themes.Sastrugi/DESIGN.md` remains an **internal visual reference** for ContentFirstDark (historically Spotify-inspired). It is not user-facing product branding.

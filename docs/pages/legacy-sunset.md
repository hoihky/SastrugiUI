# Legacy Spotify alias sunset plan

SastrugiUI 0.x keeps **Spotify-era** resource keys and style classes working via shims. This document defines the migration path and removal schedule for SastrugiUI 1.x.

## What is deprecated

| Legacy | Replacement | Remove in |
|--------|-------------|-----------|
| `Spotify*Brush` resource keys | `Sastrugi*Brush` / `SastrugiPalette*` | 1.0 |
| `Classes="spotify"` | `Classes="sastrugi"` | 1.0 |
| `spotify-primary`, `spotify-card`, etc. | `sastrugi-primary`, `sastrugi-card`, etc. | 1.0 |
| `avares://…/Themes/Sastrugi/` shim URIs | `avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/` | 1.1 |
| `SastrugiResourceKeys.SpotifyAccentGreen` | `SastrugiTokenKeys.Brush.Accent` | 1.0 |
| `SastrugiThemeClasses.LegacySpotify` | `SastrugiThemeClasses` | 1.0 |

Shim files remain in 0.x releases so existing apps continue to build without changes.

## Migration checklist

1. **Style classes** — Replace `spotify` with `sastrugi` on buttons, text fields, lists, and cards.
2. **Dynamic resources** — Replace `{DynamicResource SpotifyTextPrimaryBrush}` with `{DynamicResource SastrugiTextPrimaryBrush}`.
3. **Theme URIs** — Point `StyleInclude` at `avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiTheme.axaml` (not `Themes/Sastrugi/SastrugiTheme.axaml`).
4. **Accent override** — Use `sastrugi:SastrugiThemeProperties.AccentOverride` instead of writing `SpotifyAccentGreen*` brushes manually.
5. **C# keys** — Use `SastrugiTokenKeys` and `SastrugiPaletteKeys` instead of `SastrugiResourceKeys.Spotify*`.

## Timeline

| Release | Policy |
|---------|--------|
| **0.x** | Legacy aliases fully supported; `[Obsolete]` on selected C# keys |
| **1.0** | Remove `Spotify*` brush aliases and `spotify*` style selectors from default preset |
| **1.0** | Provide `SastrugiUI.Legacy` optional package for one release cycle if needed |
| **1.1** | Remove `Themes/Sastrugi/` URI shims |

## Analyzer guidance (future)

A Roslyn analyzer (`SASTRUGIUI001`) will flag `Spotify` resource references and `spotify` classes in XAML. Planned for 0.2.

## Related docs

- [Rename strategy](rename-strategy.md)
- [Design tokens](design-tokens.md)

---
title: ForgeEmber theme
order: 45
---

**ForgeEmber** is the Studio / IDE visual preset for SastrugiUI. It is opt-in: **ContentFirstDark** remains the default for LOB and the public theme include.

## Intent

Quiet charcoal chrome, one ember accent, compact density, and 6–10px radii—so tool UIs feel like a game-engine IDE rather than a consumer/music dark app.

## Tokens

| Slot | Value |
|------|--------|
| Background | `#0E0E10` |
| Surface | `#1A1A1F` |
| Elevated / card | `#24242C` / `#2C2C36` |
| Text primary / muted | `#FAFAF8` / `#B8B0A8` |
| Border / strong | `#3A3A44` / `#4A4A54` |
| Accent / pressed / on-accent | `#FF6A3D` / `#E85A30` / `#FFFFFF` |
| Focus ring | ember ~60% opacity |
| Control radius | 8px (chips may use pill) |
| Density | Compact (~28px fields/buttons) |

## Include

```xml
<FluentTheme />
<StyleInclude Source="avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ForgeEmber/ForgeEmber.axaml" />
<StyleInclude Source="avares://SastrugiUI.Data/Themes/SastrugiDataTheme.axaml" />
```

Constants: `SastrugiPresetIds.ForgeEmber`, `SastrugiPresetUris.ForgeEmber`, `SastrugiThemeUris.ForgeEmber`.

Do **not** use `SastrugiTheme.WithData.axaml` when you want ForgeEmber—that include always loads ContentFirstDark.

## Demo

In `SastrugiUI.Demo`, open **Appearance** → **Visual preset** → **ForgeEmber (Studio / IDE)**. The gallery swaps style includes at runtime.

## Design references

Mockups and the implementation plan live under [`docs/design/forge-ember/`](design/forge-ember/):

![Studio shell mockup](design/forge-ember/forge-ember-studio-shell.jpg)

![Control chrome mockup](design/forge-ember/forge-ember-controls.jpg)

![Aurora vs ForgeEmber](design/forge-ember/compare-aurora-vs-forge-ember.jpg)

Also: [ForgeEmber.md](design/forge-ember/ForgeEmber.md), [PLAN.md](design/forge-ember/PLAN.md).

## Related

- [Design tokens](design-tokens.md) — palette / semantic layering
- Product intro — `#forge-ember` section in [index.html](index.html)

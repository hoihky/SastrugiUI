---
title: Primitives polish
order: 90
---

Tooltip, popover, loading button state, and consistent disabled styling for Sastrugi primitives.

## Components

| API | Use for |
|-----|---------|
| `SastrugiTooltip` | Themed tooltip surface |
| `SastrugiTooltipProperties.Tip` | Attach styled tooltips to any control |
| `SastrugiPopover` | Lightweight flyout panels (non-menu content) |
| `SastrugiButtonProperties.IsLoading` | Replace button content with a progress ring while async work runs |
| `SastrugiDisabledOpacity` | Shared token (`0.45`) for disabled control opacity |

## Tooltips

```xml
<Button Classes="sastrugi"
        Content="Hover me"
        sastrugi:SastrugiTooltipProperties.Tip="Quick action description" />
```

Rich content:

```xml
<sastrugi:SastrugiTooltipProperties.Tip>
  <sastrugi:SastrugiTooltip>
    <TextBlock Text="Supports any content." TextWrapping="Wrap" MaxWidth="220" />
  </sastrugi:SastrugiTooltip>
</sastrugi:SastrugiTooltipProperties.Tip>
```

You can also set `ToolTip.Tip` to a `SastrugiTooltip` instance directly.

## Popover

```xml
<Button Content="Open popover">
  <Button.Flyout>
    <sastrugi:SastrugiPopover Placement="Bottom">
      <StackPanel Spacing="8">
        <TextBlock Text="Panel title" Classes="sastrugi-section-title" />
        <TextBlock Text="Body copy." Classes="sastrugi-body-secondary" />
      </StackPanel>
    </sastrugi:SastrugiPopover>
  </Button.Flyout>
</Button>
```

Use `SastrugiMenuFlyout` for command menus; `SastrugiPopover` is for informational or form-like panels.

## Loading button

```xml
<Button Classes="sastrugi sastrugi-primary"
        Content="Save changes"
        Command="{Binding SaveCommand}"
        sastrugi:SastrugiButtonProperties.IsLoading="{Binding IsSaving}" />
```

While loading:

- Content is replaced with an indeterminate `SastrugiProgressRing`
- The button is disabled to prevent duplicate submits
- `sastrugi-loading` keeps full opacity (not the disabled fade)

## Disabled consistency

All `Classes="sastrugi"` primitives use `SastrugiDisabledOpacity` (0.40) for chrome controls and dedicated disabled foreground/border brushes for text inputs.

Sastrugi controls (`SastrugiDatePicker`, `SastrugiExpander`, `SastrugiSlider`, etc.) follow the same token in `Primitives.Styles.axaml`.

## Related

- [Development roadmap](development-roadmap.md) — Primitives polish sprint
- [Menu accelerators](menu-accelerators.md) — `SastrugiMenuFlyout` for menus vs. `SastrugiPopover` for panels

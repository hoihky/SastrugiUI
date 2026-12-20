---
title: Layout controls
order: 50
---

SastrugiUI layout primitives for cards, dividers, expanders, and responsive grids.

## Controls

| Control | Use for |
|---------|---------|
| `SastrugiCard` | Elevated surface with optional header/footer |
| `SastrugiDivider` | Horizontal or vertical separator with optional label |
| `SastrugiExpander` | Single collapsible section |
| `SastrugiResponsiveGrid` | Auto-column `UniformGrid` driven by width |
| `SastrugiGridLayout` | Attached properties for responsive `Grid` columns |

## SastrugiCard

```xml
<sastrugi:SastrugiCard Header="Title"
             Footer="Optional actions"
             IsHoverable="True">
  <TextBlock Text="Content" />
</sastrugi:SastrugiCard>
```

`Border Classes="sastrugi-card"` remains supported for simple containers.

## SastrugiDivider

```xml
<sastrugi:SastrugiDivider />
<sastrugi:SastrugiDivider Text="Section" />
<sastrugi:SastrugiDivider Orientation="Vertical" Height="48" />
```

## SastrugiExpander

```xml
<sastrugi:SastrugiExpander Header="Details" IsExpanded="True">
  <TextBlock Text="Hidden until expanded." />
</sastrugi:SastrugiExpander>
```

Use `SastrugiAccordion` when stacking multiple expandable sections.

## Responsive grids

Breakpoints align with `SastrugiBreakpoint` / `DESIGN.md`:

| Width | Default columns |
|-------|-----------------|
| &lt; 425px | 1 |
| 425–576px | 1 |
| 576–768px | 2 |
| 768–896px | 3 |
| 896–1024px | 4 |
| 1024–1280px | 5 |
| ≥ 1280px | 5 |

### SastrugiResponsiveGrid

```xml
<sastrugi:SastrugiResponsiveGrid>
  <Border Classes="sastrugi-card" />
  <Border Classes="sastrugi-card" />
</sastrugi:SastrugiResponsiveGrid>
```

### SastrugiGridLayout (attached)

```xml
<Grid sastrugi:SastrugiGridLayout.IsResponsive="True"
      sastrugi:SastrugiGridLayout.AutoPlaceChildren="True">
  <Border />
  <Border />
</Grid>
```

Custom column counts via `SastrugiResponsiveColumnProfile` on `SastrugiResponsiveGrid.ColumnProfile` or `sastrugi:SastrugiGridLayout.ColumnProfile`.

## Related

- [Development roadmap](development-roadmap.md) — Layout sprint
- `SastrugiBreakpoint` — shared width tokens for navigation and grids

---
title: Current state
order: 10
---

Snapshot of the SastrugiUI codebase used as the baseline for [gap analysis](gap-analysis.md) and the [development roadmap](development-roadmap.md).

## Stack and packaging

| Area | Status |
|------|--------|
| Solution | `SastrugiUI.slnx` at repository root |
| UI framework | Avalonia **12.1.1** (`Directory.Build.props` → `AvaloniaVersion`) |
| Target framework | .NET 10 (`net10.0`) |
| Packages | See [repository layout](#repository-layout) below |
| Demo app | `src/SastrugiUI.Demo` — desktop gallery referencing all packages |
| Mobile samples | `src/SastrugiUI.Demo.Mobile` (shared shell), `src/SastrugiUI.Demo.iOS` (`net10.0-ios`) |
| Automated tests | `tests/SastrugiUI.UnitTests` (~500+), `tests/SastrugiUI.HeadlessTests` (~56; includes themed Professional + VideoTimeline) |
| Public API docs | `docs/`; visual preset spec in `src/SastrugiUI.Themes.Sastrugi/DESIGN.md` |
| License | MIT (`LICENSE`) |
| XAML xmlns | `https://sastrugiui.dev` (split per assembly via `XmlnsDefinition`) |

## Repository layout

```text
sastrugiui/
  SastrugiUI.slnx
  Directory.Build.props
  src/
    SastrugiUI.Core/           Tokens, theme attached properties
    SastrugiUI.Fonts/          Inter + Noto Sans SC, typography role styles
    SastrugiUI/                Essentials controls + SastrugiThemeUris hooks
    SastrugiUI.Themes.Sastrugi/     Sastrugi preset (Dark / Light / HighContrast) + primitive styles
    SastrugiUI.Data/           Virtual grid + filter editor + SastrugiDataTheme.axaml
    SastrugiUI.Diagram/        Diagram surface and routers
    SastrugiUI.Demo/           Control gallery (includes Mobile primitives page)
    SastrugiUI.Demo.Mobile/    Shared mobile demo shell
    SastrugiUI.Demo.iOS/       iOS host for mobile demo
  tests/
    SastrugiUI.UnitTests/
    SastrugiUI.HeadlessTests/
  docs/
```

### Package dependencies

```text
SastrugiUI.Core
SastrugiUI.Fonts
SastrugiUI.Icons
SastrugiUI          → Core, Icons
SastrugiUI.Themes.Sastrugi → Core, Fonts, SastrugiUI
SastrugiUI.Data     → Core, SastrugiUI
SastrugiUI.Diagram  → Core, SastrugiUI
```

Apps typically reference `SastrugiUI`, `SastrugiUI.Themes.Sastrugi`, and optionally `SastrugiUI.Data` / `SastrugiUI.Diagram`. Include styles:

- `avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiTheme.axaml` (or `SastrugiUI.Theme.SastrugiThemeUris.Theme`)
- `avares://SastrugiUI.Data/Themes/SastrugiTheme.WithData.axaml` when using data controls

## Design system

- **Theme package**: `src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/` (palettes, resources) + `Presets/ContentFirstDark/` (default primitives). Legacy `Themes/Sastrugi/` shims redirect old URIs.
- **Data theme**: `src/SastrugiUI.Data/Themes/SastrugiDataTheme.axaml` — grid and filter templates (optional split for smaller browser bundles).

## Custom controls (library)

| Control | Namespace | Package |
|---------|-----------|---------|
| `SastrugiVirtualDataGrid` | `SastrugiUI.DataGrid` | `SastrugiUI.Data` |
| `FilterEditor` | `SastrugiUI.FilterEditor` | `SastrugiUI.Data` |
| `DiagramSurface` | `SastrugiUI.Diagram.Presentation` | `SastrugiUI.Diagram` |
| `CheckedListBox` | `SastrugiUI.Controls` | `SastrugiUI` |
| `VideoTimeline` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiAccordion` / `SastrugiAccordionItem` | `SastrugiUI.Controls` | `SastrugiUI` |
| `Avatar`, `Badge`, `Chip` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiPlaceholderControl` | `SastrugiUI.Controls` | `SastrugiUI` |

### Professional controls (Tier A — Phase 2.5)

Namespace `SastrugiUI.Controls.Professional` in `SastrugiUI`. Theme: `Themes/SastrugiDark/Controls/Professional.axaml`.

| Control | Notes |
|---------|--------|
| `SastrugiPropertyGrid` | Categories, `ShowGridLines`, collapsible sections, default property editors |
| `SastrugiColorPicker` / `SastrugiColorSelectionDialog` | Spectrum + hex; optional drop-down style |
| `SastrugiImageViewer` | Pan/zoom, fit modes |
| `SastrugiTreeView` | Explorer-style nodes (`SastrugiTreeNodeItem`) |
| `SastrugiTagEditor` | String tag chips |
| `SastrugiDualRangeSlider` | Single-track range |
| `SastrugiRichTextBox` | Markdown markers in `Text`; toolbar; `ShowLivePreview` WYSIWYG panel (`SastrugiRichTextMarkdown`) |
| `SastrugiStepper` / `SastrugiStepperChrome` | Horizontal steps; chrome API for nodes and connectors |
| `SastrugiWizard` / `SastrugiWizardPage` | Paged flow with proceed rules |

### Docking (Phase 2.6 — in progress)

Namespace `SastrugiUI.Controls.Professional` under `src/SastrugiUI/Controls/Professional/Docking/`. Theme: `Professional.axaml` + `Professional.Styles.axaml`.

| Control | Notes |
|---------|--------|
| `SastrugiDocumentWell` | Tab strip, dirty suffix, close (cancelable), tab reorder; `ISastrugiDocument` + `SastrugiDocument` model; `SastrugiDocumentWellController` for testable domain logic |
| `SastrugiDockManager` | Centers `SastrugiDocumentWell`; side/bottom document zones; drag document tabs to dock/float; `ToolPanes` in left/right/bottom/float; `CaptureLayoutJson` / `TryRestoreLayoutJson` |
| `SastrugiDockPanel` | Per-zone tab strip, content host, resize grip; driven by `SastrugiDockManagerController` |

Dock drag-drop: drag tool/document tabs to labeled edge/center drop targets (left/right/bottom/float). Float panes use `SastrugiDockFloatWindow` (title drag to re-dock, dock-back, close). Layout JSON stores tool zones, float geometry, and document `ShellPlacement`. Side/bottom columns collapse when empty. Future: cross-window float, split editors.

### Command surfaces (Tier B — wave 3B)

Namespace `SastrugiUI.Controls` in `src/SastrugiUI/Controls/Commands/`. Theme: `Themes/SastrugiDark/Controls/Commands.axaml`.

| Control | Notes |
|---------|--------|
| `SastrugiCommandPalette` | Searchable overlay; `ICommandPaletteFilter` strategy; `ItemsSource` / `Execute` |
| `SastrugiSplitButton` | Primary command + drop-down menu (`SastrugiDropDownButtonBase`) |
| `SastrugiDropDownButton` | Single anchor opens `SastrugiMenuFlyout` |
| `SastrugiNotificationCenter` | Persistent notifications, unread badge, panel toggle |

### Mobile primitives (early)

| Control / API | Namespace | Package |
|---------------|-----------|---------|
| `SastrugiSafeArea` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiKeyboardInset` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiTouchTarget` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiActionSheet` / `SastrugiActionSheetItem` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiFab` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiPullToRefresh` | `SastrugiUI.Controls` | `SastrugiUI` |
| `SastrugiSheetHost` | `SastrugiUI.Controls` | `SastrugiUI` |

See [mobile.md](mobile.md) for usage and sample apps.

## Data grid capabilities (today)

- Data via `IVirtualGridDataSource` (windowed `GetRow`, `RowCount`, `StructureChanged`, optional `ApplySort`).
- Columns: `SastrugiDataGridColumn` — header, fixed width, binding path, read-only, sort direction, optional cell template.
- Events: sorting, row formatting, column/row reorder, cell edit committed.
- Export: `ExportToCsvAsync` via `SastrugiDataGridCsvExporter`.

## Filter editor capabilities (today)

- Logical groups and conditions (`FilterDocument`, `FilterGroupNode`, `FilterConditionNode`).
- Compare operators: equal, not equal, ordering, contains/starts/ends with, is null / is not null.
- Field descriptors and data kinds; `BasicFilterSqlExporter` and custom `IFilterSqlExporter`.

## Diagram module (today)

- Contracts: `IDiagramModel`, `IDiagramNode`, `IDiagramEdge`, `IDiagramPort`, `IDiagramSelection`, `IEdgePathComputer`, `IDiagramNodePresenterFactory`, `IDiagramSceneHitTester`.
- Default straight routing: `StraightEdgePathComputer` (orthogonal/spline intended as replacements).
- Interaction on `DiagramSurface`: move, resize, connect, reconnect, clipboard.

## Demo gallery pages

Overview, Buttons, Avatar, Chip, Badge, Text field, Checkbox & Switch, Select, List, Accordion, Placeholder, Diagram, CheckedListBox, Filter editor, Virtual DataGrid, Video timeline, **Professional** (Tier A), **Command surfaces** (palette, split/drop-down, notifications), **Mobile** (safe area, touch targets, action sheet, keyboard inset).

## Architectural strengths

- **Pluggable boundaries** in Diagram and Filter (routers, exporters, presenters, hit testing).
- **Virtual data** pattern suitable for large or server-backed grids.
- **Cohesive dark theme** for primitives and custom templates.
- **XmlnsDefinition** for product-style XAML consumption.

## Known limitations (baseline)

- Mobile primitives shipped in `SastrugiUI`; iOS sample project targets `net10.0-ios` but device/simulator validation and CI compile matrix are not yet in place.
- No CI gate or published NuGet package (local feed only).
- Grid lacks many enterprise features (resize, multi-select, grouping, in-grid filter, etc.).
- Legacy `Spotify*` resource aliases remain during 1.x — see [legacy-sunset.md](legacy-sunset.md).

## Recent stability improvements

- **`SastrugiActionSheet`** — completes when dismissed via scrim/close; serializes concurrent shows per host; UI-thread-safe cancellation.
- **`CheckedListBox`** — preserves row selection across `RebuildAll`; unsubscribes collection handlers on detach; drag-reorder handles capture loss.
- **`SastrugiKeyboardInset` / `SastrugiSafeArea`** — reset padding on detach; react to runtime property changes.
- **`SastrugiSheetHost`** — disposes animation cancellation tokens between transitions.

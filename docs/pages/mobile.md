---
title: Mobile primitives
order: 55
---

Early mobile primitives live in `SastrugiUI.Controls` (not a separate `SastrugiUI.Mobile` package yet). They target phone and tablet layouts on Avalonia iOS/Android while remaining usable on desktop for development and testing.

## Controls and APIs

| Control / API | Description |
|---------------|-------------|
| `SastrugiSafeArea` | Content control that applies `IInsetsManager` safe-area padding (per-edge toggles) |
| `SastrugiKeyboardInset` | Adds bottom padding when `IInputPane` reports an open soft keyboard |
| `SastrugiTouchTarget` | Attached property `EnsureTouchTarget` — enforces 44×44 pt minimum hit size |
| `SastrugiSheetHost` | Bottom sheet host with scrim and slide animation (shared with desktop feedback) |
| `SastrugiActionSheet` | Static `ShowAsync` — iOS-style action list over `SastrugiSheetHost` |
| `SastrugiFab` | Floating action button with icon, optional extended label, safe-area margins |
| `SastrugiPullToRefresh` | Wraps a `ScrollViewer`; bind `IsRefreshing` + `RefreshCommand` |

## SastrugiSafeArea

```xml
<sastrugi:SastrugiSafeArea>
  <Grid RowDefinitions="Auto,*">
    <!-- content respects notch / home indicator when insets are available -->
  </Grid>
</sastrugi:SastrugiSafeArea>
```

Per-edge toggles: `ApplyTop`, `ApplyBottom`, `ApplyLeft`, `ApplyRight` (all default to `true`). On desktop, insets are typically zero.

## SastrugiTouchTarget

```xml
<Button Classes="sastrugi sastrugi-subtle"
        Content="Delete"
        sastrugi:SastrugiTouchTarget.EnsureTouchTarget="True" />
```

Optional `SastrugiTouchTarget.MinTouchSize` overrides the default **44** pt recommendation.

## SastrugiActionSheet

Attach a `SastrugiSheetHost` once (usually at the root of the page), then show actions from code:

```csharp
SastrugiActionSheet.Attach(SheetHost);

var index = await SastrugiActionSheet.ShowAsync([
    new SastrugiActionSheetItem { Title = "Share" },
    new SastrugiActionSheetItem { Title = "Delete", IsDestructive = true },
], title: "Actions");

if (index is int selected)
    // user picked items[selected]
```

`ShowAsync` returns `null` when the user cancels, taps the scrim, or closes the sheet with the header close button. Pass `sheetHost:` explicitly if you do not call `Attach`. Concurrent calls on the same host are serialized (queued) so only one sheet is active at a time.

## SastrugiKeyboardInset

Wrap scrollable form content so the bottom clears the soft keyboard on mobile:

```xml
<sastrugi:SastrugiKeyboardInset>
  <ScrollViewer>
    <StackPanel>
      <sastrugi:SastrugiFormField Label="Notes">
        <TextBox Classes="sastrugi" />
      </sastrugi:SastrugiFormField>
    </StackPanel>
  </ScrollViewer>
</sastrugi:SastrugiKeyboardInset>
```

## SastrugiFab

Place in a `Grid` above scrollable content (bottom-right by default):

```xml
<Grid>
  <sastrugi:SastrugiPullToRefresh>...</sastrugi:SastrugiPullToRefresh>
  <sastrugi:SastrugiFab Icon="Add"
              Label="Compose"
              IsExtended="True"
              Command="{Binding AddCommand}" />
</Grid>
```

- `Command` / `CommandParameter` — MVVM command binding
- `HonorSafeArea` (default `true`) and `EdgeMargin` — keeps the FAB above home indicator / notch
- `IsExtended` + `Label` — pill-shaped extended FAB

## SastrugiPullToRefresh

Content must be a `ScrollViewer`:

```xml
<sastrugi:SastrugiPullToRefresh IsRefreshing="{Binding IsRefreshing, Mode=TwoWay}"
                      RefreshCommand="{Binding RefreshCommand}">
  <ScrollViewer>
    <ItemsControl ItemsSource="{Binding Items}" />
  </ScrollViewer>
</sastrugi:SastrugiPullToRefresh>
```

The view model sets `IsRefreshing = true` when refresh starts and `false` when async work completes. `RefreshRequested` is raised for code-behind handlers without a command.

## Desktop testing (without iOS/Android)

When device hosts are unavailable, use **`SastrugiUI.Demo` → Mobile** page:

```bash
dotnet run --project src/SastrugiUI.Demo
```

| Feature | Desktop | Notes |
|---------|---------|-------|
| `SastrugiPullToRefresh` | Yes | Mouse drag at scroll top (same pointer pipeline as touch) |
| `SastrugiFab` | Yes | Click, extended label, `Command` binding |
| `SastrugiTouchTarget` | Yes | Min 44×44 pt hit area is visible in layout |
| `SastrugiActionSheet` | Yes | Full sheet flow via `SastrugiSheetHost` |
| `SastrugiSheetHost` | Yes | Bottom sheet + scrim |
| `SastrugiNavigationView` (bottom) | Yes | **Phone preview** tab embeds `SastrugiUI.Demo.Mobile` shell |
| Tabs, breadcrumbs, alerts, snackbars | Yes | Inside phone preview sections |
| `SastrugiFormPage` / mobile forms layout | Yes | Layout only in phone preview |
| `SastrugiSafeArea` | No* | `IInsetsManager` padding is usually zero on desktop |
| `SastrugiKeyboardInset` | No* | Soft keyboard / `IInputPane` not active on desktop |

\*Safe-area and keyboard inset still run without errors; they simply have no visible effect until you run on iOS or Android.

The **Interactive** tab exercises PTR, FAB, touch targets, action sheets, and filter sheets directly. The **Phone preview** tab hosts the shared `MobileAppView` in a 390×780 frame (same content as `SastrugiUI.Demo.Mobile`).

## Sample apps

| Project | Purpose |
|---------|---------|
| `SastrugiUI.Demo` → **Mobile** page | Desktop testing: interactive tab + phone preview |
| `SastrugiUI.Demo.Mobile` | Shared mobile shell (bottom nav, four demo sections) |
| `SastrugiUI.Demo.iOS` | iOS host (`net10.0-ios`) referencing `SastrugiUI.Demo.Mobile` |

```bash
dotnet run --project src/SastrugiUI.Demo          # Mobile page — desktop testing
dotnet build src/SastrugiUI.Demo.iOS/SastrugiUI.Demo.iOS.csproj -f net10.0-ios
```

`.NET for iOS` requires a compatible Xcode version for your installed workload. See [development-roadmap.md](development-roadmap.md) Phase 3 for remaining mobile work.

## Related

- [Layout controls](layout.md) — responsive grids and breakpoints
- [Design tokens](design-tokens.md) — motion tokens used by `SastrugiSheetHost`
- [Development roadmap](development-roadmap.md) — Phase 3 mobile and adaptive UX

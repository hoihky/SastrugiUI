using System.Collections.ObjectModel;
using Avalonia.Controls;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class SastrugiDockManagerTests
{
    [Fact]
    public void SastrugiDockManagerController_filters_panes_by_zone()
    {
        var panes = new ObservableCollection<SastrugiDockPane>
        {
            new("Explorer", new TextBlock(), SastrugiDockZone.Left),
            new("Properties", new TextBlock(), SastrugiDockZone.Right),
            new("Output", new TextBlock(), SastrugiDockZone.Bottom),
        };
        var controller = new SastrugiDockManagerController { ToolPanes = panes };

        Assert.Equal(2, controller.GetPanesInZone(SastrugiDockZone.Left).Count + controller.GetPanesInZone(SastrugiDockZone.Right).Count);
        Assert.Single(controller.GetPanesInZone(SastrugiDockZone.Bottom));
    }

    [Fact]
    public void SastrugiDockManagerController_ensure_selection_picks_first_tab()
    {
        var left = new SastrugiDockPane("A", null, SastrugiDockZone.Left);
        var controller = new SastrugiDockManagerController
        {
            ToolPanes = new ObservableCollection<SastrugiDockPane> { left },
        };

        controller.EnsureSelection(SastrugiDockZone.Left);
        Assert.True(left.IsSelected);
    }

    [Fact]
    public void SastrugiDockManagerController_select_pane_clears_siblings()
    {
        var a = new SastrugiDockPane("A", null, SastrugiDockZone.Left);
        var b = new SastrugiDockPane("B", null, SastrugiDockZone.Left);
        var controller = new SastrugiDockManagerController
        {
            ToolPanes = new ObservableCollection<SastrugiDockPane> { a, b },
        };

        controller.SelectPane(b);
        Assert.False(a.IsSelected);
        Assert.True(b.IsSelected);
    }

    [Fact]
    public void SastrugiDockManagerController_float_and_dock_pane()
    {
        var pane = new SastrugiDockPane("Tool", null, SastrugiDockZone.Left);
        var controller = new SastrugiDockManagerController { ToolPanes = new[] { pane } };

        controller.FloatPane(pane);
        Assert.Equal(SastrugiDockZone.Float, pane.Zone);
        Assert.Single(controller.GetFloatingPanes());

        controller.DockPane(pane, SastrugiDockZone.Right);
        Assert.Equal(SastrugiDockZone.Right, pane.Zone);
        Assert.Empty(controller.GetFloatingPanes());
    }

    [Fact]
    public void SastrugiDockManagerController_dock_to_document_zone_throws()
    {
        var pane = new SastrugiDockPane("X", null, SastrugiDockZone.Left);
        var controller = new SastrugiDockManagerController();
        Assert.Throws<ArgumentException>(() => controller.DockPane(pane, SastrugiDockZone.Document));
    }

    [Fact]
    public void SastrugiDockLayoutSerializer_round_trips_json()
    {
        var state = new SastrugiDockLayoutState
        {
            LeftToolPaneWidth = 300,
            ToolPanes =
            [
                new SastrugiDockPaneLayoutEntry
                {
                    Id = Guid.NewGuid(),
                    Title = "Explorer",
                    Zone = SastrugiDockZone.Left,
                    PreferredLength = 280,
                },
            ],
        };

        var json = SastrugiDockLayoutSerializer.ToJson(state);
        var restored = SastrugiDockLayoutSerializer.TryFromJson(json);
        Assert.NotNull(restored);
        Assert.Equal(300, restored!.LeftToolPaneWidth);
        Assert.Equal("Explorer", restored.ToolPanes[0].Title);
    }

    [Fact]
    public void SastrugiDockManager_register_and_remove_tool_pane()
    {
        var panes = new ObservableCollection<SastrugiDockPane>();
        var manager = new SastrugiDockManager { ToolPanes = panes };
        var pane = new SastrugiDockPane("Toolbox", new TextBlock(), SastrugiDockZone.Left);

        Assert.True(manager.RegisterToolPane(pane));
        Assert.Single(panes);
        Assert.True(manager.RemoveToolPane(pane));
        Assert.Empty(panes);
    }

    [Fact]
    public void SastrugiDockManager_capture_and_restore_layout()
    {
        var panes = new ObservableCollection<SastrugiDockPane>
        {
            new(Guid.NewGuid(), "Saved", null, SastrugiDockZone.Left) { PreferredLength = 240 },
        };
        var doc = new SastrugiDocument("Doc") { ShellPlacement = SastrugiDocumentShellPlacement.Bottom };
        var manager = new SastrugiDockManager
        {
            ToolPanes = panes,
            Documents = new ObservableCollection<ISastrugiDocument> { doc },
            LeftToolPaneWidth = 240,
            RightToolPaneWidth = 260,
            BottomToolPaneHeight = 180,
        };

        var json = manager.CaptureLayoutJson();
        manager.LeftToolPaneWidth = 100;
        doc.ShellPlacement = SastrugiDocumentShellPlacement.Central;
        Assert.True(manager.TryRestoreLayoutJson(json));
        Assert.Equal(240, manager.LeftToolPaneWidth);
        Assert.Equal(SastrugiDocumentShellPlacement.Bottom, doc.ShellPlacement);
    }

    [Fact]
    public void SastrugiDockManager_float_tool_pane_updates_zone()
    {
        var pane = new SastrugiDockPane("Palette", new TextBlock(), SastrugiDockZone.Right);
        var manager = new SastrugiDockManager { ToolPanes = new ObservableCollection<SastrugiDockPane> { pane } };
        manager.FloatToolPane(pane);
        Assert.Equal(SastrugiDockZone.Float, pane.Zone);
    }

    [Fact]
    public void SastrugiDockManagerController_try_add_rejects_duplicate_id()
    {
        var pane = new SastrugiDockPane("One", null, SastrugiDockZone.Left);
        var list = new ObservableCollection<SastrugiDockPane> { pane };
        var controller = new SastrugiDockManagerController { ToolPanes = list };
        Assert.False(controller.TryAddPane(pane, list));
    }

    [Fact]
    public void SastrugiDockManagerController_capture_layout_excludes_document_zone()
    {
        var controller = new SastrugiDockManagerController
        {
            ToolPanes = new ObservableCollection<SastrugiDockPane>
            {
                new("Tool", null, SastrugiDockZone.Left),
            },
        };

        var layout = controller.CaptureLayout(200, 200, 120);
        Assert.All(layout.ToolPanes, e => Assert.NotEqual(SastrugiDockZone.Document, e.Zone));
    }

    [Fact]
    public void ApplyPaneMetadata_round_trips_multiple_zones_and_float()
    {
        var leftId = Guid.NewGuid();
        var rightId = Guid.NewGuid();
        var bottomId = Guid.NewGuid();
        var floatId = Guid.NewGuid();

        var panes = new ObservableCollection<SastrugiDockPane>
        {
            new(leftId, "Hierarchy", null, SastrugiDockZone.Left) { Order = 0, PreferredLength = 240, IsSelected = true },
            new(rightId, "Inspector", null, SastrugiDockZone.Right) { Order = 0, PreferredLength = 300 },
            new(bottomId, "Console", null, SastrugiDockZone.Bottom) { Order = 1, PreferredLength = 160 },
            new(floatId, "Agent", null, SastrugiDockZone.Left) { Order = 2, PreferredLength = 320 },
        };

        var controller = new SastrugiDockManagerController { ToolPanes = panes };
        controller.FloatPane(panes[^1], new Avalonia.Point(48, 72));
        panes[^1].FloatWidth = 360;
        panes[^1].FloatHeight = 280;
        panes[^1].DockBackZone = SastrugiDockZone.Right;

        var captured = controller.CaptureLayout(leftWidth: 240, rightWidth: 300, bottomHeight: 160);
        Assert.Equal(4, captured.ToolPanes.Count);
        Assert.Contains(captured.ToolPanes, e => e.Zone == SastrugiDockZone.Left && e.Id == leftId);
        Assert.Contains(captured.ToolPanes, e => e.Zone == SastrugiDockZone.Right && e.Id == rightId);
        Assert.Contains(captured.ToolPanes, e => e.Zone == SastrugiDockZone.Bottom && e.Id == bottomId);
        Assert.Contains(captured.ToolPanes, e => e.Zone == SastrugiDockZone.Float && e.Id == floatId);

        var floatEntry = captured.ToolPanes.Single(e => e.Id == floatId);
        Assert.Equal(48, floatEntry.FloatLeft);
        Assert.Equal(72, floatEntry.FloatTop);
        Assert.Equal(360, floatEntry.FloatWidth);
        Assert.Equal(280, floatEntry.FloatHeight);
        Assert.Equal(SastrugiDockZone.Right, floatEntry.DockBackZone);
        Assert.Equal(SastrugiDockPaneKind.Float, floatEntry.Kind);

        // Mutate live panes, then restore from captured metadata.
        panes[0].Zone = SastrugiDockZone.Right;
        panes[0].PreferredLength = 100;
        panes[1].Zone = SastrugiDockZone.Left;
        panes[2].IsVisible = false;
        panes[3].Zone = SastrugiDockZone.Bottom;
        panes[3].FloatLeft = double.NaN;

        controller.ApplyPaneMetadata(captured, panes);

        Assert.Equal(SastrugiDockZone.Left, panes[0].Zone);
        Assert.Equal(240, panes[0].PreferredLength);
        Assert.Equal(SastrugiDockZone.Right, panes[1].Zone);
        Assert.Equal(SastrugiDockZone.Bottom, panes[2].Zone);
        Assert.True(panes[2].IsVisible);
        Assert.Equal(SastrugiDockZone.Float, panes[3].Zone);
        Assert.Equal(48, panes[3].FloatLeft);
        Assert.Equal(72, panes[3].FloatTop);
        Assert.Equal(360, panes[3].FloatWidth);
        Assert.Equal(280, panes[3].FloatHeight);
        Assert.Equal(SastrugiDockZone.Right, panes[3].DockBackZone);
        Assert.Equal(SastrugiDockPaneKind.Float, panes[3].Kind);

        Assert.Equal(240, captured.LeftToolPaneWidth);
        Assert.Equal(300, captured.RightToolPaneWidth);
        Assert.Equal(160, captured.BottomToolPaneHeight);
    }

    [Fact]
    public void ApplyPaneMetadata_json_round_trip_preserves_zones_selection_widths()
    {
        var leftId = Guid.NewGuid();
        var floatId = Guid.NewGuid();
        var panes = new ObservableCollection<SastrugiDockPane>
        {
            new(leftId, "Hierarchy", null, SastrugiDockZone.Left) { Order = 0, PreferredLength = 260, IsSelected = true },
            new(floatId, "Agent", null, SastrugiDockZone.Right) { Order = 1, PreferredLength = 320 },
        };
        var controller = new SastrugiDockManagerController { ToolPanes = panes };
        controller.FloatPane(panes[1], new Avalonia.Point(12, 24));

        var state = controller.CaptureLayout(260, 280, 200);
        var json = SastrugiDockLayoutSerializer.ToJson(state);
        var restored = SastrugiDockLayoutSerializer.TryFromJson(json);
        Assert.NotNull(restored);

        panes[0].Zone = SastrugiDockZone.Bottom;
        panes[1].Zone = SastrugiDockZone.Left;
        controller.ApplyPaneMetadata(restored!, panes);

        Assert.Equal(SastrugiDockZone.Left, panes[0].Zone);
        Assert.Equal(SastrugiDockZone.Float, panes[1].Zone);
        Assert.Equal(12, panes[1].FloatLeft);
        Assert.Equal(24, panes[1].FloatTop);
        Assert.Equal(260, restored!.LeftToolPaneWidth);
        Assert.Equal(280, restored.RightToolPaneWidth);
    }

    [Fact]
    public void SastrugiDockLayoutPersistence_save_and_load_round_trips()
    {
        var path = Path.Combine(Path.GetTempPath(), "SastrugiUI.Tests", $"dock-layout-{Guid.NewGuid():N}.json");
        try
        {
            var state = new SastrugiDockLayoutState
            {
                LeftToolPaneWidth = 255,
                RightToolPaneWidth = 310,
                BottomToolPaneHeight = 175,
                ToolPanes =
                [
                    new SastrugiDockPaneLayoutEntry
                    {
                        Id = Guid.NewGuid(),
                        Title = "Hierarchy",
                        Zone = SastrugiDockZone.Left,
                        Kind = SastrugiDockPaneKind.Tool,
                        PreferredLength = 255,
                        Order = 0,
                        IsVisible = true,
                    },
                    new SastrugiDockPaneLayoutEntry
                    {
                        Id = Guid.NewGuid(),
                        Title = "Agent",
                        Zone = SastrugiDockZone.Float,
                        Kind = SastrugiDockPaneKind.Float,
                        PreferredLength = 320,
                        Order = 1,
                        DockBackZone = SastrugiDockZone.Right,
                        FloatLeft = 40,
                        FloatTop = 60,
                        FloatWidth = 400,
                        FloatHeight = 300,
                    },
                ],
            };

            Assert.True(SastrugiDockLayoutPersistence.TrySaveLayoutToFile(path, state));
            Assert.True(SastrugiDockLayoutPersistence.TryLoadLayoutFromFile(path, out var loaded));
            Assert.NotNull(loaded);
            Assert.Equal(255, loaded!.LeftToolPaneWidth);
            Assert.Equal(310, loaded.RightToolPaneWidth);
            Assert.Equal(175, loaded.BottomToolPaneHeight);
            Assert.Equal(2, loaded.ToolPanes.Count);
            Assert.Equal(SastrugiDockZone.Float, loaded.ToolPanes[1].Zone);
            Assert.Equal(40, loaded.ToolPanes[1].FloatLeft);
            Assert.Equal(SastrugiDockZone.Right, loaded.ToolPanes[1].DockBackZone);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}

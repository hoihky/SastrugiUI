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
}

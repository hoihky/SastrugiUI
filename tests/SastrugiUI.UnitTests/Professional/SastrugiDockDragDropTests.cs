using System.Collections.ObjectModel;
using Avalonia;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class SastrugiDockDragDropTests
{
    [Fact]
    public void SastrugiDockDropZoneAdvisor_maps_edges_and_center()
    {
        var bounds = new Rect(0, 0, 1000, 800);
        Assert.Equal(SastrugiDockZone.Left, SastrugiDockDropZoneAdvisor.Resolve(bounds, new Point(50, 400)));
        Assert.Equal(SastrugiDockZone.Right, SastrugiDockDropZoneAdvisor.Resolve(bounds, new Point(950, 400)));
        Assert.Equal(SastrugiDockZone.Bottom, SastrugiDockDropZoneAdvisor.Resolve(bounds, new Point(500, 750)));
        Assert.Equal(SastrugiDockZone.Float, SastrugiDockDropZoneAdvisor.Resolve(bounds, new Point(500, 400)));
    }

    [Fact]
    public void SastrugiDockDropZoneAdvisor_uses_document_host_edges_when_pointer_inside_document()
    {
        var manager = new Rect(0, 0, 1000, 800);
        var document = new Rect(200, 0, 600, 600);
        Assert.Equal(SastrugiDockZone.Left, SastrugiDockDropZoneAdvisor.ResolveForDockHost(manager, document, new Point(230, 300)));
        Assert.Equal(SastrugiDockZone.Right, SastrugiDockDropZoneAdvisor.ResolveForDockHost(manager, document, new Point(750, 300)));
        Assert.Equal(SastrugiDockZone.Bottom, SastrugiDockDropZoneAdvisor.ResolveForDockHost(manager, document, new Point(500, 560)));
        Assert.Equal(SastrugiDockZone.Float, SastrugiDockDropZoneAdvisor.ResolveForDockHost(manager, document, new Point(500, 300)));
    }

    [Fact]
    public void SastrugiDockDropZoneAdvisor_returns_null_outside_bounds()
    {
        var bounds = new Rect(0, 0, 100, 100);
        Assert.Null(SastrugiDockDropZoneAdvisor.Resolve(bounds, new Point(-1, 50)));
    }

    [Fact]
    public void ApplyDrop_float_sets_position()
    {
        var pane = new SastrugiDockPane("Palette", null, SastrugiDockZone.Right);
        var controller = new SastrugiDockManagerController();
        controller.ApplyDrop(pane, SastrugiDockZone.Float, new Point(120, 80));
        Assert.Equal(SastrugiDockZone.Float, pane.Zone);
        Assert.Equal(120, pane.FloatLeft);
        Assert.Equal(80, pane.FloatTop);
        Assert.Equal(SastrugiDockZone.Right, pane.DockBackZone);
    }

    [Fact]
    public void ApplyDrop_same_zone_only_updates_selection()
    {
        var pane = new SastrugiDockPane("A", null, SastrugiDockZone.Left);
        var other = new SastrugiDockPane("B", null, SastrugiDockZone.Left) { IsSelected = true };
        var controller = new SastrugiDockManagerController
        {
            ToolPanes = new ObservableCollection<SastrugiDockPane> { pane, other },
        };
        controller.ApplyDrop(pane, SastrugiDockZone.Left, default);
        Assert.True(pane.IsSelected);
        Assert.False(other.IsSelected);
    }

    [Fact]
    public void FloatPane_remembers_dock_back_zone()
    {
        var pane = new SastrugiDockPane("Out", null, SastrugiDockZone.Bottom);
        var controller = new SastrugiDockManagerController();
        controller.FloatPane(pane);
        Assert.Equal(SastrugiDockZone.Bottom, pane.DockBackZone);
        controller.DockBack(pane);
        Assert.Equal(SastrugiDockZone.Bottom, pane.Zone);
    }

    [Fact]
    public void DockBack_uses_pane_dock_back_zone()
    {
        var pane = new SastrugiDockPane("X", null, SastrugiDockZone.Left) { DockBackZone = SastrugiDockZone.Right };
        pane.Zone = SastrugiDockZone.Float;
        var controller = new SastrugiDockManagerController();
        controller.DockBack(pane);
        Assert.Equal(SastrugiDockZone.Right, pane.Zone);
    }

    [Fact]
    public void Capture_layout_includes_float_coordinates()
    {
        var pane = new SastrugiDockPane("Float", null, SastrugiDockZone.Float)
        {
            FloatLeft = 40,
            FloatTop = 60,
            FloatWidth = 300,
            FloatHeight = 200,
        };
        var controller = new SastrugiDockManagerController
        {
            ToolPanes = new ObservableCollection<SastrugiDockPane> { pane },
        };

        var entry = controller.CaptureLayout(200, 200, 120).ToolPanes[0];
        Assert.Equal(40, entry.FloatLeft);
        Assert.Equal(60, entry.FloatTop);
        Assert.Equal(300, entry.FloatWidth);
    }

    [Fact]
    public void SastrugiDockManager_complete_dock_drag_docks_to_left_zone()
    {
        var pane = new SastrugiDockPane("Tool", null, SastrugiDockZone.Right);
        var manager = new SastrugiDockManager
        {
            Width = 800,
            Height = 600,
            ToolPanes = new ObservableCollection<SastrugiDockPane> { pane },
        };

        manager.BeginDockDrag(pane);
        manager.UpdateDockDrag(new Point(40, 300));
        manager.CompleteDockDrag(new Point(40, 300));
        Assert.Equal(SastrugiDockZone.Left, pane.Zone);
    }

    [Fact]
    public void SastrugiDockManager_cancel_dock_drag_leaves_zone_unchanged()
    {
        var pane = new SastrugiDockPane("Tool", null, SastrugiDockZone.Right);
        var manager = new SastrugiDockManager
        {
            Width = 800,
            Height = 600,
            ToolPanes = new ObservableCollection<SastrugiDockPane> { pane },
        };

        manager.BeginDockDrag(pane);
        manager.CancelDockDrag();
        Assert.Equal(SastrugiDockZone.Right, pane.Zone);
    }
}

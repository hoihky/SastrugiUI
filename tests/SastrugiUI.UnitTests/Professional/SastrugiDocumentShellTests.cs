using Avalonia;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class SastrugiDocumentShellTests
{
    [Fact]
    public void SastrugiDocumentShellController_float_remembers_dock_back()
    {
        var document = new SastrugiDocument("Doc") { ShellPlacement = SastrugiDocumentShellPlacement.Central };
        var controller = new SastrugiDocumentShellController();
        controller.ApplyPlacement(document, SastrugiDocumentShellPlacement.Float, new Point(40, 50));
        Assert.Equal(SastrugiDocumentShellPlacement.Float, document.ShellPlacement);
        Assert.Equal(SastrugiDocumentShellPlacement.Central, document.ShellDockBack);
        Assert.Equal(40, document.ShellFloatLeft);
        Assert.Equal(50, document.ShellFloatTop);
        controller.DockBack(document);
        Assert.Equal(SastrugiDocumentShellPlacement.Central, document.ShellPlacement);
    }

    [Fact]
    public void SastrugiDocumentShellController_apply_dock_zone_maps_document_to_central()
    {
        var document = new SastrugiDocument("Doc");
        var controller = new SastrugiDocumentShellController();
        controller.ApplyDockZone(document, SastrugiDockZone.Document, default);
        Assert.Equal(SastrugiDocumentShellPlacement.Central, document.ShellPlacement);
        controller.ApplyDockZone(document, SastrugiDockZone.Left, default);
        Assert.Equal(SastrugiDocumentShellPlacement.Left, document.ShellPlacement);
    }

    [Fact]
    public void SastrugiDockLayoutDocumentShell_round_trips_placement()
    {
        var doc = new SastrugiDocument("A") { ShellPlacement = SastrugiDocumentShellPlacement.Right };
        var list = new List<ISastrugiDocument> { doc };
        var captured = SastrugiDockLayoutDocumentShell.Capture(list);
        doc.ShellPlacement = SastrugiDocumentShellPlacement.Central;
        SastrugiDockLayoutDocumentShell.Apply(captured, list);
        Assert.Equal(SastrugiDocumentShellPlacement.Right, doc.ShellPlacement);
    }

    [Fact]
    public void SastrugiDocumentWellController_filters_by_placement()
    {
        var left = new SastrugiDocument("Left") { ShellPlacement = SastrugiDocumentShellPlacement.Left };
        var central = new SastrugiDocument("Central");
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new[] { left, central },
            PlacementFilter = SastrugiDocumentShellPlacement.Central,
        };
        Assert.Single(controller.Documents);
        Assert.Same(central, controller.Documents[0]);
        controller.PlacementFilter = SastrugiDocumentShellPlacement.Left;
        Assert.Single(controller.Documents);
        Assert.Same(left, controller.Documents[0]);
    }
}

namespace SastrugiUI.Controls.Professional;

/// <summary>Serializable layout snapshot (no document payloads).</summary>
public sealed class SastrugiDockLayoutState
{
    public double LeftToolPaneWidth { get; init; } = 260;

    public double RightToolPaneWidth { get; init; } = 280;

    public double BottomToolPaneHeight { get; init; } = 200;

    public IReadOnlyList<SastrugiDockPaneLayoutEntry> ToolPanes { get; init; } = Array.Empty<SastrugiDockPaneLayoutEntry>();

    public IReadOnlyList<SastrugiDocumentLayoutEntry> DocumentShell { get; init; } = Array.Empty<SastrugiDocumentLayoutEntry>();
}

public sealed class SastrugiDocumentLayoutEntry
{
    public Guid Id { get; init; }

    public SastrugiDocumentShellPlacement ShellPlacement { get; init; } = SastrugiDocumentShellPlacement.Central;

    public SastrugiDocumentShellPlacement ShellDockBack { get; init; } = SastrugiDocumentShellPlacement.Central;

    public double ShellFloatLeft { get; init; } = double.NaN;

    public double ShellFloatTop { get; init; } = double.NaN;
}

public sealed class SastrugiDockPaneLayoutEntry
{
    public Guid Id { get; init; }

    public string Title { get; init; } = "";

    public SastrugiDockZone Zone { get; init; }

    public SastrugiDockPaneKind Kind { get; init; }

    public double PreferredLength { get; init; }

    public bool IsVisible { get; init; } = true;

    public int Order { get; init; }

    public SastrugiDockZone DockBackZone { get; init; } = SastrugiDockZone.Left;

    public double FloatLeft { get; init; } = double.NaN;

    public double FloatTop { get; init; } = double.NaN;

    public double FloatWidth { get; init; } = 320;

    public double FloatHeight { get; init; } = 220;
}

using System.Collections;
using System.Linq;
using Avalonia;

namespace SastrugiUI.Controls.Professional;

/// <summary>Dock layout rules decoupled from the visual tree (testable).</summary>
public sealed class SastrugiDockManagerController
{
    private IEnumerable? toolPanes;

    public IEnumerable? ToolPanes
    {
        get => toolPanes;
        set => toolPanes = value;
    }

    public IReadOnlyList<SastrugiDockPane> GetPanesInZone(SastrugiDockZone zone) =>
        Snapshot()
            .Where(p => p.Zone == zone && p.IsVisible)
            .OrderBy(p => p.Order)
            .ThenBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public IReadOnlyList<SastrugiDockPane> GetFloatingPanes() => GetPanesInZone(SastrugiDockZone.Float);

    public bool HasVisibleToolsInZone(SastrugiDockZone zone) =>
        zone != SastrugiDockZone.Document && GetPanesInZone(zone).Count > 0;

    public SastrugiDockPane? ResolveSelectedPane(SastrugiDockZone zone)
    {
        var panes = GetPanesInZone(zone);
        if (panes.Count == 0)
            return null;
        return panes.FirstOrDefault(p => p.IsSelected) ?? panes[0];
    }

    public void EnsureSelection(SastrugiDockZone zone)
    {
        var panes = GetPanesInZone(zone);
        if (panes.Count == 0)
            return;
        if (panes.Any(p => p.IsSelected))
            return;
        panes[0].IsSelected = true;
    }

    public void SelectPane(SastrugiDockPane pane)
    {
        ArgumentNullException.ThrowIfNull(pane);
        foreach (var candidate in Snapshot().Where(p => p.Zone == pane.Zone))
            candidate.IsSelected = ReferenceEquals(candidate, pane);
    }

    public bool TryAddPane(SastrugiDockPane pane, IList? mutableList)
    {
        ArgumentNullException.ThrowIfNull(pane);
        if (mutableList is null)
            return false;
        if (Snapshot().Any(p => p.Id == pane.Id))
            return false;
        mutableList.Add(pane);
        return true;
    }

    public bool TryRemovePane(SastrugiDockPane pane, IList? mutableList)
    {
        ArgumentNullException.ThrowIfNull(pane);
        if (mutableList is null)
            return false;
        for (var i = 0; i < mutableList.Count; i++)
        {
            if (mutableList[i] is SastrugiDockPane candidate && candidate.Id == pane.Id)
            {
                mutableList.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public void FloatPane(SastrugiDockPane pane, Point? floatPosition = null)
    {
        ArgumentNullException.ThrowIfNull(pane);
        if (pane.Zone != SastrugiDockZone.Float)
            pane.DockBackZone = pane.Zone is SastrugiDockZone.Document or SastrugiDockZone.Float
                ? SastrugiDockZone.Left
                : pane.Zone;
        pane.Zone = SastrugiDockZone.Float;
        pane.Kind = SastrugiDockPaneKind.Float;
        pane.IsSelected = true;
        if (floatPosition is not null)
        {
            pane.FloatLeft = floatPosition.Value.X;
            pane.FloatTop = floatPosition.Value.Y;
        }
    }

    public void DockPane(SastrugiDockPane pane, SastrugiDockZone targetZone)
    {
        ArgumentNullException.ThrowIfNull(pane);
        if (targetZone == SastrugiDockZone.Document)
            throw new ArgumentException("Document zone is reserved for SastrugiDocumentWell.", nameof(targetZone));
        if (targetZone == SastrugiDockZone.Float)
        {
            FloatPane(pane);
            return;
        }

        pane.Zone = targetZone;
        pane.Kind = SastrugiDockPaneKind.Tool;
        pane.DockBackZone = targetZone;
        SelectPane(pane);
    }

    public void ApplyDrop(SastrugiDockPane pane, SastrugiDockZone targetZone, Point dropPointInManager)
    {
        ArgumentNullException.ThrowIfNull(pane);
        if (targetZone == SastrugiDockZone.Float)
            FloatPane(pane, dropPointInManager);
        else if (pane.Zone != targetZone)
            DockPane(pane, targetZone);
        else
            SelectPane(pane);
    }

    public void DockBack(SastrugiDockPane pane) => DockPane(pane, pane.DockBackZone);

    public SastrugiDockLayoutState CaptureLayout(double leftWidth, double rightWidth, double bottomHeight)
    {
        var entries = Snapshot()
            .Where(p => p.Zone != SastrugiDockZone.Document)
            .OrderBy(p => p.Zone)
            .ThenBy(p => p.Order)
            .Select(p => new SastrugiDockPaneLayoutEntry
            {
                Id = p.Id,
                Title = p.Title,
                Zone = p.Zone,
                Kind = p.Kind,
                PreferredLength = p.PreferredLength,
                IsVisible = p.IsVisible,
                Order = p.Order,
                DockBackZone = p.DockBackZone,
                FloatLeft = p.FloatLeft,
                FloatTop = p.FloatTop,
                FloatWidth = p.FloatWidth,
                FloatHeight = p.FloatHeight,
            })
            .ToList();

        return new SastrugiDockLayoutState
        {
            LeftToolPaneWidth = leftWidth,
            RightToolPaneWidth = rightWidth,
            BottomToolPaneHeight = bottomHeight,
            ToolPanes = entries,
        };
    }

    public void ApplyPaneMetadata(SastrugiDockLayoutState state, IList? mutableList)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (mutableList is null)
            return;

        var existing = Snapshot().ToDictionary(p => p.Id);
        foreach (var entry in state.ToolPanes)
        {
            if (existing.TryGetValue(entry.Id, out var pane))
            {
                pane.Title = entry.Title;
                pane.Zone = entry.Zone;
                pane.Kind = entry.Kind;
                pane.PreferredLength = entry.PreferredLength;
                pane.IsVisible = entry.IsVisible;
                pane.Order = entry.Order;
                pane.DockBackZone = entry.DockBackZone;
                pane.FloatLeft = entry.FloatLeft;
                pane.FloatTop = entry.FloatTop;
                pane.FloatWidth = entry.FloatWidth;
                pane.FloatHeight = entry.FloatHeight;
            }
            else
            {
                mutableList.Add(new SastrugiDockPane(entry.Id, entry.Title, null, entry.Zone)
                {
                    Kind = entry.Kind,
                    PreferredLength = entry.PreferredLength,
                    IsVisible = entry.IsVisible,
                    Order = entry.Order,
                    DockBackZone = entry.DockBackZone,
                    FloatLeft = entry.FloatLeft,
                    FloatTop = entry.FloatTop,
                    FloatWidth = entry.FloatWidth,
                    FloatHeight = entry.FloatHeight,
                });
            }
        }
    }

    private IEnumerable<SastrugiDockPane> Snapshot()
    {
        if (toolPanes is null)
            yield break;
        foreach (var item in toolPanes)
        {
            if (item is SastrugiDockPane pane)
                yield return pane;
        }
    }
}

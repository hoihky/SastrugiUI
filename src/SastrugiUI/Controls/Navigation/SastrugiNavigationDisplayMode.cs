namespace SastrugiUI.Controls;

/// <summary>Navigation chrome for <see cref="SastrugiNavigationView"/>.</summary>
public enum SastrugiNavigationDisplayMode
{
    /// <summary>Pick expanded, compact, or bottom from width (<see cref="SastrugiBreakpoint"/>).</summary>
    Auto,

    /// <summary>Full sidebar with labels (desktop).</summary>
    Expanded,

    /// <summary>Narrow icon sidebar.</summary>
    Compact,

    /// <summary>Bottom bar; sidebar hidden.</summary>
    Bottom,
}

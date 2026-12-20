using System.Windows.Input;

namespace SastrugiUI.Controls;

/// <summary>Segment in <see cref="SastrugiBreadcrumb"/>.</summary>
public class SastrugiBreadcrumbItem
{
    public string? Title { get; set; }

    public bool IsCurrent { get; set; }

    public ICommand? Command { get; set; }
}

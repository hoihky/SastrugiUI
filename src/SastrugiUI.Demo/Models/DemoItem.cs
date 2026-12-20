using System;
using Avalonia.Controls;
using SastrugiUI.Icons;

namespace SastrugiUI.Demo.Models;

public sealed class DemoItem
{
    public DemoItem(string title, Func<Control> createView, SastrugiIconKind icon = SastrugiIconKind.LayoutGrid)
    {
        Title = title;
        CreateView = createView;
        Icon = icon;
    }

    public string Title { get; }
    public SastrugiIconKind Icon { get; }
    public Func<Control> CreateView { get; }
}

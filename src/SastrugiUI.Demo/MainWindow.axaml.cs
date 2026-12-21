using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Demo.Models;
using SastrugiUI.Demo.Views.Demos;
using SastrugiUI.Icons;

namespace SastrugiUI.Demo;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, Control> detailCache = new();

    public MainWindow()
    {
        InitializeComponent();

        NavList.ItemsSource = new DemoItem[]
        {
            new("Overview", () => new OverviewDemo(), SastrugiIconKind.Home),
            new("Typography", () => new TypographyDemo(), SastrugiIconKind.List),
            new("Icons", () => new IconsDemo(), SastrugiIconKind.Layers),
            new("Buttons", () => new ButtonsDemo(), SastrugiIconKind.Add),
            new("Avatar", () => new AvatarDemo(), SastrugiIconKind.Image),
            new("Chip", () => new ChipDemo(), SastrugiIconKind.Sliders),
            new("Badge", () => new BadgeDemo(), SastrugiIconKind.Check),
            new("Feedback", () => new FeedbackDemo(), SastrugiIconKind.Layers),
            new("Mobile", () => new MobileDemo(), SastrugiIconKind.LayoutGrid),
            new("Navigation", () => new NavigationDemo(), SastrugiIconKind.LayoutGrid),
            new("App chrome", () => new AppChromeDemo(), SastrugiIconKind.LayoutGrid),
            new("App templates", () => new AppTemplatesDemo(), SastrugiIconKind.LayoutGrid),
            new("Forms", () => new FormsDemo(), SastrugiIconKind.Sliders),
            new("Data presentation", () => new DataPresentationDemo(), SastrugiIconKind.Table),
            new("Menus", () => new MenuDemo(), SastrugiIconKind.List),
            new("Pickers", () => new PickersDemo(), SastrugiIconKind.LayoutGrid),
            new("Layout", () => new LayoutDemo(), SastrugiIconKind.LayoutGrid),
            new("Primitives", () => new PrimitivesDemo(), SastrugiIconKind.Layers),
            new("Text field", () => new TextFieldDemo(), SastrugiIconKind.Search),
            new("Checkbox & Switch", () => new CheckboxSwitchDemo(), SastrugiIconKind.Check),
            new("Select", () => new SelectDemo(), SastrugiIconKind.ChevronDown),
            new("List", () => new ListDemo(), SastrugiIconKind.List),
            new("Accordion", () => new AccordionDemo(), SastrugiIconKind.Layers),
            new("Placeholder", () => new PlaceholderDemo(), SastrugiIconKind.LayoutGrid),
            new("Diagram", () => new DiagramDemo(), SastrugiIconKind.Layers),
            new("CheckedListBox", () => new CheckedListBoxDemo(), SastrugiIconKind.Check),
            new("Filter editor", () => new FilterEditorDemo(), SastrugiIconKind.Filter),
            new("Virtual DataGrid", () => new VirtualDataGridDemo(), SastrugiIconKind.Table),
            new("Video timeline", () => new VideoTimelineDemo(), SastrugiIconKind.Video),
            new("Professional", () => new ProfessionalDemo(), SastrugiIconKind.Sliders),
            new("Command surfaces", () => new CommandSurfacesDemo(), SastrugiIconKind.List),
        };

        NavList.SelectionChanged += (_, _) => ApplySelection();
        NavList.SelectedIndex = 0;
        ApplySelection();
    }

    private void ApplySelection()
    {
        if (NavList.SelectedItem is not DemoItem item)
            return;

        if (!detailCache.TryGetValue(item.Title, out var view))
        {
            view = item.CreateView();
            detailCache[item.Title] = view;
        }

        // Clear first so a cached Control is detached before re-parenting into the host.
        DetailHost.Content = null;
        DetailHost.Content = view;
    }

    private void OnOpenSettingsDrawer(object? sender, RoutedEventArgs e) =>
        SettingsDrawer.Show();
}

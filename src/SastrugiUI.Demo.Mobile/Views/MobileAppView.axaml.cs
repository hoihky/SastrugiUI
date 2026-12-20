using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using SastrugiUI.Controls;
using SastrugiUI.Demo.Mobile.Views.Demos;
using SastrugiUI.Icons;

namespace SastrugiUI.Demo.Mobile.Views;

public partial class MobileAppView : UserControl
{
    private readonly Dictionary<string, Control> pageCache = new();

    public MobileAppView()
    {
        InitializeComponent();

        SastrugiActionSheet.Attach(ActionSheetHost);
        SastrugiMessageBox.Attach(DialogHost);

        ShellNav.Items.Add(CreateNavItem("Primitives", SastrugiIconKind.Layers, () => new MobilePrimitivesDemo()));
        ShellNav.Items.Add(CreateNavItem("Navigation", SastrugiIconKind.LayoutGrid, () => new MobileNavigationDemo()));
        ShellNav.Items.Add(CreateNavItem("Forms", SastrugiIconKind.Sliders, () => new MobileFormsDemo()));
        ShellNav.Items.Add(CreateNavItem("Feedback", SastrugiIconKind.Check, () => new MobileFeedbackDemo()));

        ShellNav.SelectionChanged += (_, _) => ShowSelectedPage();
        ShellNav.SelectedIndex = 0;
        ShowSelectedPage();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (TopLevel.GetTopLevel(this) is { } topLevel)
            TopLevel.SetAutoSafeAreaPadding(topLevel, false);
    }

    public SastrugiSheetHost SheetHost => ActionSheetHost;

    public SastrugiSnackbarHost SnackbarHostControl => SnackbarHost;

    private static SastrugiNavigationViewItem CreateNavItem(string label, SastrugiIconKind icon, Func<Control> factory) =>
        new()
        {
            Label = label,
            IconKind = icon,
            Tag = factory,
        };

    private void ShowSelectedPage()
    {
        if (ShellNav.SelectedItem is not SastrugiNavigationViewItem item || item.Tag is not Func<Control> factory)
            return;

        var key = item.Label ?? string.Empty;
        if (!pageCache.TryGetValue(key, out var page))
        {
            page = factory();
            pageCache[key] = page;
        }

        ShellNav.Content = page;
    }
}

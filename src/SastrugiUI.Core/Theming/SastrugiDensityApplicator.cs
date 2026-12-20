using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace SastrugiUI.Core.Theming;

internal static class SastrugiDensityApplicator
{
    private static readonly string[] OverrideKeys =
    [
        SastrugiDensityKeys.ButtonPadding,
        SastrugiDensityKeys.ButtonMinHeight,
        SastrugiDensityKeys.NavPillPadding,
        SastrugiDensityKeys.NavPillMinHeight,
        SastrugiDensityKeys.FieldPadding,
        SastrugiDensityKeys.FieldMinHeight,
        SastrugiDensityKeys.ComboPadding,
        SastrugiDensityKeys.ComboMinHeight,
        SastrugiDensityKeys.ListItemPadding,
        SastrugiDensityKeys.ListItemMinHeight,
        SastrugiDensityKeys.NavItemPadding,
        SastrugiDensityKeys.ListBoxPadding,
        SastrugiDensityKeys.PickerPadding,
        SastrugiDensityKeys.PickerMinHeight,
        SastrugiDensityKeys.ToggleMinHeight,
        SastrugiDensityKeys.PlaySize,
        SastrugiDensityKeys.PlayPadding,
    ];

    public static void Apply(IResourceHost host, SastrugiDensity density)
    {
        if (host is not Application { Resources: { } resources })
            return;

        if (density == SastrugiDensity.Comfortable)
        {
            ClearOverrides(resources);
            return;
        }

        resources[SastrugiDensityKeys.ButtonPadding] = new Thickness(12, 6);
        resources[SastrugiDensityKeys.ButtonMinHeight] = 32.0;
        resources[SastrugiDensityKeys.NavPillPadding] = new Thickness(24, 8);
        resources[SastrugiDensityKeys.NavPillMinHeight] = 40.0;
        resources[SastrugiDensityKeys.FieldPadding] = new Thickness(12, 8);
        resources[SastrugiDensityKeys.FieldMinHeight] = 36.0;
        resources[SastrugiDensityKeys.ComboPadding] = new Thickness(12, 8);
        resources[SastrugiDensityKeys.ComboMinHeight] = 36.0;
        resources[SastrugiDensityKeys.ListItemPadding] = new Thickness(10, 8);
        resources[SastrugiDensityKeys.ListItemMinHeight] = 32.0;
        resources[SastrugiDensityKeys.NavItemPadding] = new Thickness(10, 8);
        resources[SastrugiDensityKeys.ListBoxPadding] = new Thickness(2);
        resources[SastrugiDensityKeys.PickerPadding] = new Thickness(12, 8, 0, 8);
        resources[SastrugiDensityKeys.PickerMinHeight] = 36.0;
        resources[SastrugiDensityKeys.ToggleMinHeight] = 32.0;
        resources[SastrugiDensityKeys.PlaySize] = 48.0;
        resources[SastrugiDensityKeys.PlayPadding] = new Thickness(10);
    }

    private static void ClearOverrides(IResourceDictionary resources)
    {
        foreach (var key in OverrideKeys)
            resources.Remove(key);
    }
}

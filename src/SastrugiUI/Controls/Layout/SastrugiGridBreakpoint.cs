namespace SastrugiUI.Controls;

/// <summary>Responsive column resolution for layout grids (aligned with <see cref="SastrugiBreakpoint"/>).</summary>
public static class SastrugiGridBreakpoint
{
    public static int ResolveColumns(double width, SastrugiResponsiveColumnProfile? profile = null)
    {
        profile ??= SastrugiResponsiveColumnProfile.Default;

        if (width < SastrugiBreakpoint.MobileSmall)
            return profile.MobileSmall;
        if (width < SastrugiBreakpoint.Mobile)
            return profile.Mobile;
        if (width < SastrugiBreakpoint.Tablet)
            return profile.Tablet;
        if (width < SastrugiBreakpoint.TabletLarge)
            return profile.TabletLarge;
        if (width < SastrugiBreakpoint.DesktopSmall)
            return profile.DesktopSmall;
        if (width < SastrugiBreakpoint.Desktop)
            return profile.Desktop;

        return profile.LargeDesktop;
    }
}

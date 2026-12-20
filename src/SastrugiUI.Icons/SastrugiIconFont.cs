using Avalonia.Media;

namespace SastrugiUI.Icons;

/// <summary>Optional symbol font mapping (Segoe Fluent Icons code points on Windows).</summary>
public static class SastrugiIconFont
{
    public static FontFamily FamilyWithFallback { get; } = new(
        "Segoe Fluent Icons,Segoe MDL2 Assets,avares://Avalonia.Fonts.Inter/Assets#Inter");

    public static string? TryGetGlyph(SastrugiIconKind kind) =>
        kind switch
        {
            SastrugiIconKind.Search => "\uE721",
            SastrugiIconKind.Close => "\uE711",
            SastrugiIconKind.ChevronDown => "\uE70D",
            SastrugiIconKind.ChevronRight => "\uE76C",
            SastrugiIconKind.Check => "\uE73E",
            SastrugiIconKind.Add => "\uE710",
            SastrugiIconKind.Remove => "\uE738",
            SastrugiIconKind.Play => "\uE768",
            SastrugiIconKind.Pause => "\uE769",
            SastrugiIconKind.Home => "\uE80F",
            SastrugiIconKind.Settings => "\uE713",
            _ => null,
        };
}

namespace SastrugiUI.Core;

using SastrugiUI.Core.Theming;

/// <summary>
/// Obsolete convenience aliases; prefer <see cref="SastrugiTokenKeys"/> for new code.
/// </summary>
public static class SastrugiResourceKeys
{
    public const string Background = SastrugiTokenKeys.Brush.Background;
    public const string Surface = SastrugiTokenKeys.Brush.Surface;
    public const string SurfaceElevated = SastrugiTokenKeys.Brush.SurfaceElevated;
    public const string TextPrimary = SastrugiTokenKeys.Brush.TextPrimary;
    public const string TextSecondary = SastrugiTokenKeys.Brush.TextSecondary;
    public const string Accent = SastrugiTokenKeys.Brush.Accent;
    public const string OnAccent = SastrugiTokenKeys.Brush.OnAccent;
    public const string Border = SastrugiTokenKeys.Brush.Border;
    public const string Negative = SastrugiTokenKeys.Brush.Danger;
    public const string Warning = SastrugiTokenKeys.Brush.Warning;
    public const string Announcement = SastrugiTokenKeys.Brush.Info;

    /// <summary>Obsolete; use <see cref="TextPrimary"/> or <c>SastrugiTextPrimaryBrush</c>.</summary>
    public const string SpotifyTextPrimary = "SpotifyTextPrimaryBrush";

    /// <summary>Obsolete; use <see cref="Accent"/> or <c>SastrugiAccentBrush</c>.</summary>
    public const string SpotifyAccentGreen = "SpotifyAccentGreenBrush";
}

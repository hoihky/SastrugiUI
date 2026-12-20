namespace SastrugiUI.Core.Theming;

/// <summary>
/// Stable resource keys for the Sastrugi design token layer (<c>SastrugiTokens.axaml</c>).
/// Use with <see cref="Avalonia.Controls.ResourceDictionary"/> or <c>DynamicResource</c> in XAML.
/// </summary>
public static class SastrugiTokenKeys
{
    public static class Brush
    {
        public const string Background = "SastrugiBackgroundBrush";
        public const string Surface = "SastrugiSurfaceBrush";
        public const string SurfaceElevated = "SastrugiSurfaceElevatedBrush";
        public const string Card = "SastrugiCardBrush";
        public const string CardMid = "SastrugiCardMidBrush";
        public const string TextPrimary = "SastrugiTextPrimaryBrush";
        public const string TextSecondary = "SastrugiTextSecondaryBrush";
        public const string TextSecondaryBright = "SastrugiTextSecondaryBrightBrush";
        public const string TextLight = "SastrugiTextLightBrush";
        public const string Accent = "SastrugiAccentBrush";
        public const string AccentPressed = "SastrugiAccentPressedBrush";
        public const string OnAccent = "SastrugiOnAccentBrush";
        public const string Danger = "SastrugiDangerBrush";
        public const string Warning = "SastrugiWarningBrush";
        public const string Info = "SastrugiInfoBrush";
        public const string Border = "SastrugiBorderBrush";
        public const string BorderStrong = "SastrugiBorderStrongBrush";
        public const string Separator = "SastrugiSeparatorBrush";
        public const string HoverTint = "SastrugiHoverTintBrush";
        public const string ListHover = "SastrugiListHoverBrush";
        public const string SelectedTint = "SastrugiSelectedTintBrush";
        public const string SelectedBorder = "SastrugiSelectedBorderBrush";
        public const string DisabledForeground = "SastrugiDisabledForegroundBrush";
        public const string DisabledBorder = "SastrugiDisabledBorderBrush";
        public const string AvatarFallback = "SastrugiAvatarFallbackBrush";
        public const string BadgeNeutral = "SastrugiBadgeNeutralBrush";
        public const string LightPill = "SastrugiLightPillBrush";
        public const string LightPillText = "SastrugiLightPillTextBrush";
        public const string FocusRing = "SastrugiFocusRingBrush";
        public const string Scrim = "SastrugiScrimBrush";
    }

    /// <summary>8px-based spacing scale (see DESIGN.md).</summary>
    public static class Spacing
    {
        public const string Unit = "SastrugiSpaceUnit";
        public const string Space0 = "SastrugiSpace0";
        public const string Space1Px = "SastrugiSpace1Px";
        public const string Space2Px = "SastrugiSpace2Px";
        public const string Space3Px = "SastrugiSpace3Px";
        public const string Space4Px = "SastrugiSpace4Px";
        public const string Space5Px = "SastrugiSpace5Px";
        public const string Space6Px = "SastrugiSpace6Px";
        public const string Space8Px = "SastrugiSpace8Px";
        public const string Space10Px = "SastrugiSpace10Px";
        public const string Space12Px = "SastrugiSpace12Px";
        public const string Space14Px = "SastrugiSpace14Px";
        public const string Space15Px = "SastrugiSpace15Px";
        public const string Space16Px = "SastrugiSpace16Px";
        public const string Space20Px = "SastrugiSpace20Px";
        public const string SpaceHalf = "SastrugiSpaceHalf";
        public const string Space1 = "SastrugiSpace1";
        public const string Space2 = "SastrugiSpace2";
        public const string Space3 = "SastrugiSpace3";
    }

    public static class Radius
    {
        public const string Minimal = "SastrugiRadiusMinimal";
        public const string Subtle = "SastrugiRadiusSubtle";
        public const string Standard = "SastrugiRadiusStandard";
        public const string Comfortable = "SastrugiRadiusComfortable";
        public const string Medium = "SastrugiRadiusMedium";
        public const string Large = "SastrugiRadiusLarge";
        public const string Pill = "SastrugiRadiusPill";
        public const string Full = "SastrugiRadiusFull";
        public const string Circle = "SastrugiRadiusCircle";
    }

    public static class Elevation
    {
        public const string Level0 = "SastrugiElevation0";
        public const string Level1 = "SastrugiElevation1";
        public const string Level2 = "SastrugiElevation2";
        public const string InsetBorder = "SastrugiElevationInsetBorder";
    }

    public static class Typography
    {
        public const string FontFamilyUi = "SastrugiFontFamilyUi";
        public const string FontFamilyTitle = "SastrugiFontFamilyTitle";
        public const string SizeSectionTitle = "SastrugiFontSizeSectionTitle";
        public const string SizeFeatureHeading = "SastrugiFontSizeFeatureHeading";
        public const string SizeBody = "SastrugiFontSizeBody";
        public const string SizeButton = "SastrugiFontSizeButton";
        public const string SizeCaption = "SastrugiFontSizeCaption";
        public const string SizeSmall = "SastrugiFontSizeSmall";
        public const string SizeBadge = "SastrugiFontSizeBadge";
        public const string SizeMicro = "SastrugiFontSizeMicro";
        public const string WeightRegular = "SastrugiFontWeightRegular";
        public const string WeightSemiBold = "SastrugiFontWeightSemiBold";
        public const string WeightBold = "SastrugiFontWeightBold";
        public const string LineHeightTight = "SastrugiLineHeightTight";
        public const string LineHeightSectionTitle = "SastrugiLineHeightSectionTitle";
        public const string LineHeightNormal = "SastrugiLineHeightNormal";
        public const string LineHeightCaption = "SastrugiLineHeightCaption";
        public const string LineHeightSmall = "SastrugiLineHeightSmall";
        public const string LineHeightBadge = "SastrugiLineHeightBadge";
        public const string LineHeightButton = "SastrugiLineHeightButton";
        public const string LineHeightMicro = "SastrugiLineHeightMicro";
        public const string LetterSpacingButton = "SastrugiLetterSpacingButton";
        public const string LetterSpacingButtonUpper = "SastrugiLetterSpacingButtonUpper";
    }

    public static class Focus
    {
        public const string RingThickness = "SastrugiFocusRingThickness";
    }

    public static class Feedback
    {
        public const string BorderThickness = "SastrugiFeedbackBorderThickness";
    }

    public static class Icon
    {
        public const string SizeSmall = "SastrugiIconSizeSmall";
        public const string SizeMedium = "SastrugiIconSizeMedium";
        public const string SizeLarge = "SastrugiIconSizeLarge";
    }

    /// <summary>Shared motion durations and easing keys (<c>SastrugiTokens.axaml</c> motion region).</summary>
    public static class Motion
    {
        public const string DurationInstant = "SastrugiMotionDurationInstant";
        public const string DurationFast = "SastrugiMotionDurationFast";
        public const string DurationMedium = "SastrugiMotionDurationMedium";
        public const string DurationSlow = "SastrugiMotionDurationSlow";
        public const string DurationEnter = "SastrugiMotionDurationEnter";
        public const string DurationExit = "SastrugiMotionDurationExit";
        public const string DialogEnterScale = "SastrugiMotionDialogEnterScale";
        public const string SheetEnterOffset = "SastrugiMotionSheetEnterOffset";
        public const string SnackbarEnterOffset = "SastrugiMotionSnackbarEnterOffset";
    }
}

namespace SastrugiUI.Samples.ThemeBuilderApp.Services;

/// <summary>Applies Sastrugi theme options without copying theme XAML.</summary>
public interface IThemeConfigurator
{
    void ApplyVariant(string variantName);

    void ApplyDensity(string densityName);

    void ApplyAccent(string hexColor);
}

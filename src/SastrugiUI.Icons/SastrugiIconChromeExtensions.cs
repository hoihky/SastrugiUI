namespace SastrugiUI.Icons;

public static class SastrugiIconChromeExtensions
{
    public static SastrugiIconSize ToIconSize(this SastrugiIconChrome chrome) =>
        chrome switch
        {
            SastrugiIconChrome.Button => SastrugiIconSize.Small,
            SastrugiIconChrome.Navigation => SastrugiIconSize.Medium,
            SastrugiIconChrome.ListItem => SastrugiIconSize.Medium,
            _ => SastrugiIconSize.Medium,
        };
}

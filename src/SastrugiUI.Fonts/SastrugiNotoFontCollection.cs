using Avalonia.Media.Fonts;

namespace SastrugiUI.Fonts;

internal sealed class SastrugiNotoFontCollection : EmbeddedFontCollection
{
    public SastrugiNotoFontCollection()
        : base(
            new Uri("fonts:SastrugiNoto", UriKind.Absolute),
            new Uri("avares://SastrugiUI.Fonts/Assets/Fonts", UriKind.Absolute))
    {
    }
}

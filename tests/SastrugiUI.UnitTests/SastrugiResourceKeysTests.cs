using SastrugiUI.Core;

namespace SastrugiUI.UnitTests;

public class SastrugiResourceKeysTests
{
    [Fact]
    public void Accent_key_is_non_empty() =>
        Assert.False(string.IsNullOrWhiteSpace(SastrugiResourceKeys.Accent));
}

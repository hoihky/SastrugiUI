using Avalonia.Input;
using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiMenuGesturesTests
{
    [Theory]
    [InlineData(nameof(SastrugiMenuGestures.New), Key.N, KeyModifiers.Control)]
    [InlineData(nameof(SastrugiMenuGestures.Open), Key.O, KeyModifiers.Control)]
    [InlineData(nameof(SastrugiMenuGestures.Save), Key.S, KeyModifiers.Control)]
    [InlineData(nameof(SastrugiMenuGestures.Copy), Key.C, KeyModifiers.Control)]
    [InlineData(nameof(SastrugiMenuGestures.Paste), Key.V, KeyModifiers.Control)]
    [InlineData(nameof(SastrugiMenuGestures.Undo), Key.Z, KeyModifiers.Control)]
    [InlineData(nameof(SastrugiMenuGestures.Delete), Key.Delete, KeyModifiers.None)]
    public void Standard_gestures_use_expected_keys(string propertyName, Key key, KeyModifiers modifiers)
    {
        var gesture = (KeyGesture)typeof(SastrugiMenuGestures).GetProperty(propertyName)!.GetValue(null)!;
        Assert.Equal(key, gesture.Key);
        Assert.Equal(modifiers, gesture.KeyModifiers);
    }
}

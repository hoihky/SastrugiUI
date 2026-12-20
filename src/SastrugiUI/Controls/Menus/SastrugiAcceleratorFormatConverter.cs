using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Input;

namespace SastrugiUI.Controls;

/// <summary>Converts <see cref="KeyGesture"/> to a platform-formatted accelerator string for UI binding.</summary>
public sealed class SastrugiAcceleratorFormatConverter : IValueConverter
{
    public static readonly SastrugiAcceleratorFormatConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is KeyGesture gesture ? SastrugiAccelerator.Format(gesture) : string.Empty;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        SastrugiAccelerator.Parse(value as string);
}

using System.Globalization;
using Avalonia.Data.Converters;

namespace SastrugiUI.Controls;

/// <summary>Formats <see cref="DateTime"/> or <see cref="TimeSpan"/> values using <see cref="SastrugiPickerFormat"/>.</summary>
public sealed class SastrugiPickerFormatConverter : IValueConverter
{
    public static readonly SastrugiPickerFormatConverter DateInstance = new(SastrugiPickerFormatKind.Date);
    public static readonly SastrugiPickerFormatConverter TimeInstance = new(SastrugiPickerFormatKind.Time);
    public static readonly SastrugiPickerFormatConverter LongDateInstance = new(SastrugiPickerFormatKind.LongDate);

    private readonly SastrugiPickerFormatKind _kind;

    private SastrugiPickerFormatConverter(SastrugiPickerFormatKind kind) => _kind = kind;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var formatCulture = parameter switch
        {
            CultureInfo cultureInfo => cultureInfo,
            string name when !string.IsNullOrWhiteSpace(name) => new CultureInfo(name),
            _ => culture
        };

        return _kind switch
        {
            SastrugiPickerFormatKind.Date when value is DateTime dateTime =>
                SastrugiPickerFormat.FormatDate(dateTime, formatCulture),
            SastrugiPickerFormatKind.Date when value is DateTimeOffset offset =>
                SastrugiPickerFormat.FormatDate(offset.DateTime, formatCulture),
            SastrugiPickerFormatKind.LongDate when value is DateTime dateTime =>
                SastrugiPickerFormat.FormatLongDate(dateTime, formatCulture),
            SastrugiPickerFormatKind.LongDate when value is DateTimeOffset offset =>
                SastrugiPickerFormat.FormatLongDate(offset.DateTime, formatCulture),
            SastrugiPickerFormatKind.Time when value is TimeSpan time =>
                SastrugiPickerFormat.FormatTime(time, formatCulture),
            _ => string.Empty
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private enum SastrugiPickerFormatKind
    {
        Date,
        LongDate,
        Time
    }
}

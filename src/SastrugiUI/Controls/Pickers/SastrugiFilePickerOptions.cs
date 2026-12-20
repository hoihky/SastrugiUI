using Avalonia.Platform.Storage;

namespace SastrugiUI.Controls;

/// <summary>Options for <see cref="SastrugiFilePicker"/> dialogs.</summary>
public sealed class SastrugiFilePickerOptions
{
    public string? Title { get; init; }

    public bool AllowMultiple { get; init; }

    public IReadOnlyList<FilePickerFileType>? FileTypes { get; init; }

    public string? SuggestedStartLocation { get; init; }

    public string? SuggestedFileName { get; init; }

    public static SastrugiFilePickerOptions JsonFiles(string? title = null) =>
        new()
        {
            Title = title,
            FileTypes = [FilePickerFileTypes.Json],
        };

    public static SastrugiFilePickerOptions TextFiles(string? title = null) =>
        new()
        {
            Title = title,
            FileTypes = [FilePickerFileTypes.TextPlain],
        };

    public static SastrugiFilePickerOptions AllFiles(string? title = null) =>
        new()
        {
            Title = title,
            FileTypes = [FilePickerFileTypes.All],
        };

    public static SastrugiFilePickerOptions CsvFiles(string? title = null) =>
        new()
        {
            Title = title,
            FileTypes =
            [
                new FilePickerFileType("CSV")
                {
                    Patterns = ["*.csv"],
                    MimeTypes = ["text/csv"],
                },
            ],
        };
}

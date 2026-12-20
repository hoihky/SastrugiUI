namespace SastrugiUI.Controls.Professional;

/// <summary>
/// File-path helpers for dock layout JSON. Serialization stays on
/// <see cref="SastrugiDockLayoutSerializer"/>; this type owns IO only (SRP).
/// </summary>
public static class SastrugiDockLayoutPersistence
{
    public static void SaveLayoutToFile(string path, SastrugiDockLayoutState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(state);

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(path, SastrugiDockLayoutSerializer.ToJson(state));
    }

    public static SastrugiDockLayoutState? LoadLayoutFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (!File.Exists(path))
            return null;

        return SastrugiDockLayoutSerializer.TryFromJson(File.ReadAllText(path));
    }

    public static bool TrySaveLayoutToFile(string path, SastrugiDockLayoutState state)
    {
        try
        {
            SaveLayoutToFile(path, state);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    public static bool TryLoadLayoutFromFile(string path, out SastrugiDockLayoutState? state)
    {
        state = null;
        try
        {
            state = LoadLayoutFromFile(path);
            return state is not null;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }
}

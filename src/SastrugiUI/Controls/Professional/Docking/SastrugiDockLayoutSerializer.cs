using System.Text.Json;
using System.Text.Json.Serialization;

namespace SastrugiUI.Controls.Professional;

/// <summary>Persists <see cref="SastrugiDockLayoutState"/> as JSON for layout restore.</summary>
public static class SastrugiDockLayoutSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string ToJson(SastrugiDockLayoutState state) =>
        JsonSerializer.Serialize(state, Options);

    public static SastrugiDockLayoutState? TryFromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        try
        {
            return JsonSerializer.Deserialize<SastrugiDockLayoutState>(json, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

using System.Text.Json;
using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.Doomsday.Preferences;

internal static class PreferenceValidator
{
    private static readonly Regex Identifier =
        new("^[a-z0-9-]{1,100}$", RegexOptions.CultureInvariant);

    private static bool IsIdentifier(JsonElement value) =>
        value.ValueKind == JsonValueKind.String
        && Identifier.IsMatch(value.GetString() ?? string.Empty);

    private static bool IsBoolean(JsonElement value) =>
        value.ValueKind is JsonValueKind.True or JsonValueKind.False;

    public static bool IsValid(string key, JsonElement value)
    {
        if (key == "countdown")
        {
            return value.ValueKind == JsonValueKind.Null
                || (value.ValueKind == JsonValueKind.String
                    && value.TryGetDateTimeOffset(out _));
        }

        if (key is "selectedPack" or "selectedRoute")
        {
            return IsIdentifier(value);
        }

        if (key == "includeLegacy")
        {
            return IsBoolean(value);
        }

        var parts = key.Split(':');

        if (parts.Length != 2 || !Identifier.IsMatch(parts[1]))
        {
            return false;
        }

        return parts[0] switch
        {
            "universe" => IsBoolean(value),

            "excluded" =>
                value.ValueKind == JsonValueKind.Array
                && value.GetArrayLength() <= 1000
                && value.EnumerateArray().All(IsIdentifier),

            "collections" =>
                value.ValueKind == JsonValueKind.Object
                && value.EnumerateObject().Count() <= 100
                && value.EnumerateObject().All(p =>
                    Identifier.IsMatch(p.Name) && IsBoolean(p.Value)),

            _ => false
        };
    }
}

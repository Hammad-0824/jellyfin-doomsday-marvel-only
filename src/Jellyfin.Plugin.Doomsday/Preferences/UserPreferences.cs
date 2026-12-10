using System.Text.Json;

namespace Jellyfin.Plugin.Doomsday.Preferences;

/// <summary>
/// Persistent personalization settings belonging to one Jellyfin user.
/// </summary>
public sealed class UserPreferences
{
    public int SchemaVersion { get; set; } = 1;

    public long Revision { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Dictionary<string, JsonElement> Settings { get; set; } =
        new(StringComparer.Ordinal);
}

/// <summary>
/// Updates only the supplied preference settings.
/// </summary>
public sealed class PreferenceUpdate
{
    public Dictionary<string, JsonElement> Settings { get; set; } =
        new(StringComparer.Ordinal);
}

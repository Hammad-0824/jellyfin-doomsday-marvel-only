namespace Jellyfin.Plugin.Doomsday.Api;

/// <summary>Personalization settings for a watch path.</summary>
public sealed class PersonalizationRequest
{
    /// <summary>Gets the title keys excluded from the route.</summary>
    public string[] ExcludedKeys { get; init; } = [];
}

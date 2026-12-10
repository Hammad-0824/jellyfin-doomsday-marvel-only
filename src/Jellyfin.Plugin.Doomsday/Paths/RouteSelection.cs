using Jellyfin.Plugin.Doomsday.Packs;

namespace Jellyfin.Plugin.Doomsday.Paths;

/// <summary>
/// Resolves a curated route while respecting personal title exclusions.
/// </summary>
public static class RouteSelection
{
    /// <summary>
    /// Returns the included nodes in their original route order.
    /// </summary>
    public static IReadOnlyList<PathNode> Resolve(
        PathPack pack,
        PathRoute route,
        IReadOnlyCollection<string>? excludedKeys = null)
    {
        ArgumentNullException.ThrowIfNull(pack);
        ArgumentNullException.ThrowIfNull(route);

        var excluded = new HashSet<string>(
            excludedKeys ?? Array.Empty<string>(),
            StringComparer.Ordinal);

        var nodesByKey = pack.Nodes.ToDictionary(
            n => n.Key,
            StringComparer.Ordinal);

        return route.Keys
            .Where(key => !excluded.Contains(key))
            .Select(key => nodesByKey[key])
            .ToList();
    }
}
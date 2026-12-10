using Jellyfin.Plugin.Doomsday.Packs;

namespace Jellyfin.Plugin.Doomsday.Paths;

/// <summary>Determines which episodes belong to a path node.</summary>
public static class EpisodeSelection
{
    /// <summary>Checks whether an episode belongs to the selected node.</summary>
    /// <param name="node">The path node.</param>
    /// <param name="season">The episode's season number.</param>
    /// <param name="episode">The episode number.</param>
    /// <returns>Whether the episode belongs to the node.</returns>
    public static bool Includes(
        PathNode node,
        int? season,
        int? episode)
    {
        if (node.Type != NodeType.Tv)
        {
            return false;
        }

        if (node.Seasons is not null
            && (season is not int s || !node.Seasons.Contains(s)))
        {
            return false;
        }

        if (node.EpisodeRange is not { } range)
        {
            return true;
        }

        return episode is int number
            && number >= range.Start
            && number <= range.End;
    }
}

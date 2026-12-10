using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class EpisodeSelectionTests
{
    private static PathNode Node(
        IReadOnlyList<int>? seasons,
        EpisodeRange? range = null) => new()
    {
        Key = "test",
        Title = "Test Series",
        Tmdb = 1403,
        Type = NodeType.Tv,
        Year = 2013,
        Seasons = seasons,
        EpisodeRange = range,
    };

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 4, true)]
    [InlineData(1, 7, true)]
    [InlineData(1, 8, false)]
    [InlineData(1, 0, false)]
    [InlineData(2, 4, false)]
    [InlineData(0, 4, false)]
    [InlineData(null, 4, false)]
    [InlineData(1, null, false)]
    public void RangeIncludesOnlyMatchingEpisodes(
        int? season,
        int? episode,
        bool expected)
    {
        var node = Node([1], new EpisodeRange(1, 7));

        Assert.Equal(
            expected,
            EpisodeSelection.Includes(node, season, episode));
    }

    [Fact]
    public void FullSeasonRemainsSupported()
    {
        var node = Node([1]);

        Assert.True(EpisodeSelection.Includes(node, 1, 22));
        Assert.False(EpisodeSelection.Includes(node, 2, 1));
    }

    [Fact]
    public void MultipleSeasonsRemainSupported()
    {
        var node = Node([1, 2]);

        Assert.True(EpisodeSelection.Includes(node, 1, 5));
        Assert.True(EpisodeSelection.Includes(node, 2, 5));
        Assert.False(EpisodeSelection.Includes(node, 3, 5));
    }

    [Fact]
    public void EntireSeriesRemainsSupported()
    {
        var node = Node(null);

        Assert.True(EpisodeSelection.Includes(node, 1, 5));
        Assert.True(EpisodeSelection.Includes(node, 7, 13));
    }

    [Fact]
    public void IndividualSpecialEpisodeIsSupported()
    {
        var node = Node([0], new EpisodeRange(3, 3));

        Assert.True(EpisodeSelection.Includes(node, 0, 3));
        Assert.False(EpisodeSelection.Includes(node, 0, 4));
        Assert.False(EpisodeSelection.Includes(node, 1, 3));
    }

    [Fact]
    public void AdjacentSegmentsDoNotDuplicateEpisodes()
    {
        var first = Node([1], new EpisodeRange(1, 7));
        var second = Node([1], new EpisodeRange(8, 22));

        foreach (var episode in Enumerable.Range(1, 22))
        {
            var a = EpisodeSelection.Includes(first, 1, episode);
            var b = EpisodeSelection.Includes(second, 1, episode);

            Assert.True(a ^ b);
        }
    }

    [Fact]
    public void MovieNodesCannotSelectEpisodes()
    {
        var node = Node(null) with { Type = NodeType.Movie };

        Assert.False(EpisodeSelection.Includes(node, 1, 1));
    }
}

using Jellyfin.Plugin.Doomsday.Packs;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class EpisodeRangeTests
{
    private static PathNode Node(
        string key,
        int season,
        EpisodeRange? range = null) => new()
    {
        Key = key,
        Title = key,
        Tmdb = 1403,
        Type = NodeType.Tv,
        Year = 2013,
        Seasons = [season],
        EpisodeRange = range,
    };

    private static PathPack Pack(params PathNode[] nodes) => new()
    {
        Id = "test",
        Name = "Test",
        Version = 1,
        Nodes = nodes,
        Routes = new Dictionary<string, PathRoute>
        {
            ["release"] = new PathRoute
            {
                Name = "Release",
                Keys = nodes.Select(n => n.Key).ToList(),
            },
        },
    };

    [Fact]
    public void NonOverlappingRangesAreValid()
    {
        Assert.Empty(PackValidator.Validate(Pack(
            Node("a", 1, new EpisodeRange(1, 7)),
            Node("b", 1, new EpisodeRange(8, 16)))));
    }

    [Fact]
    public void OverlappingRangesAreRejected()
    {
        Assert.NotEmpty(PackValidator.Validate(Pack(
            Node("a", 1, new EpisodeRange(1, 7)),
            Node("b", 1, new EpisodeRange(7, 16)))));
    }

    [Fact]
    public void WholeSeasonAndPartialSeasonCannotOverlap()
    {
        Assert.NotEmpty(PackValidator.Validate(Pack(
            Node("a", 1),
            Node("b", 1, new EpisodeRange(1, 7)))));
    }

    [Fact]
    public void DifferentSeasonsRemainValid()
    {
        Assert.Empty(PackValidator.Validate(Pack(
            Node("a", 1),
            Node("b", 2))));
    }

    [Fact]
    public void IndividualSpecialEpisodesAreValid()
    {
        Assert.Empty(PackValidator.Validate(Pack(
            Node("a", 0, new EpisodeRange(3, 3)),
            Node("b", 0, new EpisodeRange(5, 5)))));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(8, 3)]
    public void InvalidRangesAreRejected(int start, int end)
    {
        Assert.NotEmpty(PackValidator.Validate(Pack(
            Node("a", 1, new EpisodeRange(start, end)))));
    }

    [Fact]
    public void RangeRequiresExactlyOneSeason()
    {
        var node = Node("a", 1, new EpisodeRange(1, 7))
            with { Seasons = [1, 2] };

        Assert.NotEmpty(PackValidator.Validate(Pack(node)));
    }

    [Fact]
    public void MoviesCannotHaveEpisodeRanges()
    {
        var node = Node("a", 1, new EpisodeRange(1, 7))
            with { Type = NodeType.Movie, Seasons = null };

        Assert.NotEmpty(PackValidator.Validate(Pack(node)));
    }

    [Fact]
    public void RangeWithoutSeasonIsRejected()
    {
        var node = Node("a", 1, new EpisodeRange(1, 7))
            with { Seasons = null };

        Assert.NotEmpty(PackValidator.Validate(Pack(node)));
    }
}

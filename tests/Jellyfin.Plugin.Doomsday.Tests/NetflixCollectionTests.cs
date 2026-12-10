using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class NetflixCollectionTests
{
    private static readonly PathPack Mcu =
        new PackRegistry().Get("mcu")!;

    private static readonly string[] ExpectedKeys =
    [
        "daredevil-s1",
        "jessica-jones-s1",
        "daredevil-s2",
        "luke-cage-s1",
        "iron-fist-s1",
        "defenders-s1",
        "punisher-s1",
        "jessica-jones-s2",
        "luke-cage-s2",
        "iron-fist-s2",
        "daredevil-s3",
        "punisher-s2",
        "jessica-jones-s3"
    ];

    private static List<PathNode> NetflixNodes() =>
        Mcu.Nodes.Where(n =>
            n.Collections?.Contains("netflix") == true
        ).ToList();

    [Fact]
    public void NetflixCollectionIsEnabledByDefault()
    {
        var collection = Assert.Single(
            Mcu.Collections!,
            c => c.Id == "netflix");

        Assert.True(collection.DefaultEnabled);
        Assert.Equal("Netflix Defenders Saga", collection.Name);
    }

    [Fact]
    public void NetflixContainsExactlyThirteenSeasons()
    {
        var nodes = NetflixNodes();

        Assert.Equal(13, nodes.Count);
        Assert.Equal(6, nodes.Select(n => n.Tmdb).Distinct().Count());
        Assert.Equal(ExpectedKeys.Order(), nodes.Select(n => n.Key).Order());

        Assert.All(nodes, n =>
        {
            Assert.Equal(NodeType.Tv, n.Type);
            Assert.NotNull(n.Seasons);
            Assert.Single(n.Seasons!);
        });
    }

    [Theory]
    [InlineData(61889, 3)]
    [InlineData(38472, 3)]
    [InlineData(62126, 2)]
    [InlineData(62127, 2)]
    [InlineData(62285, 1)]
    [InlineData(67178, 2)]
    public void EveryNetflixShowHasAllSeasons(
        int tmdb, int count)
    {
        var seasons = NetflixNodes()
            .Where(n => n.Tmdb == tmdb)
            .SelectMany(n => n.Seasons!)
            .Order();

        Assert.Equal(Enumerable.Range(1, count), seasons);
    }

    [Fact]
    public void NetflixSeasonsAreDistributedAcrossPhases()
    {
        var nodes = NetflixNodes();

        Assert.Equal(2, nodes.Count(n => n.Group == "Phase Two"));
        Assert.Equal(11, nodes.Count(n => n.Group == "Phase Three"));
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    [InlineData("release-legacy")]
    [InlineData("chronological-legacy")]
    public void FullRoutesContainEveryNetflixSeasonInOrder(
        string routeId)
    {
        var actual = Mcu.Routes[routeId].Keys
            .Where(k => ExpectedKeys.Contains(k));

        Assert.Equal(ExpectedKeys, actual);
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    public void DisablingNetflixRemovesOnlyNetflixSeasons(
        string routeId)
    {
        var route = Mcu.Routes[routeId];

        var selected = RouteSelection.Resolve(
            Mcu, route, ExpectedKeys);

        Assert.Equal(
            route.Keys.Where(k => !ExpectedKeys.Contains(k)),
            selected.Select(n => n.Key));
    }

    [Fact]
    public void ModernMcuProductionsRemainIndependent()
    {
        string[] keys =
        [
            "daredevil-born-again-s1",
            "daredevil-born-again-s2",
            "punisher-one-last-kill",
            "hawkeye",
            "no-way-home"
        ];

        foreach (var key in keys)
        {
            var node = Assert.Single(
                Mcu.Nodes, n => n.Key == key);

            Assert.False(
                node.Collections?.Contains("netflix") == true);
        }
    }

    [Theory]
    [InlineData("essentials")]
    [InlineData("essentials-legacy")]
    public void EssentialsRemainCurated(string routeId)
    {
        Assert.DoesNotContain(
            Mcu.Routes[routeId].Keys,
            k => ExpectedKeys.Contains(k));
    }
}

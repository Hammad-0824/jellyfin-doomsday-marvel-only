using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class ShieldCollectionTests
{
    private static readonly PathPack Mcu =
        new PackRegistry().Get("mcu")!;

    private static List<PathNode> ShieldNodes() =>
        Mcu.Nodes.Where(n =>
            n.Collections?.Contains("shield") == true
        ).ToList();

    [Fact]
    public void ShieldIsDisabledByDefault()
    {
        var collection = Assert.Single(
            Mcu.Collections!,
            c => c.Id == "shield");

        Assert.False(collection.DefaultEnabled);
    }

    [Fact]
    public void ShieldContainsNineteenEntries()
    {
        var nodes = ShieldNodes();

        Assert.Equal(19, nodes.Count);
        Assert.Equal(17, nodes.Count(n => n.Type == NodeType.Tv));
        Assert.Equal(2, nodes.Count(n => n.Type == NodeType.Movie));
        Assert.Equal(5, nodes.Select(n => n.Tmdb).Distinct().Count());
    }

    [Theory]
    [InlineData(1403, 1, 22)]
    [InlineData(1403, 2, 22)]
    [InlineData(1403, 3, 22)]
    [InlineData(1403, 4, 22)]
    [InlineData(1403, 5, 22)]
    [InlineData(1403, 6, 13)]
    [InlineData(1403, 7, 13)]
    [InlineData(61550, 1, 8)]
    [InlineData(61550, 2, 10)]
    [InlineData(69088, 1, 6)]
    public void EveryEpisodeIsIncludedExactlyOnce(
        int tmdb, int season, int episodeCount)
    {
        var nodes = ShieldNodes()
            .Where(n => n.Tmdb == tmdb)
            .Where(n => n.Seasons?.Contains(season) == true)
            .ToList();

        Assert.NotEmpty(nodes);

        for (int episode = 1; episode <= episodeCount; episode++)
        {
            Assert.Single(nodes, n =>
                EpisodeSelection.Includes(n, season, episode));
        }

        Assert.All(nodes, n =>
        {
            if (n.EpisodeRange is not null)
            {
                Assert.InRange(
                    n.EpisodeRange.Start, 1, episodeCount);

                Assert.InRange(
                    n.EpisodeRange.End, 1, episodeCount);
            }
        });
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    [InlineData("release-legacy")]
    [InlineData("chronological-legacy")]
    public void FullRoutesContainEveryShieldEntry(string routeId)
    {
        var keys = Mcu.Routes[routeId].Keys;

        Assert.All(ShieldNodes(), node =>
            Assert.Single(keys, key => key == node.Key));
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    public void CrossoverBoundariesArePreserved(string routeId)
    {
        var keys = Mcu.Routes[routeId].Keys.ToList();

        (string Before, string Movie, string After)[] crossovers =
        [
            ("shield-s1a", "thor-dark-world", "shield-s1b"),
            ("shield-s1b", "winter-soldier", "shield-s1c"),
            ("shield-s2b", "age-of-ultron", "shield-s2c"),
            ("shield-s3a", "civil-war", "shield-s3b"),
            ("shield-s5a", "infinity-war", "shield-s5b")
        ];

        foreach (var crossover in crossovers)
        {
            int before = keys.IndexOf(crossover.Before);
            int movie = keys.IndexOf(crossover.Movie);
            int after = keys.IndexOf(crossover.After);

            Assert.True(before >= 0);
            Assert.True(before < movie);
            Assert.True(movie < after);
        }
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    public void ShieldExclusionPreservesNetflix(string routeId)
    {
        var route = Mcu.Routes[routeId];

        var excluded = ShieldNodes()
            .Select(n => n.Key)
            .ToArray();

        var selected = RouteSelection.Resolve(
            Mcu, route, excluded);

        Assert.Equal(75, selected.Count);

        Assert.Equal(13, selected.Count(n =>
            n.Collections?.Contains("netflix") == true));

        Assert.DoesNotContain(selected, n =>
            n.Collections?.Contains("shield") == true);
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    public void NetflixExclusionPreservesShield(string routeId)
    {
        var excluded = Mcu.Nodes
            .Where(n => n.Collections?.Contains("netflix") == true)
            .Select(n => n.Key)
            .ToArray();

        var selected = RouteSelection.Resolve(
            Mcu, Mcu.Routes[routeId], excluded);

        Assert.Equal(81, selected.Count);

        Assert.Equal(19, selected.Count(n =>
            n.Collections?.Contains("shield") == true));
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    public void DisablingBothCollectionsRestoresStandardMcu(
        string routeId)
    {
        var excluded = Mcu.Nodes
            .Where(n =>
                n.Collections?.Contains("netflix") == true ||
                n.Collections?.Contains("shield") == true)
            .Select(n => n.Key)
            .ToArray();

        var selected = RouteSelection.Resolve(
            Mcu, Mcu.Routes[routeId], excluded);

        Assert.Equal(62, selected.Count);
    }

    [Theory]
    [InlineData("essentials")]
    [InlineData("essentials-legacy")]
    public void EssentialsRemainUnchanged(string routeId)
    {
        var excluded = ShieldNodes()
            .Select(n => n.Key)
            .ToHashSet();

        Assert.DoesNotContain(
            Mcu.Routes[routeId].Keys,
            key => excluded.Contains(key));
    }

    [Fact]
    public void BothOneShotsAreIncluded()
    {
        var movies = ShieldNodes()
            .Where(n => n.Type == NodeType.Movie)
            .Select(n => n.Tmdb)
            .Order();

        Assert.Equal(new[] { 119569, 211387 }, movies);
    }
}

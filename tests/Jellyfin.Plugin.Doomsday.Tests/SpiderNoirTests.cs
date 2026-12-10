using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class SpiderNoirTests
{
    private static readonly PathPack Sony =
        new PackRegistry().Get("ssu")!;

    [Fact]
    public void SpiderNoirHasCorrectMetadata()
    {
        var node = Assert.Single(
            Sony.Nodes,
            n => n.Key == "spider-noir-s1");

        Assert.Equal(220102, node.Tmdb);
        Assert.Equal(NodeType.Tv, node.Type);
        Assert.Equal("Spider-Noir", node.Title);
        Assert.Equal(2026, node.Year);
        Assert.Equal("Spider-Noir", node.Group);
        Assert.Equal(new[] { 1 }, node.Seasons!.ToArray());
        Assert.Null(node.EpisodeRange);
    }

    [Fact]
    public void SpiderNoirHasSevenCharacterIntroductions()
    {
        var node = Assert.Single(
            Sony.Nodes,
            n => n.Key == "spider-noir-s1");

        Assert.Equal(7, node.Introduces!.Count());

        Assert.Contains(node.Introduces!, c =>
            c.Name == "Ben Reilly / The Spider" &&
            c.Actor == "Nicolas Cage");
    }

    [Fact]
    public void DedicatedRouteContainsOnlySpiderNoir()
    {
        Assert.Equal(
            new[] { "spider-noir-s1" },
            Sony.Routes["spider-noir"].Keys.ToArray());
    }

    [Theory]
    [InlineData("release")]
    [InlineData("saga")]
    public void FullRoutesEndWithSpiderNoir(string routeId)
    {
        Assert.Equal(
            "spider-noir-s1",
            Sony.Routes[routeId].Keys.Last());
    }

    [Theory]
    [InlineData("venom")]
    [InlineData("beyond")]
    public void ExistingFocusedRoutesRemainUnchanged(
        string routeId)
    {
        Assert.Equal(3, Sony.Routes[routeId].Keys.Count());

        Assert.DoesNotContain(
            "spider-noir-s1",
            Sony.Routes[routeId].Keys);
    }

    [Theory]
    [InlineData("release")]
    [InlineData("saga")]
    public void PersonalizationCanExcludeSpiderNoir(
        string routeId)
    {
        var selected = RouteSelection.Resolve(
            Sony,
            Sony.Routes[routeId],
            new[] { "spider-noir-s1" });

        Assert.Equal(6, selected.Count);

        Assert.All(selected, n =>
            Assert.Equal(NodeType.Movie, n.Type));
    }

    [Fact]
    public void SpiderNoirIsNotDuplicatedInSpiderManPack()
    {
        var spiderMan =
            new PackRegistry().Get("spiderman")!;

        Assert.DoesNotContain(
            spiderMan.Nodes,
            n => n.Tmdb == 220102);
    }
}

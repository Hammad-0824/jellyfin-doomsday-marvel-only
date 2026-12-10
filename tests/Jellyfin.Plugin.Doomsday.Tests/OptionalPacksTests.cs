using Jellyfin.Plugin.Doomsday.Packs;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class OptionalPacksTests
{
    private static readonly PackRegistry Registry = new();

    [Fact]
    public void FantasticFourHasFourMovies()
    {
        var pack = Registry.Get("fantastic-four")!;

        Assert.Equal(4, pack.Nodes.Count());
        Assert.All(pack.Nodes, n => Assert.Equal(NodeType.Movie, n.Type));
    }

    [Fact]
    public void FantasticFourHasFourRoutes()
    {
        var pack = Registry.Get("fantastic-four")!;

        Assert.Equal(
            new[] { "original", "reboot", "release", "saga" },
            pack.Routes.Keys.OrderBy(k => k).ToArray());
    }

    [Fact]
    public void FantasticFourReleaseOrderIsCorrect()
    {
        var pack = Registry.Get("fantastic-four")!;

        Assert.Equal(
            new[]
            {
                "fantastic-four-2005",
                "rise-of-the-silver-surfer",
                "fantastic-four-2015",
                "fantastic-four-first-steps"
            },
            pack.Routes["release"].Keys.ToArray());
    }

    [Fact]
    public void FantasticFourOriginalDuologyIsCorrect()
    {
        var pack = Registry.Get("fantastic-four")!;

        Assert.Equal(
            new[]
            {
                "fantastic-four-2005",
                "rise-of-the-silver-surfer"
            },
            pack.Routes["original"].Keys.ToArray());
    }

    [Fact]
    public void FantasticFourRebootContainsOnly2015Movie()
    {
        var pack = Registry.Get("fantastic-four")!;

        Assert.Equal(
            new[] { "fantastic-four-2015" },
            pack.Routes["reboot"].Keys.ToArray());
    }

    [Fact]
    public void FantasticFourSagaEndsWithFirstSteps()
    {
        var pack = Registry.Get("fantastic-four")!;

        Assert.Equal(
            "fantastic-four-first-steps",
            pack.Routes["saga"].Keys.Last());
    }

    [Fact]
    public void SonyUniverseHasSixMoviesAndOneSeries()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(7, pack.Nodes.Count());
        Assert.Equal(6, pack.Nodes.Count(n => n.Type == NodeType.Movie));
        Assert.Single(pack.Nodes, n => n.Type == NodeType.Tv);
    }

    [Fact]
    public void SonyUniverseHasFiveRoutes()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(
            new[] { "beyond", "release", "saga", "spider-noir", "venom" },
            pack.Routes.Keys.OrderBy(k => k).ToArray());
    }

    [Fact]
    public void SonyReleaseOrderIsCorrect()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(
            new[]
            {
                "venom",
                "venom-carnage",
                "morbius",
                "madame-web",
                "venom-last-dance",
                "kraven",
                "spider-noir-s1"
            },
            pack.Routes["release"].Keys.ToArray());
    }

    [Fact]
    public void VenomTrilogyOrderIsCorrect()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(
            new[]
            {
                "venom",
                "venom-carnage",
                "venom-last-dance"
            },
            pack.Routes["venom"].Keys.ToArray());
    }

    [Fact]
    public void BeyondVenomOrderIsCorrect()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(
            new[]
            {
                "morbius",
                "madame-web",
                "kraven"
            },
            pack.Routes["beyond"].Keys.ToArray());
    }

    [Fact]
    public void SonySagaKeepsAllThreeGroupsTogether()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(
            pack.Routes["venom"].Keys
                .Concat(pack.Routes["beyond"].Keys)
                .Concat(pack.Routes["spider-noir"].Keys)
                .ToArray(),
            pack.Routes["saga"].Keys.ToArray());
    }

    [Fact]
    public void SonyUniverseHasCorrectGroups()
    {
        var pack = Registry.Get("ssu")!;

        Assert.Equal(
            3,
            pack.Nodes.Count(n => n.Group == "Venom Trilogy"));

        Assert.Equal(
            3,
            pack.Nodes.Count(n => n.Group == "Beyond Venom"));

        Assert.Single(
            pack.Nodes,
            n => n.Group == "Spider-Noir");
    }

    [Theory]
    [InlineData("fantastic-four")]
    [InlineData("ssu")]
    public void FullRoutesCoverEveryEntry(string packId)
    {
        var pack = Registry.Get(packId)!;

        var expected = pack.Nodes
            .Select(n => n.Key)
            .OrderBy(k => k)
            .ToArray();

        foreach (var routeId in new[] { "release", "saga" })
        {
            Assert.Equal(
                expected,
                pack.Routes[routeId].Keys
                    .OrderBy(k => k)
                    .ToArray());
        }
    }

    [Theory]
    [InlineData("fantastic-four")]
    [InlineData("ssu")]
    public void OptionalUniversesShareMcuFinale(string packId)
    {
        var mcu = Registry.Get("mcu")!;
        var pack = Registry.Get(packId)!;

        Assert.NotNull(mcu.Finale);
        Assert.NotNull(pack.Finale);

        Assert.Equal(mcu.Finale.Title, pack.Finale.Title);
        Assert.Equal(mcu.Finale.Tmdb, pack.Finale.Tmdb);
        Assert.Equal(mcu.Finale.ReleaseDate, pack.Finale.ReleaseDate);
        Assert.Equal(mcu.Finale.Backdrop, pack.Finale.Backdrop);
    }
}
using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class RouteSelectionTests
{
    private static PathPack CreatePack() => new()
    {
        Id = "test",
        Name = "Test Universe",
        Version = 1,
        Nodes =
        [
            new PathNode
            {
                Key = "movie-a",
                Title = "Movie A",
                Tmdb = 1,
                Type = NodeType.Movie,
                Year = 2020,
            },
            new PathNode
            {
                Key = "show-b",
                Title = "Show B",
                Tmdb = 2,
                Type = NodeType.Tv,
                Year = 2021,
            },
            new PathNode
            {
                Key = "movie-c",
                Title = "Movie C",
                Tmdb = 3,
                Type = NodeType.Movie,
                Year = 2022,
            },
        ],
        Routes = new Dictionary<string, PathRoute>
        {
            ["release"] = new PathRoute
            {
                Name = "Release",
                Keys = ["movie-a", "show-b", "movie-c"],
            },
            ["chronological"] = new PathRoute
            {
                Name = "Chronological",
                Keys = ["show-b", "movie-c", "movie-a"],
            },
        },
    };

    [Fact]
    public void NoExclusionsPreserveFullRoute()
    {
        var pack = CreatePack();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["release"]);

        Assert.Equal(
            new[] { "movie-a", "show-b", "movie-c" },
            result.Select(n => n.Key));
    }

    [Fact]
    public void ExcludedTitleIsRemoved()
    {
        var pack = CreatePack();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["release"], ["show-b"]);

        Assert.Equal(
            new[] { "movie-a", "movie-c" },
            result.Select(n => n.Key));
    }

    [Fact]
    public void ChronologicalOrderIsPreserved()
    {
        var pack = CreatePack();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["chronological"], ["show-b"]);

        Assert.Equal(
            new[] { "movie-c", "movie-a" },
            result.Select(n => n.Key));
    }

    [Fact]
    public void AllTitlesCanBeExcluded()
    {
        var pack = CreatePack();

        var result = RouteSelection.Resolve(
            pack,
            pack.Routes["release"],
            ["movie-a", "show-b", "movie-c"]);

        Assert.Empty(result);
    }

    [Fact]
    public void UnknownExclusionsAreIgnored()
    {
        var pack = CreatePack();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["release"], ["unknown"]);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void DuplicateExclusionsAreSafe()
    {
        var pack = CreatePack();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["release"], ["show-b", "show-b"]);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ResetRestoresExcludedTitles()
    {
        var pack = CreatePack();

        var filtered = RouteSelection.Resolve(
            pack, pack.Routes["release"], ["show-b"]);

        var restored = RouteSelection.Resolve(
            pack, pack.Routes["release"], []);

        Assert.Equal(2, filtered.Count);
        Assert.Equal(3, restored.Count);
    }

    [Fact]
    public void FilteringDoesNotModifyOriginalPack()
    {
        var pack = CreatePack();

        RouteSelection.Resolve(
            pack, pack.Routes["release"], ["movie-a"]);

        Assert.Equal(3, pack.Nodes.Count);
        Assert.Equal(3, pack.Routes["release"].Keys.Count);
    }
}
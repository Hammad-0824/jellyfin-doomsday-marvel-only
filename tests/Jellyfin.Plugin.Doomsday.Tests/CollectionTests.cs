using System.Text;
using Jellyfin.Plugin.Doomsday.Packs;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class CollectionTests
{
    private static PathPack CreatePack() => new()
    {
        Id = "test",
        Name = "Test Universe",
        Version = 1,
        Collections =
        [
            new PackCollection("netflix", "Netflix Marvel"),
            new PackCollection("shield", "Agents of S.H.I.E.L.D.", false),
        ],
        Nodes =
        [
            new PathNode
            {
                Key = "movie-a",
                Title = "Standard Movie",
                Tmdb = 1,
                Type = NodeType.Movie,
                Year = 2012,
            },
            new PathNode
            {
                Key = "netflix-a",
                Title = "Netflix Show",
                Tmdb = 2,
                Type = NodeType.Tv,
                Seasons = [1],
                Year = 2015,
                Collections = ["netflix"],
            },
            new PathNode
            {
                Key = "shield-a",
                Title = "Shield Show",
                Tmdb = 3,
                Type = NodeType.Tv,
                Seasons = [1],
                Year = 2013,
                Collections = ["shield"],
            },
        ],
        Routes = new Dictionary<string, PathRoute>
        {
            ["release"] = new PathRoute
            {
                Name = "Release",
                Keys = ["movie-a", "shield-a", "netflix-a"],
            },
        },
    };

    [Fact]
    public void ValidCollectionsPassValidation()
    {
        Assert.Empty(PackValidator.Validate(CreatePack()));
    }

    [Fact]
    public void DuplicateCollectionIdsAreRejected()
    {
        var pack = CreatePack() with
        {
            Collections =
            [
                new PackCollection("netflix", "Netflix"),
                new PackCollection("netflix", "Duplicate"),
            ],
        };

        Assert.Contains(
            PackValidator.Validate(pack),
            e => e.Contains("duplicate collection id", StringComparison.Ordinal));
    }

    [Fact]
    public void UnknownCollectionMembershipIsRejected()
    {
        var pack = CreatePack() with
        {
            Collections = [],
        };

        Assert.Contains(
            PackValidator.Validate(pack),
            e => e.Contains("unknown collection", StringComparison.Ordinal));
    }

    [Fact]
    public void InvalidCollectionIdsAreRejected()
    {
        var pack = CreatePack() with
        {
            Collections =
            [
                new PackCollection("Invalid ID!", "Invalid"),
            ],
        };

        Assert.Contains(
            PackValidator.Validate(pack),
            e => e.Contains("invalid collection id", StringComparison.Ordinal));
    }

    [Fact]
    public void EmptyCollectionNamesAreRejected()
    {
        var pack = CreatePack() with
        {
            Collections =
            [
                new PackCollection("netflix", ""),
                new PackCollection("shield", "Shield"),
            ],
        };

        Assert.Contains(
            PackValidator.Validate(pack),
            e => e.Contains("has no name", StringComparison.Ordinal));
    }

    [Fact]
    public void DuplicateMembershipIsRejected()
    {
        var pack = CreatePack();
        var nodes = pack.Nodes.ToList();

        nodes[1] = nodes[1] with
        {
            Collections = ["netflix", "netflix"],
        };

        Assert.Contains(
            PackValidator.Validate(pack with { Nodes = nodes }),
            e => e.Contains("twice", StringComparison.Ordinal));
    }

    [Fact]
    public void MultipleCollectionMembershipsAreAllowed()
    {
        var pack = CreatePack();
        var nodes = pack.Nodes.ToList();

        nodes[1] = nodes[1] with
        {
            Collections = ["netflix", "shield"],
        };

        Assert.Empty(
            PackValidator.Validate(pack with { Nodes = nodes }));
    }

    [Fact]
    public void ExistingPacksWithoutCollectionsRemainValid()
    {
        var pack = CreatePack();

        var nodes = pack.Nodes
            .Select(n => n with { Collections = null })
            .ToList();

        Assert.Empty(PackValidator.Validate(pack with
        {
            Collections = null,
            Nodes = nodes,
        }));
    }

    [Fact]
    public void CollectionDefaultsAndMembershipParseFromJson()
    {
        const string json = """
            {
              "id": "test",
              "name": "Test",
              "version": 1,
              "collections": [
                {"id": "netflix", "name": "Netflix"},
                {"id": "shield", "name": "Shield", "defaultEnabled": false}
              ],
              "nodes": [
                {
                  "key": "a",
                  "tmdb": 1,
                  "type": "tv",
                  "title": "Show",
                  "year": 2015,
                  "seasons": [1],
                  "collections": ["netflix"]
                }
              ],
              "routes": {
                "release": {"name": "Release", "keys": ["a"]}
              }
            }
            """;

        using var stream = new MemoryStream(
            Encoding.UTF8.GetBytes(json));

        var pack = PackRegistry.Parse(stream);

        Assert.NotNull(pack.Collections);
        Assert.True(pack.Collections.Single(c => c.Id == "netflix").DefaultEnabled);
        Assert.False(pack.Collections.Single(c => c.Id == "shield").DefaultEnabled);
        Assert.Equal(["netflix"], pack.Nodes[0].Collections!);
    }
}

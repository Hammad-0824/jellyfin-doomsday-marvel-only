using System.Text.Json;
using Jellyfin.Plugin.Doomsday.Api;
using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class PersonalizationRequestTests
{
    private static PathPack CreateLargePack()
    {
        var nodes = Enumerable.Range(1, 500)
            .Select(i => new PathNode
            {
                Key = $"title-{i:D4}",
                Title = $"Title {i}",
                Tmdb = i,
                Type = NodeType.Movie,
                Year = 2020,
            })
            .ToList();

        return new PathPack
        {
            Id = "animation",
            Name = "Animation",
            Version = 1,
            Nodes = nodes,
            Routes = new Dictionary<string, PathRoute>
            {
                ["release"] = new PathRoute
                {
                    Name = "Release Order",
                    Keys = nodes.Select(n => n.Key).ToList(),
                },
            },
        };
    }

    [Fact]
    public void LargeExclusionListsPreserveRouteOrder()
    {
        var pack = CreateLargePack();

        var excluded = pack.Nodes
            .Where((_, i) => i % 5 != 0)
            .Select(n => n.Key)
            .ToArray();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["release"], excluded);

        Assert.Equal(400, excluded.Length);
        Assert.Equal(100, result.Count);

        Assert.Equal(
            pack.Nodes.Where((_, i) => i % 5 == 0)
                .Select(n => n.Key),
            result.Select(n => n.Key));
    }

    [Fact]
    public void EntireLargeRouteCanBeExcluded()
    {
        var pack = CreateLargePack();

        var result = RouteSelection.Resolve(
            pack,
            pack.Routes["release"],
            pack.Nodes.Select(n => n.Key).ToArray());

        Assert.Empty(result);
    }

    [Fact]
    public void LargeDuplicateAndUnknownExclusionsAreSafe()
    {
        var pack = CreateLargePack();

        var excluded = pack.Nodes.Take(250)
            .Select(n => n.Key)
            .ToArray();

        var combined = excluded
            .Concat(excluded)
            .Append("unknown-title")
            .ToArray();

        var result = RouteSelection.Resolve(
            pack, pack.Routes["release"], combined);

        Assert.Equal(250, result.Count);
        Assert.Equal("title-0251", result[0].Key);
    }

    [Fact]
    public void JsonRequestSupportsHundredsOfExclusions()
    {
        var options = new JsonSerializerOptions(
            JsonSerializerDefaults.Web);

        var request = new PersonalizationRequest
        {
            ExcludedKeys = Enumerable.Range(1, 500)
                .Select(i => $"title-{i:D4}")
                .ToArray(),
        };

        var json = JsonSerializer.Serialize(request, options);

        var restored = JsonSerializer.Deserialize<
            PersonalizationRequest>(json, options);

        Assert.NotNull(restored);
        Assert.Equal(request.ExcludedKeys, restored.ExcludedKeys);
    }

    [Fact]
    public void EmptyJsonRequestDefaultsToNoExclusions()
    {
        var request = JsonSerializer.Deserialize<
            PersonalizationRequest>("{}");

        Assert.NotNull(request);
        Assert.Empty(request.ExcludedKeys);
    }
}

using System.Text;
using System.Text.Json;
using Jellyfin.Plugin.Doomsday.Artwork;
using Jellyfin.Plugin.Doomsday.Packs;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Providers;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class PosterTests
{
    private static readonly PackRegistry Registry = new();

    [Fact]
    public void EveryAnimationNodeHasCuratedArtwork()
    {
        var pack = Registry.Get("animation")!;

        Assert.Equal(190, pack.Nodes.Count);

        Assert.All(pack.Nodes, node =>
        {
            Assert.False(string.IsNullOrWhiteSpace(node.Poster));
            Assert.True(Registry.HasPoster(node.Poster!));
        });
    }

    [Theory]
    [InlineData("netflix", 13)]
    [InlineData("shield", 19)]
    public void McuCollectionsHaveCuratedArtwork(string collection, int count)
    {
        var nodes = Registry.Get("mcu")!.Nodes
            .Where(n => (n.Collections ?? []).Contains(collection))
            .ToList();

        Assert.Equal(count, nodes.Count);

        Assert.All(nodes, node =>
        {
            Assert.False(string.IsNullOrWhiteSpace(node.Poster));
            Assert.True(Registry.HasPoster(node.Poster!));
        });
    }

    [Fact]
    public void ShieldSegmentsShareTheirSeasonPoster()
    {
        var groups = Registry.Get("mcu")!.Nodes
            .Where(n => n.Tmdb == 1403 && n.Type == NodeType.Tv)
            .GroupBy(n => n.Seasons!.Single());

        foreach (var group in groups)
        {
            Assert.Single(group.Select(n => n.Poster).Distinct());
        }
    }

    [Fact]
    public void ShieldSeasonsHaveDistinctPosters()
    {
        var posters = Registry.Get("mcu")!.Nodes
            .Where(n => n.Tmdb == 1403 && n.Type == NodeType.Tv)
            .Select(n => n.Poster)
            .Distinct()
            .ToList();

        Assert.Equal(7, posters.Count);
    }

    [Fact]
    public void SpiderNoirHasCuratedArtwork()
    {
        var node = Registry.Get("ssu")!.Nodes
            .Single(n => n.Key == "spider-noir-s1");

        Assert.False(string.IsNullOrWhiteSpace(node.Poster));
        Assert.True(Registry.HasPoster(node.Poster!));
    }

    [Theory]
    [InlineData("../outside.jpg")]
    [InlineData("https://example.com/image.jpg")]
    [InlineData("invalid.gif")]
    [InlineData("folder/image.jpg")]
    public void InvalidPosterFilesAreRejected(string file)
    {
        var json = """
            {"id":"test","name":"Test","version":1,
             "nodes":[{"key":"a","tmdb":1,"type":"movie",
                       "title":"A","year":2000,"poster":"FILE"}],
             "routes":{"r":{"name":"R","keys":["a"]}}}
            """.Replace("FILE", file, StringComparison.Ordinal);

        using var stream = new MemoryStream(
            Encoding.UTF8.GetBytes(json));

        Assert.Throws<InvalidDataException>(
            () => PackRegistry.Parse(stream));
    }

    [Fact]
    public void UnlistedPosterIsNotAllowlisted()
    {
        Assert.False(Registry.HasPoster("aaaaaaaaaaaaaaaa.jpg"));
    }

    [Fact]
    public void PosterUrlsUsePosterResolution()
    {
        Assert.Equal(
            "https://image.tmdb.org/t/p/w342/abc.jpg",
            TmdbImages.FileUrl("abc.jpg", TmdbImageSize.Poster));
    }

    [Fact]
    public void ExactTmdbMatchWinsOverFirstResult()
    {
        var results = new[]
        {
            Result("999", "https://example.com/wrong.jpg"),
            Result("1403", "https://example.com/correct.jpg")
        };

        Assert.Equal(
            "https://example.com/correct.jpg",
            ArtworkCache.SelectPoster(results, 1403));
    }

    [Fact]
    public void IncorrectTmdbMatchesAreRejected()
    {
        Assert.Null(ArtworkCache.SelectPoster(
            [Result("999", "https://example.com/wrong.jpg")],
            1403));
    }

    [Fact]
    public void EmptyArtworkIsSkipped()
    {
        Assert.Equal(
            "https://example.com/correct.jpg",
            ArtworkCache.SelectPoster(
                [
                    Result("1403", ""),
                    Result("1403", "https://example.com/correct.jpg")
                ],
                1403));
    }

    private static RemoteSearchResult Result(string id, string image) =>
        new()
        {
            ImageUrl = image,
            ProviderIds = new Dictionary<string, string>
            {
                [MetadataProvider.Tmdb.ToString()] = id
            }
        };
}

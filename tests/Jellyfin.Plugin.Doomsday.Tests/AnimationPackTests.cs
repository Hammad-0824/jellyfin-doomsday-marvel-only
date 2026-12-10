using Jellyfin.Plugin.Doomsday.Packs;
using Xunit;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class AnimationPackTests
{
    private static PathPack Pack =>
        new PackRegistry().Get("animation")!;

    [Fact]
    public void AnimationPackIsRegistered()
    {
        Assert.NotNull(Pack);
        Assert.Equal("Marvel Animation", Pack.Name);
    }

    [Fact]
    public void AnimationPackIsValid()
    {
        Assert.Empty(PackValidator.Validate(Pack));
    }

    [Fact]
    public void CatalogueContains190Entries()
    {
        Assert.Equal(190, Pack.Nodes.Count);
    }

    [Fact]
    public void CatalogueContains12Routes()
    {
        Assert.Equal(12, Pack.Routes.Count);
    }

    [Fact]
    public void ReleaseRouteContainsEveryEntry()
    {
        Assert.Equal(
            Pack.Nodes.Select(n => n.Key).ToArray(),
            Pack.Routes["release"].Keys.ToArray());
    }

    [Fact]
    public void CatalogueCovers1966Through2026()
    {
        Assert.Equal(1966, Pack.Nodes.Min(n => n.Year));
        Assert.Equal(2026, Pack.Nodes.Max(n => n.Year));
    }

    [Fact]
    public void ReleaseOrderIsChronologicalByYear()
    {
        var years = Pack.Nodes.Select(n => n.Year).ToArray();
        Assert.Equal(years.OrderBy(y => y).ToArray(), years);
    }

    [Theory]
    [InlineData("Classic Era", 17)]
    [InlineData("Golden Age", 19)]
    [InlineData("New Millennium", 21)]
    [InlineData("Modern Era", 90)]
    [InlineData("Multiverse Era", 43)]
    public void EraCountsAreCorrect(string era, int count)
    {
        Assert.Equal(count, Pack.Nodes.Count(n => n.Group == era));
    }

    [Theory]
    [InlineData("release", 190)]
    [InlineData("spiderman", 43)]
    [InlineData("xmen", 25)]
    [InlineData("avengers", 68)]
    [InlineData("fantastic-four", 7)]
    [InlineData("movies", 23)]
    [InlineData("anime", 11)]
    [InlineData("lego", 11)]
    [InlineData("motion-comics", 17)]
    [InlineData("modern", 43)]
    [InlineData("family", 65)]
    [InlineData("shorts", 63)]
    public void RouteCountsAreCorrect(string route, int count)
    {
        Assert.Equal(count, Pack.Routes[route].Keys.Count);
    }

    [Fact]
    public void MediaTypeCountsAreCorrect()
    {
        Assert.Equal(153, Pack.Nodes.Count(n => n.Type == NodeType.Tv));
        Assert.Equal(37, Pack.Nodes.Count(n => n.Type == NodeType.Movie));
    }

    [Theory]
    [InlineData(91363)]
    [InlineData(241388)]
    [InlineData(138505)]
    [InlineData(324857)]
    [InlineData(569094)]
    public void ExistingAnimatedTitlesAreNotDuplicated(int tmdb)
    {
        Assert.DoesNotContain(Pack.Nodes, n => n.Tmdb == tmdb);
    }

    [Fact]
    public void SpecialsContain145Episodes()
    {
        var specials = Pack.Nodes
            .Where(n => n.Seasons?.Contains(0) == true)
            .ToList();

        Assert.Equal(26, specials.Count);

        Assert.All(specials, n => Assert.NotNull(n.EpisodeRange));

        Assert.Equal(145, specials.Sum(n =>
            n.EpisodeRange!.End - n.EpisodeRange.Start + 1));
    }

    [Fact]
    public void FinaleIsAvengersDoomsday()
    {
        Assert.NotNull(Pack.Finale);
        Assert.Equal("Avengers: Doomsday", Pack.Finale!.Title);
        Assert.Equal(1003596, Pack.Finale.Tmdb);
        Assert.Equal(new DateOnly(2026, 12, 18), Pack.Finale.ReleaseDate);
    }

    [Fact]
    public void EveryRouteContainsValidUniqueKeys()
    {
        var keys = Pack.Nodes.Select(n => n.Key).ToHashSet();

        foreach (var route in Pack.Routes.Values)
        {
            Assert.NotEmpty(route.Keys);
            Assert.Equal(route.Keys.Count, route.Keys.Distinct().Count());
            Assert.All(route.Keys, key => Assert.Contains(key, keys));
        }
    }
}

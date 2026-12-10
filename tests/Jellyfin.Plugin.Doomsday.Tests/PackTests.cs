using System.Text;
using Jellyfin.Plugin.Doomsday.Packs;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class PackTests
{
    private static readonly PackRegistry Registry = new();

    [Fact]
    public void ShippedPacksLoadAndValidate()
    {
        Assert.NotEmpty(Registry.All);
        foreach (var pack in Registry.All)
        {
            Assert.Empty(PackValidator.Validate(pack));
        }
    }

    [Fact]
    public void McuPackHasStandardAndLegacyRoutes()
    {
        var mcu = Registry.Get("mcu");
        Assert.NotNull(mcu);

        Assert.Equal(
            ["chronological", "chronological-legacy",
             "essentials", "essentials-legacy",
             "release", "release-legacy"],
            mcu.Routes.Keys.Order());

        Assert.Equal(new DateOnly(2026, 12, 18),
            mcu.Finale!.ReleaseDate);
    }

    [Fact]
    public void StandardFullRoutesCoverEveryNonLegacyNode()
    {
        var mcu = Registry.Get("mcu")!;

        var standard = mcu.Nodes
            .Where(n => n.Group != "Marvel Legacy")
            .Select(n => n.Key)
            .Order()
            .ToList();

        Assert.Equal(94, standard.Count);
        Assert.Equal(standard, mcu.Routes["release"].Keys.Order());
        Assert.Equal(standard, mcu.Routes["chronological"].Keys.Order());
    }

    [Fact]
    public void ExtendedFullRoutesCoverEveryNode()
    {
        var mcu = Registry.Get("mcu")!;
        var all = mcu.Nodes.Select(n => n.Key).Order().ToList();

        Assert.Equal(104, all.Count);
        Assert.Equal(all, mcu.Routes["release-legacy"].Keys.Order());
        Assert.Equal(all, mcu.Routes["chronological-legacy"].Keys.Order());
    }

    [Fact]
    public void LegacyChapterContainsExactlyTenMovies()
    {
        var mcu = Registry.Get("mcu")!;

        var legacy = mcu.Nodes
            .Where(n => n.Group == "Marvel Legacy")
            .ToList();

        Assert.Equal(10, legacy.Count);
        Assert.All(legacy, n => Assert.Equal(NodeType.Movie, n.Type));

        Assert.Equal(
            ["legacy-howard", "legacy-blade", "legacy-blade-2",
             "legacy-daredevil", "legacy-punisher",
             "legacy-blade-trinity", "legacy-elektra",
             "legacy-ghost-rider", "legacy-punisher-war-zone",
             "legacy-ghost-rider-2"],
            legacy.Select(n => n.Key));

        var years = legacy.Select(n => n.Year).ToList();
        Assert.Equal(years.Order(), years);
    }

    [Theory]
    [InlineData("release", 94)]
    [InlineData("chronological", 94)]
    [InlineData("essentials", 20)]
    public void LegacyRoutesPreserveOriginalViewingOrder(
        string routeId, int standardCount)
    {
        var mcu = Registry.Get("mcu")!;

        var legacy = mcu.Nodes
            .Where(n => n.Group == "Marvel Legacy")
            .Select(n => n.Key)
            .ToList();

        var standard = mcu.Routes[routeId];
        var extended = mcu.Routes[$"{routeId}-legacy"];

        Assert.Equal(standardCount, standard.Keys.Count);
        Assert.Equal(standardCount + 10, extended.Keys.Count);

        Assert.DoesNotContain(standard.Keys, k => legacy.Contains(k));
        Assert.Equal(legacy, extended.Keys.Take(10));
        Assert.Equal(standard.Keys, extended.Keys.Skip(10));
    }

    [Theory]
    [InlineData("release")]
    [InlineData("chronological")]
    [InlineData("essentials")]
    public void LegacyPlaylistsHaveDistinctNames(string routeId)
    {
        var mcu = Registry.Get("mcu")!;

        var standard = Paths.PlaylistService.PlaylistName(
            mcu, mcu.Routes[routeId]);

        var extended = Paths.PlaylistService.PlaylistName(
            mcu, mcu.Routes[$"{routeId}-legacy"]);

        Assert.NotEqual(standard, extended);
    }

    [Fact]
    public void ReleaseRouteIsInYearOrder()
    {
        var mcu = Registry.Get("mcu")!;
        var byKey = mcu.Nodes.ToDictionary(n => n.Key);
        var years = mcu.Routes["release"].Keys.Select(k => byKey[k].Year).ToList();
        Assert.Equal(years.Order(), years);
    }

    [Fact]
    public void TvNodesParseSeasons()
    {
        var loki = Registry.Get("mcu")!.Nodes.Single(n => n.Key == "loki-s2");
        Assert.Equal(NodeType.Tv, loki.Type);
        Assert.Equal([2], loki.Seasons!);
    }

    [Fact]
    public void ValidatorCatchesUnknownAndDuplicateKeys()
    {
        var pack = Parse("""
            {"id":"t","name":"T","version":1,
             "nodes":[{"key":"a","tmdb":1,"type":"movie","title":"A","year":2000},
                      {"key":"a","tmdb":2,"type":"movie","title":"A2","year":2001}],
             "routes":{"r":{"name":"R","keys":["a","b","a"]}}}
            """, validate: false);
        var errors = PackValidator.Validate(pack);
        Assert.Contains(errors, e => e.Contains("duplicate node key 'a'", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("unknown key 'b'", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("lists 'a' twice", StringComparison.Ordinal));
    }

    [Fact]
    public void ValidatorAllowsSameShowWithDistinctSeasons()
    {
        var pack = Parse("""
            {"id":"t","name":"T","version":1,
             "nodes":[{"key":"s1","tmdb":5,"type":"tv","seasons":[1],"title":"S","year":2000},
                      {"key":"s2","tmdb":5,"type":"tv","seasons":[2],"title":"S","year":2001}],
             "routes":{"r":{"name":"R","keys":["s1","s2"]}}}
            """, validate: false);
        Assert.Empty(PackValidator.Validate(pack));
    }

    [Fact]
    public void ValidatorRejectsACharacterIntroducedTwice()
    {
        var pack = Parse("""
            {"id":"t","name":"T","version":1,
             "nodes":[{"key":"a","tmdb":1,"type":"movie","title":"A","year":2000,"introduces":[{"name":"Hulk","actor":"Edward Norton"}]},
                      {"key":"b","tmdb":2,"type":"movie","title":"B","year":2001,"introduces":[{"name":"hulk","actor":"Mark Ruffalo"}]}],
             "routes":{"r":{"name":"R","keys":["a","b"]}}}
            """, validate: false);
        Assert.Contains(PackValidator.Validate(pack), e => e.Contains("'Hulk' is introduced more than once (a, b)", StringComparison.Ordinal));
    }

    [Fact]
    public void McuDebutsAreWhereTheyHappened()
    {
        var mcu = Registry.Get("mcu")!;
        string DebutOf(string name) => mcu.Nodes.Single(n => (n.Introduces ?? []).Any(c => c.Name == name)).Key;
        Assert.Equal("incredible-hulk", DebutOf("Hulk"));
        Assert.Equal("iron-man-2", DebutOf("Black Widow"));
        Assert.Equal("civil-war", DebutOf("Black Panther"));
        Assert.Equal("civil-war", DebutOf("Spider-Man"));
        Assert.Equal("guardians", DebutOf("Thanos"));
        Assert.Equal("what-if-s2", DebutOf("Kahhori"));
        Assert.Equal("visionquest", DebutOf("Jocasta"));
        Assert.Contains(mcu.Finale!.Introduces!, c => c.Name == "Doctor Doom");
    }

    [Theory]
    [InlineData("https://evil.example/x.jpg")]
    [InlineData("../art/x.jpg")]
    [InlineData("abc.gif")]
    public void CuratedImagesMustBeTmdbFileNames(string file)
    {
        var pack = Parse("""
            {"id":"t","name":"T","version":1,
             "finale":{"title":"F","type":"movie","releaseDate":"2030-01-01","backdrop":"FILE"},
             "nodes":[{"key":"a","tmdb":1,"type":"movie","title":"A","year":2000}],
             "routes":{"r":{"name":"R","keys":["a"]}}}
            """.Replace("FILE", file, StringComparison.Ordinal), validate: false);
        Assert.Contains(PackValidator.Validate(pack), e => e.Contains("invalid TMDB image", StringComparison.Ordinal));
    }

    [Fact]
    public void CuratedImagesAreTheOnlyOnesServed()
    {
        var mcu = Registry.Get("mcu")!;
        Assert.True(Registry.HasTmdbImage(mcu.Finale!.Backdrop!));
        Assert.True(Registry.HasTmdbImage(mcu.Finale.Introduces!.Single(c => c.Name == "Doctor Doom").Image!));
        Assert.False(Registry.HasTmdbImage("aaaaaaaaaaaaaaaa.jpg"));
    }

    [Fact]
    public void ParseRejectsInvalidPack()
    {
        var ex = Assert.Throws<InvalidDataException>(() => Parse("""
            {"id":"t","name":"T","version":1,
             "nodes":[{"key":"a","tmdb":1,"type":"movie","title":"A","year":2000}],
             "routes":{"r":{"name":"R","keys":["missing"]}}}
            """));
        Assert.Contains("unknown key 'missing'", ex.Message, StringComparison.Ordinal);
    }

    private static PathPack Parse(string json, bool validate = true)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        if (validate)
        {
            return PackRegistry.Parse(stream);
        }

        return System.Text.Json.JsonSerializer.Deserialize<PathPack>(stream, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}

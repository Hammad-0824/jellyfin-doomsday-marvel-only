using System.Text.Json;
using Jellyfin.Plugin.Doomsday.Preferences;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class PreferenceValidatorTests
{
    [Theory]
    [InlineData("countdown", "null")]
    [InlineData("countdown", "\"2026-12-18T08:15:00Z\"")]
    [InlineData("selectedPack", "\"animation\"")]
    [InlineData("selectedRoute", "\"release-legacy\"")]
    [InlineData("includeLegacy", "true")]
    [InlineData("universe:animation", "false")]
    [InlineData("excluded:mcu", "[\"ironheart\",\"echo\"]")]
    [InlineData("excluded:xmen", "[]")]
    [InlineData("collections:mcu", "{\"netflix\":true,\"shield\":false}")]
    public void ValidPreferencesAreAccepted(string key, string json)
    {
        using var document = JsonDocument.Parse(json);

        Assert.True(
            PreferenceValidator.IsValid(key, document.RootElement));
    }

    [Theory]
    [InlineData("countdown", "\"not-a-date\"")]
    [InlineData("countdown", "123")]
    [InlineData("selectedPack", "\"../mcu\"")]
    [InlineData("selectedRoute", "false")]
    [InlineData("includeLegacy", "\"true\"")]
    [InlineData("universe:animation", "1")]
    [InlineData("excluded:mcu", "[1,2]")]
    [InlineData("excluded:mcu", "[\"../invalid\"]")]
    [InlineData("collections:mcu", "{\"shield\":\"true\"}")]
    [InlineData("collections:mcu", "[]")]
    [InlineData("unknown", "true")]
    [InlineData("excluded:../mcu", "[]")]
    public void InvalidPreferencesAreRejected(string key, string json)
    {
        using var document = JsonDocument.Parse(json);

        Assert.False(
            PreferenceValidator.IsValid(key, document.RootElement));
    }
}

using System.Text.Json;
using Jellyfin.Plugin.Doomsday.Preferences;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class UserPreferenceStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(
        Path.GetTempPath(),
        "doomsday-preferences-tests",
        Guid.NewGuid().ToString("N"));

    private UserPreferenceStore CreateStore() => new(_folder);

    private static PreferenceUpdate Update(string key, object? value)
    {
        return new PreferenceUpdate
        {
            Settings = new Dictionary<string, JsonElement>
            {
                [key] = JsonSerializer.SerializeToElement(value)
            }
        };
    }

    [Fact]
    public async Task NewUserHasNoPreferences()
    {
        var result = await CreateStore().GetAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task PreferencesSurviveNewStoreInstance()
    {
        var user = Guid.NewGuid();
        var store = CreateStore();

        await store.UpdateAsync(
            user, Update("countdown", "2026-12-18T08:15:00Z"));

        var result = await CreateStore().GetAsync(user);

        Assert.NotNull(result);
        Assert.Equal(
            "2026-12-18T08:15:00Z",
            result.Settings["countdown"].GetString());
    }

    [Fact]
    public async Task PreferencesAreIsolatedBetweenUsers()
    {
        var store = CreateStore();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        await store.UpdateAsync(first, Update("selectedPack", "mcu"));
        await store.UpdateAsync(second, Update("selectedPack", "xmen"));

        var a = await store.GetAsync(first);
        var b = await store.GetAsync(second);

        Assert.NotNull(a);
        Assert.NotNull(b);

        Assert.Equal("mcu", a.Settings["selectedPack"].GetString());
        Assert.Equal("xmen", b.Settings["selectedPack"].GetString());
    }

    [Fact]
    public async Task PartialUpdatePreservesOtherSettings()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await store.UpdateAsync(user, Update("includeLegacy", true));

        var result = await store.UpdateAsync(
            user, Update("selectedPack", "animation"));

        Assert.True(result.Settings["includeLegacy"].GetBoolean());
        Assert.Equal(
            "animation",
            result.Settings["selectedPack"].GetString());
    }

    [Fact]
    public async Task SecondDeviceCannotOverwriteMigration()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await store.UpdateAsync(
            user, Update("selectedPack", "mcu"), true);

        var result = await store.UpdateAsync(
            user, Update("selectedPack", "xmen"), true);

        Assert.Equal("mcu", result.Settings["selectedPack"].GetString());
        Assert.Equal(1L, result.Revision);
    }

    [Fact]
    public async Task CountdownCanBeReset()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await store.UpdateAsync(
            user, Update("countdown", "2026-12-18T08:15:00Z"));

        var result = await store.UpdateAsync(
            user, Update("countdown", null));

        Assert.Equal(
            JsonValueKind.Null,
            result.Settings["countdown"].ValueKind);
    }

    [Fact]
    public async Task RevisionIncrementsOnUpdate()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        var first = await store.UpdateAsync(
            user, Update("includeLegacy", false));

        var second = await store.UpdateAsync(
            user, Update("includeLegacy", true));

        Assert.Equal(1L, first.Revision);
        Assert.Equal(2L, second.Revision);
        Assert.NotNull(second.UpdatedAt);
    }

    [Fact]
    public async Task ConcurrentUpdatesPreserveDifferentKeys()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await Task.WhenAll(
            store.UpdateAsync(user, Update("includeLegacy", true)),
            store.UpdateAsync(user, Update("universe:animation", true)),
            store.UpdateAsync(user, Update("selectedPack", "mcu")));

        var result = await store.GetAsync(user);

        Assert.NotNull(result);
        Assert.Equal(3, result.Settings.Count);
        Assert.Equal(3L, result.Revision);
    }

    [Fact]
    public async Task InvalidUpdateDoesNotOverwritePreferences()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await store.UpdateAsync(
            user, Update("selectedPack", "mcu"));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            store.UpdateAsync(user, Update("countdown", "invalid-date")));

        var result = await store.GetAsync(user);

        Assert.NotNull(result);
        Assert.Equal(1L, result.Revision);
        Assert.Equal("mcu", result.Settings["selectedPack"].GetString());
    }

    [Fact]
    public async Task ExclusionsArePersisted()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await store.UpdateAsync(
            user,
            Update("excluded:mcu", new[] { "ironheart", "echo" }));

        var result = await CreateStore().GetAsync(user);

        Assert.NotNull(result);
        Assert.Equal(
            2,
            result.Settings["excluded:mcu"].GetArrayLength());
    }

    [Fact]
    public async Task CollectionSettingsArePersisted()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await store.UpdateAsync(
            user,
            Update("collections:mcu",
                new Dictionary<string, bool>
                {
                    ["netflix"] = true,
                    ["shield"] = false
                }));

        var result = await CreateStore().GetAsync(user);

        Assert.NotNull(result);

        var collections = result.Settings["collections:mcu"];

        Assert.True(collections.GetProperty("netflix").GetBoolean());
        Assert.False(collections.GetProperty("shield").GetBoolean());
    }

    [Fact]
    public async Task ConcurrentMigrationOnlyInitializesOnce()
    {
        var store = CreateStore();
        var user = Guid.NewGuid();

        await Task.WhenAll(
            store.UpdateAsync(
                user, Update("selectedPack", "mcu"), true),
            store.UpdateAsync(
                user, Update("selectedPack", "xmen"), true));

        var result = await store.GetAsync(user);

        Assert.NotNull(result);
        Assert.Equal(1L, result.Revision);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }
}

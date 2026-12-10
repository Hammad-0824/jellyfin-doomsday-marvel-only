using System.Text.Json;

namespace Jellyfin.Plugin.Doomsday.Preferences;

/// <summary>
/// Thread-safe, persistent storage for per-user personalization.
/// </summary>
public sealed class UserPreferenceStore
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string? _folder;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public UserPreferenceStore()
    {
    }

    internal UserPreferenceStore(string folder)
    {
        _folder = folder;
    }

    private string Folder =>
        _folder ?? Path.Combine(
            Plugin.Instance?.DataFolderPath
                ?? throw new InvalidOperationException(
                    "Doomsday plugin is not initialized."),
            "preferences");

    private string UserFile(Guid userId) =>
        Path.Combine(Folder, userId.ToString("N") + ".json");

    private async Task<UserPreferences?> ReadAsync(
        Guid userId,
        CancellationToken ct)
    {
        var file = UserFile(userId);

        if (!File.Exists(file))
        {
            return null;
        }

        await using var stream = File.OpenRead(file);

        return await JsonSerializer.DeserializeAsync<UserPreferences>(
            stream, JsonOptions, ct).ConfigureAwait(false)
            ?? throw new InvalidDataException("Invalid preference file.");
    }

    public async Task<UserPreferences?> GetAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct).ConfigureAwait(false);

        try
        {
            return await ReadAsync(userId, ct).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<UserPreferences> UpdateAsync(
        Guid userId,
        PreferenceUpdate update,
        bool initializeOnly = false,
        CancellationToken ct = default)
    {
        if (update.Settings is null
            || update.Settings.Count > 100
            || update.Settings.Any(p =>
                !PreferenceValidator.IsValid(p.Key, p.Value)))
        {
            throw new ArgumentException("Invalid preference settings.");
        }

        await _gate.WaitAsync(ct).ConfigureAwait(false);

        try
        {
            var existing = await ReadAsync(userId, ct)
                .ConfigureAwait(false);

            // Only the first device may migrate its local settings.
            if (initializeOnly && existing is not null)
            {
                return existing;
            }

            var preferences = existing ?? new UserPreferences();

            foreach (var setting in update.Settings)
            {
                preferences.Settings[setting.Key] = setting.Value.Clone();
            }

            preferences.Revision++;
            preferences.UpdatedAt = DateTimeOffset.UtcNow;

            Directory.CreateDirectory(Folder);

            var destination = UserFile(userId);
            var temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";

            try
            {
                await using (var stream = File.Create(temporary))
                {
                    await JsonSerializer.SerializeAsync(
                        stream, preferences, JsonOptions, ct)
                        .ConfigureAwait(false);

                    await stream.FlushAsync(ct).ConfigureAwait(false);
                }

                File.Move(temporary, destination, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporary))
                {
                    File.Delete(temporary);
                }
            }

            return preferences;
        }
        finally
        {
            _gate.Release();
        }
    }
}

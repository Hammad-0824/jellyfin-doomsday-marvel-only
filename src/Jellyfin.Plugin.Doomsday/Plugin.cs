using Jellyfin.Plugin.Doomsday.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Doomsday;

/// <summary>
/// Franchise watch paths for Jellyfin.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    /// <summary>Gets the running plugin instance.</summary>
    public static Plugin? Instance { get; private set; }

    /// <inheritdoc />
    public override string Name => "Doomsday: Marvel Edition";

    /// <inheritdoc />
    public override Guid Id => Guid.Parse("925e994d-320a-4faa-a11a-6f371547a7ed");

    /// <inheritdoc />
    public override string Description => "A permanent Marvel watch companion for Jellyfin. Track your viewing progress, explore six Marvel universes, personalize viewing timelines, synchronize preferences across devices and create native playlists. Continue your Marvel journey beyond Avengers: Doomsday.";

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        return
        [
            new PluginPageInfo
            {
                Name = Name,
                EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.html",
            },
        ];
    }
}

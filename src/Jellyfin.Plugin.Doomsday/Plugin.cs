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
    public override string Description => "Explore five Marvel universes, including the MCU, X-Men, Spider-Man, Fantastic Four and Sony's Spider-Man Universe, with optional Legacy Marvel movies, curated watch paths, character introductions, native playlists and a live countdown to Avengers: Doomsday.";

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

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
    public override string Description => "Explore six Marvel universes, including the MCU, Spider-Man, X-Men, Fantastic Four, Sony's Spider-Man Universe and Marvel Animation. Personalize your watch paths, synchronize preferences across devices, track viewing progress, create native playlists and customize your Avengers countdown.";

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

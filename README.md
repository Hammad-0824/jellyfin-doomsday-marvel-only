# DOOMSDAY — MARVEL EDITION

**Your Marvel. Your Journey.**

A permanent Marvel watch companion for Jellyfin.

Track your viewing progress, explore the Marvel multiverse,
discover curated viewing timelines and personalize your journey.

Originally developed as an expansion of an Avengers countdown
plugin, Marvel Edition has evolved into a dedicated Marvel
viewing companion designed to continue well beyond Doomsday.

**More than a countdown. A journey through the Marvel multiverse.**

<p align="center">
  <img src="https://img.shields.io/badge/Jellyfin-12.4%2B-00a4dc?style=for-the-badge&logo=jellyfin" alt="Jellyfin">
  <img src="https://img.shields.io/badge/.NET-10-512bd4?style=for-the-badge&logo=dotnet" alt=".NET">
  <img src="https://img.shields.io/badge/Svelte-5-ff3e00?style=for-the-badge&logo=svelte" alt="Svelte">
  <img src="https://img.shields.io/badge/License-GPL--3.0-blue?style=for-the-badge" alt="License">
  <a href="https://github.com/Hammad-0824/jellyfin-doomsday-marvel-only/releases">
    <img src="https://img.shields.io/github/downloads/Hammad-0824/jellyfin-doomsday-marvel-only/total?style=for-the-badge" alt="Downloads">
  </a>
  <a href="https://github.com/tjklint/jellyfin-doomsday">
    <img src="https://img.shields.io/badge/Based%20on-Original%20Doomsday-238636?style=for-the-badge&logo=github" alt="Original Project">
  </a>
</p>

---

## Acknowledgement — The Original Creator

> [!IMPORTANT]
> **Before anything else, full credit goes to [tjklint](https://github.com/tjklint), the original creator of [Jellyfin Doomsday](https://github.com/tjklint/jellyfin-doomsday).**
>
> This project is an independently maintained expansion of his original work, not a creation built from scratch. The core plugin architecture, cinematic roadmap, visual identity, Jellyfin integration and original MCU experience are the result of his work and creativity.
>
> Marvel Edition builds upon that foundation as an independently maintained, Marvel-focused watch companion, with six universes, expanded viewing timelines, personalized watch paths and persistent per-user preferences.
>
> **Without his original work, this edition would not have been possible.**
>
> If you enjoy Marvel Edition, please consider giving the original repository a star and supporting its creator. His work deserves the recognition.

<p align="center">
  <a href="https://github.com/tjklint/jellyfin-doomsday">
    <img src="https://img.shields.io/badge/Star%20the-Original%20Project-238636?style=for-the-badge&logo=github" alt="Star the Original Project">
  </a>
  <a href="https://github.com/sponsors/tjklint">
    <img src="https://img.shields.io/badge/Support%20the-Original%20Creator-ea4aaa?style=for-the-badge&logo=githubsponsors" alt="Support the Original Creator">
  </a>
</p>

---

## Beyond the Countdown

Marvel Edition is designed to be a permanent part of your
Jellyfin experience, not just a temporary preparation guide
for an upcoming Avengers movie.

Its primary purpose is to help you chart your Marvel journey:
track what you have watched, discover what comes next,
explore different universes and build personalized viewing paths.

The Avengers countdown remains an optional part of that
experience. As new Marvel projects arrive, the catalogue
and viewing timelines are intended to continue evolving.

**The countdown is temporary. The journey continues.**

[Installation](#installation) |
[Features](#features) |
[Watch Progress](#track-your-marvel-journey) |
[Personalization](#personalized-watch-paths) |
[Viewing Routes](#universes-and-viewing-routes) |
[Future Vision](#the-future-of-marvel-edition)

## Your Marvel, Your Journey — v1.2.0

The biggest expansion of Marvel Edition yet.

**6 universes | 327 curated entries | 37 route definitions | 247 automated tests**

<p align="center">
  <a href="docs/media/multiverse-navigation.mp4">
    <img src="docs/media/multiverse-v1.2.png" width="100%" alt="Yggdrasil multiverse navigation">
  </a>
</p>

<p align="center">
  <a href="docs/media/multiverse-navigation.mp4">Watch the multiverse navigation demonstration</a>
</p>

Read the [complete v1.2.0 release notes](docs/releases/v1.2.0.md),
including the personal story behind this update and the future
vision for Marvel Edition.

## Features

### Track Your Journey

- Automatic Jellyfin watch-progress tracking.
- Six interconnected Marvel universes.
- 327 curated watch-path entries and 37 route definitions.
- Character introductions and actor portraits.
- Locked posters for titles missing from your library.
- Native Jellyfin playlist creation.
- Episode-level viewing segments for television crossovers.
- Dedicated Spider-Man: No Way Home crossover milestone.

### Make It Yours

- Personalized movie, television and season exclusions.
- Customizable collections and phases.
- Authenticated per-user preference storage.
- Cross-device preference synchronization.
- Personalized Avengers countdown.

### Explore the Multiverse

- Yggdrasil-inspired navigation with animated timelines.
- Direct navigation back to Jellyfin Home.
- Responsive desktop and mobile interfaces.
- Reduced-motion support.
- Optional native Jellyfin header and side-menu integration.

## Track Your Marvel Journey

Marvel Edition uses your existing Jellyfin library and
watch history to help you chart your progress through
the Marvel multiverse.

- See which entries you have already watched.
- Track completion across your selected viewing routes.
- Discover what to watch next.
- Identify titles missing from your media library.
- Follow character introductions and cinematic milestones.
- Generate native Jellyfin playlists for your chosen routes.
- Preserve your watch history when changing preferences.

Whether you are exploring Marvel for the first time,
revisiting a favourite storyline or completing an entire
universe, your progress remains connected to your
Jellyfin account.

## Personalized Watch Paths

Your Marvel journey should be yours to define.

Choose which movies, television shows, seasons and collections
belong in your personal viewing experience.

<p align="center">
  <a href="docs/media/personalized-watch-paths.mp4">
    <img src="docs/media/path-customizer.png" width="100%" alt="Personalized watch paths">
  </a>
</p>

<p align="center">
  <a href="docs/media/personalized-watch-paths.mp4">Watch the personalization demonstration</a>
</p>

- Search and filter movies and television shows.
- Exclude individual titles and seasons.
- Customize collections and phases.
- Restore excluded content whenever you want.
- Automatically adapt viewing routes, progress and playlists.
- Preserve your existing Jellyfin watch history.

Your preferences are stored per Jellyfin user and synchronized
across devices.

### Why Personalization?

When I first modified Doomsday, I removed several movies and
television shows that I personally considered weaker entries.

As the project grew, I realized that my preferences should
not dictate someone else's Marvel experience.

Those titles have now been restored, and everyone has the
freedom to decide what belongs in their own watch paths.

## Yggdrasil — The Multiverse

The redesigned navigation brings the interconnected Marvel
multiverse to life through an original cosmic tree and 22
animated timeline strands.

The MCU follows a single Sacred Timeline, while the other
universes branch into multiple timelines.

| Universe | Timeline strands |
|---|---:|
| Marvel Cinematic Universe | 1 |
| Spider-Man | 5 |
| X-Men | 3 |
| Fantastic Four | 3 |
| Sony's Spider-Man Universe | 5 |
| Marvel Animation | 5 |

Every strand belonging to the selected universe illuminates
and animates. The connections dynamically adapt to the
universes you enable.

## Expanded Marvel Cinematic Universe

The MCU now includes an expanded catalogue of 104 curated
entries, including optional collections and Legacy Marvel movies.

<p align="center">
  <img src="docs/media/mcu-v1.2.png" width="100%" alt="Expanded MCU watch path">
</p>

<table>
  <tr>
    <td align="center" width="50%">
      <b>Agents of S.H.I.E.L.D. Saga</b>
      <img src="docs/media/agents-of-shield.png" width="100%" alt="Agents of SHIELD integration">
    </td>
    <td align="center" width="50%">
      <b>Netflix Defenders Saga</b>
      <img src="docs/media/defenders-saga.png" width="100%" alt="Netflix Defenders Saga">
    </td>
  </tr>
</table>

The expanded experience includes Agents of S.H.I.E.L.D.,
Agent Carter, Slingshot, Marvel One-Shots and the Netflix
Defenders Saga, with episode-level segments for relevant
television crossovers.

Previously excluded titles have also been restored:

- Ironheart
- Echo
- Secret Invasion
- The Marvels
- She-Hulk

## Marvel Animation

Explore a dedicated animation universe featuring 190 curated
entries and 12 viewing routes.

<p align="center">
  <img src="docs/media/marvel-animation.png" width="100%" alt="Marvel Animation universe">
</p>

Explore classic animated adventures, modern television shows,
animated movies, anime, LEGO specials, motion comics and shorts.

## Universes and Viewing Routes

| Universe | Entries | Route definitions |
|---|---:|---:|
| Marvel Cinematic Universe | 104 | 6 |
| Spider-Man Universe | 8 | 5 |
| X-Men Universe | 14 | 5 |
| Fantastic Four | 4 | 4 |
| Sony's Spider-Man Universe | 7 | 5 |
| Marvel Animation | 190 | 12 |
| **Total** | **327** | **37** |

Catalogue entries include movies, seasons, specials and
episode segments. Some titles appear in multiple universes.
The MCU route definitions include three Legacy variants.

### Available Routes

| Universe | Viewing routes |
|---|---|
| MCU | Release, Chronological, Essentials, Legacy variants |
| Spider-Man | Release, Raimi, Webb, Spider-Verse, Complete Saga |
| X-Men | Release, Chronological, Wolverine, Deadpool, Essentials |
| Fantastic Four | Release, Original Duology, Reboot, Complete Saga |
| Sony | Release, Venom Trilogy, Beyond Venom, Spider-Noir, Complete Saga |
| Animation | Release, Spider-Man, X-Men, Avengers, Fantastic Four, Movies, Anime, LEGO, Motion Comics, Modern, Family, Shorts |

## Customize Your Multiverse

<p align="center">
  <img src="docs/media/collection-customizer.png" width="100%" alt="Collection customization">
</p>

Use the customization controls to enable additional universes
and collections.

| Universe or collection | Enabled by default |
|---|---|
| MCU | Yes |
| Spider-Man | Yes |
| X-Men | Yes |
| Fantastic Four | No |
| Sony's Spider-Man Universe | No |
| Marvel Animation | No |
| Netflix Defenders Saga | Yes |
| Agents of S.H.I.E.L.D. Saga | No |
| Marvel Legacy | No |

Existing saved preferences take precedence over these defaults.

### Marvel Legacy

Enable the optional Marvel Legacy chapter to explore ten
classic Marvel movies.

| Movie | Year |
|---|---:|
| Howard the Duck | 1986 |
| Blade | 1998 |
| Blade II | 2002 |
| Daredevil | 2003 |
| The Punisher | 2004 |
| Blade: Trinity | 2004 |
| Elektra | 2005 |
| Ghost Rider | 2007 |
| Punisher: War Zone | 2008 |
| Ghost Rider: Spirit of Vengeance | 2011 |

Legacy Marvel extends the three MCU viewing routes.

## Your Personal Countdown

The Avengers countdown is a secondary feature of
Marvel Edition, complementing its permanent watch-tracking
and personalization experience.

The countdown is no longer limited to the official release date.

Set the exact day and time you plan to watch Avengers: Doomsday,
whether that is an opening-day screening or a movie night
with friends and family.

<p align="center">
  <a href="docs/media/countdown-customization.mp4">
    <img src="docs/media/countdown-customizer.png" width="100%" alt="Personal countdown customization">
  </a>
</p>

<p align="center">
  <a href="docs/media/countdown-customization.mp4">Watch the countdown customization demonstration</a>
</p>

This was one of my original intentions when I started
modifying the plugin: a countdown to my own movie experience,
rather than just the official release date.

## Mobile Experience — v1.2.0

Enjoy personalized viewing paths, responsive multiverse
navigation and watch-progress tracking on mobile devices.

<p align="center">
  <img src="docs/media/mobile-v1.2.jpg" width="40%" alt="Updated mobile experience">
</p>

## The Future of Marvel Edition

Doomsday was the beginning of this project, not its endpoint.

The long-term vision is to create a permanent Marvel watch
companion within Jellyfin, allowing fans to chart their
viewing journeys for years to come.

### Planned Direction

- Continue expanding the catalogue as new Marvel projects arrive.
- Maintain and refine existing viewing timelines.
- Expand character-specific and storyline-specific viewing paths.
- Improve watch-progress tracking and personalization.
- Transition the countdown to Avengers: Secret Wars and
  future Avengers films.
- Continue improving the experience based on community feedback.

The project is not intended to replace the original Doomsday
plugin or its broader multi-franchise experience. Marvel Edition
follows a specialized direction focused on the Marvel multiverse,
personalization and long-term viewing progress.

**The countdown is temporary. The journey continues.**

---

## Installation

Requires Jellyfin 12.4.0 or a compatible later version.

> [!IMPORTANT]
> Marvel Edition is an alternative to the original Doomsday plugin. Uninstall the original before installing Marvel Edition, as both currently share API endpoints and integration components.

### Plugin Repository (Recommended)

1. Open your Jellyfin Dashboard.
2. Navigate to **Plugins → Repositories**.
3. Add a new repository named **Doomsday: Marvel Edition**.
4. Enter the following repository URL:

```
https://raw.githubusercontent.com/Hammad-0824/jellyfin-doomsday-marvel-only/gh-pages/manifest.json
```

5. Open the plugin catalogue.
6. Install **Doomsday: Marvel Edition**.
7. Restart Jellyfin.

### Manual Installation

Download the latest ZIP from the [Releases](https://github.com/Hammad-0824/jellyfin-doomsday-marvel-only/releases) page.

Extract the DLL into a dedicated plugin directory and restart Jellyfin.

## Usage

Open the following address on your Jellyfin server:

```
https://YOUR-JELLYFIN-SERVER/Doomsday/
```

Choose your universe, select a viewing route and begin your journey.

### Optional Jellyfin Integrations

For a more integrated experience, optionally install:

| Plugin | Function |
|---|---|
| [File Transformation](https://github.com/IAmParadox27/jellyfin-plugin-file-transformation) | Adds the Doomsday button to Jellyfin's header. |
| [Plugin Pages](https://github.com/IAmParadox27/jellyfin-plugin-pages) | Enables the embedded experience and side-menu integration. |

These plugins are optional. The standalone Doomsday interface works without them.

## Previous Releases

### The Multiverse Expansion — v1.1.0

Expand your cinematic journey with optional Marvel universes and classic Marvel movies.

<p align="center">
  <img src="docs/media/universes-expanded.png" width="100%" alt="All five Marvel universes">
</p>

<table>
  <tr>
    <td align="center" width="50%">
      <b>Customize Your Multiverse</b>
      <img src="docs/media/customize-universes.png" width="100%" alt="Universe customization panel">
    </td>
    <td align="center" width="50%">
      <b>Marvel Legacy — Chapter 00</b>
      <img src="docs/media/marvel-legacy.png" width="100%" alt="Legacy Marvel movies">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <b>Fantastic Four</b>
      <img src="docs/media/fantastic-four.png" width="100%" alt="Fantastic Four universe">
    </td>
    <td align="center" width="50%">
      <b>Sony's Spider-Man Universe</b>
      <img src="docs/media/ssu.png" width="100%" alt="Sony Marvel universe">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <b>Venom Trilogy</b>
      <img src="docs/media/venom-trilogy.png" width="100%" alt="Venom Trilogy">
    </td>
    <td align="center" width="50%">
      <b>Beyond Venom</b>
      <img src="docs/media/beyond-venom.png" width="100%" alt="Beyond Venom">
    </td>
  </tr>
</table>

---

### Original Desktop Experience

<table>
  <tr>
    <td align="center" width="50%">
      <b>Marvel Cinematic Universe</b>
      <img src="docs/media/mcu.png" width="100%" alt="MCU viewing routes">
    </td>
    <td align="center" width="50%">
      <b>X-Men Universe</b>
      <img src="docs/media/xmen.png" width="100%" alt="X-Men viewing routes">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <b>Spider-Man Universe</b>
      <img src="docs/media/spiderman.png" width="100%" alt="Spider-Man viewing routes">
    </td>
    <td align="center" width="50%">
      <b>No Way Home — Multiverse Milestone</b>
      <img src="docs/media/milestone.png" width="100%" alt="No Way Home crossover milestone">
    </td>
  </tr>
</table>

### Original Avengers: Doomsday Finale

The original cinematic finale and countdown experience.

Experience the cinematic finale and prepare for Avengers: Doomsday with a live countdown.

<p align="center">
  <img src="docs/media/finale.png" width="100%" alt="Avengers Doomsday finale">
</p>

### Original Mobile Experience

The cinematic roadmap is also accessible on mobile devices, allowing you to explore viewing routes and track your progress on the go.

<p align="center">
  <img src="docs/media/countdown-mobile.jpg" width="19%" alt="Mobile countdown">
  <img src="docs/media/mcu-mobile.jpg" width="19%" alt="Mobile MCU">
  <img src="docs/media/xmen-mobile.jpg" width="19%" alt="Mobile X-Men">
  <img src="docs/media/spiderman-mobile.jpg" width="19%" alt="Mobile Spider-Man">
  <img src="docs/media/finale-mobile.jpg" width="19%" alt="Mobile finale">
</p>

---

## Building from Source

### Requirements

- Node.js 22 or newer, compatible with the project's dependencies
- .NET 10 SDK
- Git

```bash
git clone https://github.com/Hammad-0824/jellyfin-doomsday-marvel-only.git
cd jellyfin-doomsday-marvel-only

cd web
npm ci
npm run check
npm run build
cd ..

dotnet build -c Release
dotnet test -c Release
```

## Feedback and Contributions

Found a bug, have a suggestion or want to contribute?

Visit the [GitHub Issues](https://github.com/Hammad-0824/jellyfin-doomsday-marvel-only/issues) page.

## Credits

Marvel Edition is an independently maintained modification of the original [Jellyfin Doomsday](https://github.com/tjklint/jellyfin-doomsday) project by **tjklint**.

The original developer deserves credit for the core plugin architecture, cinematic roadmap interface, Jellyfin integration and original MCU experience.

Marvel Edition is maintained by **Hammad Ali**, with modifications including expanded Marvel viewing paths, dedicated X-Men and Spider-Man experiences, additional character introductions, multiverse milestones, personalized watch paths, persistent user preferences, Marvel Animation, Yggdrasil navigation and customizable countdowns.

If you appreciate the original project, consider [supporting its developer](https://github.com/sponsors/tjklint).

## Disclaimer

This is an unofficial, community-developed plugin. It is not affiliated with Marvel, Disney, Sony Pictures or the Jellyfin project.

All respective characters, films, trademarks and artwork belong to their respective owners.

## License

This project is distributed under the [GNU General Public License v3.0](LICENSE), retaining the license of the original Doomsday project.

---

<p align="center">
  <b>Your Marvel. Your Journey.</b>
  <br>
  The countdown is temporary. The journey continues.
</p>

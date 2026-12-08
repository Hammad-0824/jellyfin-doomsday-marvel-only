# DOOMSDAY — MARVEL EDITION

**Three Marvel universes. One epic journey. The road to Avengers: Doomsday.**

![Jellyfin](https://img.shields.io/badge/Jellyfin-12.4%2B-00a4dc?style=for-the-badge&logo=jellyfin)

![.NET](https://img.shields.io/badge/.NET-10-512bd4?style=for-the-badge&logo=dotnet)

![Svelte](https://img.shields.io/badge/Svelte-5-ff3e00?style=for-the-badge&logo=svelte)

![License](https://img.shields.io/badge/License-GPL--3.0-blue?style=for-the-badge)

[![Downloads](https://img.shields.io/github/downloads/Hammad-0824/jellyfin-doomsday-marvel-only/total?style=for-the-badge)](https://github.com/Hammad-0824/jellyfin-doomsday-marvel-only/releases)

A Marvel-exclusive edition of the Doomsday plugin for Jellyfin, bringing the Marvel Cinematic Universe, X-Men Universe and Spider-Man Universe together in an interactive cinematic roadmap.

## Features

- Three dedicated Marvel universes.

- 78 curated movie and television entries.

- 13 unique viewing routes.

- Interactive cinematic watch maps.

- Character introductions and actor portraits.

- Automatic watch-progress tracking through Jellyfin.

- Locked posters for titles missing from your library.

- Native Jellyfin playlist creation.

- A dedicated Spider-Man: No Way Home multiverse crossover milestone featuring all three live-action Spider-Men.

- A live countdown to Avengers: Doomsday.

- Optional native Jellyfin header and side-menu integration.

## Universes and viewing routes

| Universe | Entries | Routes |

|---|---:|---|

| Marvel Cinematic Universe | 57 | Release, Chronological, Essentials |

| X-Men Universe | 13 | Release, Chronological, Wolverine, Deadpool, Essentials |

| Spider-Man Universe | 8 | Release, Raimi, Webb, Spider-Verse, Complete Saga |

| **Total** | **78** | **13 routes** |

The viewing paths are intentionally curated to deliver a cohesive cinematic experience rather than strictly following release dates.

All three universes lead towards Avengers: Doomsday.

## Installation

Requires Jellyfin 12.4.0 or a compatible later version.

### Plugin repository

1. Open your Jellyfin Dashboard.

2. Navigate to Plugins → Repositories.

3. Add a new repository named Doomsday: Marvel Edition.

4. Enter the following repository URL:

```

https://raw.githubusercontent.com/Hammad-0824/jellyfin-doomsday-marvel-only/gh-pages/manifest.json

```

5. Open the plugin catalogue.

6. Install Doomsday: Marvel Edition.

7. Restart Jellyfin.

### Manual installation

Download the latest ZIP from the [Releases](https://github.com/Hammad-0824/jellyfin-doomsday-marvel-only/releases) page.

Extract the DLL into a dedicated plugin directory and restart Jellyfin.

**Important:** This edition is an alternative to the original Doomsday plugin. Uninstall the original before installing Marvel Edition, as both currently share API endpoints and integration components.

## Usage

Open the following address on your Jellyfin server:

```

https://YOUR-JELLYFIN-SERVER/Doomsday/

```

Choose your universe, select a viewing route and begin your journey.

For a more integrated experience, optionally install:

- [File Transformation](https://github.com/IAmParadox27/jellyfin-plugin-file-transformation) — adds the Doomsday button to Jellyfin's header.

- [Plugin Pages](https://github.com/IAmParadox27/jellyfin-plugin-pages) — enables the embedded experience and side-menu integration.

## Building from source

Requirements:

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

## Credits

Marvel Edition is an independently maintained modification of the original [Jellyfin Doomsday](https://github.com/tjklint/jellyfin-doomsday) project by **tjklint**.

The original developer deserves credit for the core plugin architecture, cinematic roadmap interface, Jellyfin integration and original MCU experience.

Marvel Edition is maintained by **Hammad Ali**, with modifications including expanded Marvel viewing paths, dedicated X-Men and Spider-Man experiences, additional character introductions, the multiverse crossover milestone and countdown improvements.

If you appreciate the original project, consider [supporting its developer](https://github.com/sponsors/tjklint).

## Disclaimer

This is an unofficial, community-developed plugin. It is not affiliated with Marvel, Disney, Sony Pictures or the Jellyfin project.

All respective characters, films, trademarks and artwork belong to their respective owners.

## License

This project is distributed under the [GNU General Public License v3.0](LICENSE), retaining the license of the original Doomsday project.

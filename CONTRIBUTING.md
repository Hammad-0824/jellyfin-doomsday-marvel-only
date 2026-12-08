# Contributing

Thank you for helping improve Doomsday: Marvel Edition!

This project is exclusively focused on the Marvel Cinematic Universe, X-Men Universe and Spider-Man Universe.

## Contributions are welcome

- Corrections to character introductions and actor information.

- Missing Marvel movies and television shows.

- Improvements to existing viewing routes.

- User interface and visual improvements.

- Jellyfin integration improvements.

- Performance optimizations and bug fixes.

## Franchise packs

The viewing paths are stored in:

- `packs/mcu.json`

- `packs/xmen.json`

- `packs/spiderman.json`

All packs must follow the structure defined in `packs/schema.json`.

Contributions introducing unrelated franchises are outside the scope of Marvel Edition.

## Testing

Before submitting a pull request, run:

```bash

cd web

npm ci

npm run check

npm run build

cd ..

dotnet test -c Release

```

## Reporting issues

Include your Jellyfin version, plugin version, relevant logs and steps to reproduce the issue.

## Credits

This project is based on the original Jellyfin Doomsday plugin by tjklint and is distributed under GPL-3.0.

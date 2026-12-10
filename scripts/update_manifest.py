#!/usr/bin/env python3
"""Adds a release to the Jellyfin plugin repository manifest (manifest.json).

Jellyfin admins add the manifest's URL under Dashboard > Plugins > Repositories, and Jellyfin
installs the zip listed for the newest version whose targetAbi the server supports.

usage: update_manifest.py MANIFEST VERSION ZIP_URL ZIP_PATH CHANGELOG
"""
import datetime
import hashlib
import json
import pathlib
import sys

GUID = "925e994d-320a-4faa-a11a-6f371547a7ed"
TARGET_ABI = "12.4.0.0"  # The Jellyfin.Controller version the plugin is built against.
# Jellyfin downloads this when installing and shows it on the plugin's card in the dashboard.
IMAGE_URL = "https://raw.githubusercontent.com/Hammad-0824/jellyfin-doomsday-marvel-only/main/docs/media/plugin-card.jpg"
DESCRIPTION = "Explore six Marvel universes, including the MCU, Spider-Man, X-Men, Fantastic Four, Sony's Spider-Man Universe and Marvel Animation. Personalize your watch paths, synchronize preferences across devices, track viewing progress, create native playlists and customize your Avengers countdown."
OVERVIEW = "Six Marvel universes, 327 curated entries and 37 route definitions. Animated multiverse navigation, personalized watch paths and your own Avengers countdown."


def main() -> None:
    manifest_path, version, zip_url, zip_path, changelog = sys.argv[1:6]
    path = pathlib.Path(manifest_path)
    manifest = json.loads(path.read_text()) if path.exists() else []

    plugin = next((p for p in manifest if p["guid"] == GUID), None)
    if plugin is None:
        plugin = {
            "guid": GUID,
            "name": "Doomsday: Marvel Edition",
            "owner": "Hammad-0824",
            "category": "General",
            "versions": [],
        }
        manifest.append(plugin)

    plugin.update(description=DESCRIPTION, overview=OVERVIEW, imageUrl=IMAGE_URL)

    plugin["versions"] = [v for v in plugin["versions"] if v["version"] != version]
    plugin["versions"].insert(0, {
        "version": version,
        "changelog": changelog,
        "targetAbi": TARGET_ABI,
        "sourceUrl": zip_url,
        "checksum": hashlib.md5(pathlib.Path(zip_path).read_bytes()).hexdigest(),
        "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
    })

    path.write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"manifest now lists {len(plugin['versions'])} version(s); newest {version}")


if __name__ == "__main__":
    main()

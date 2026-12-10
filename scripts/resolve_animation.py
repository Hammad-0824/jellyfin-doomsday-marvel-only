import csv
import json
import os
import time
from pathlib import Path
from urllib.request import Request, urlopen
from urllib.error import HTTPError, URLError
from urllib.parse import urlencode

ROOT = Path(__file__).resolve().parents[1]
DATA = ROOT / "catalogue"
CACHE = DATA / "cache"
SOURCE = DATA / "marvel-animation.csv"
OUTPUT = DATA / "resolved-animation.json"

CACHE.mkdir(parents=True, exist_ok=True)

TOKEN = os.environ.get("TMDB_TOKEN", "").strip()

if not TOKEN:
    raise SystemExit("TMDB_TOKEN is missing.")

BASE = "https://api.themoviedb.org/3"


def tmdb(endpoint, **params):
    query = urlencode(params)
    url = f"{BASE}/{endpoint}"

    if query:
        url += f"?{query}"

    cache_name = endpoint.replace("/", "_")

    if query:
        cache_name += "_" + query.replace("&", "_").replace("=", "-")

    cache_file = CACHE / f"{cache_name}.json"

    if cache_file.exists():
        try:
            return json.loads(cache_file.read_text(encoding="utf-8"))
        except (ValueError, OSError):
            pass

    request = Request(
        url,
        headers={
            "Authorization": f"Bearer {TOKEN}",
            "Accept": "application/json",
        },
    )

    for attempt in range(5):
        try:
            with urlopen(request, timeout=40) as response:
                data = json.load(response)

            cache_file.write_text(
                json.dumps(data, ensure_ascii=False, indent=2),
                encoding="utf-8",
            )

            time.sleep(0.25)
            return data

        except HTTPError as error:
            if error.code in (401, 403):
                raise SystemExit(
                    f"TMDB authentication failed: HTTP {error.code}"
                )

            if error.code == 404:
                return None

            if error.code == 429:
                delay = error.headers.get("Retry-After", "10")
                time.sleep(int(delay) if delay.isdigit() else 10)

            elif error.code >= 500:
                time.sleep(2 ** attempt)

            else:
                raise

        except (URLError, TimeoutError):
            print(f"  Connection retry {attempt + 1}/5")
            time.sleep(2 ** attempt)

    raise RuntimeError(f"Request failed: {endpoint}")


with SOURCE.open(encoding="utf-8-sig", newline="") as file:
    rows = list(csv.DictReader(file))

resolved = []
unresolved = []

for index, row in enumerate(rows, start=1):
    imdb = row["Const"].strip()
    title = row["Title"].strip()

    print(f"[{index}/{len(rows)}] {title} ({row['Year']})")

    try:
        result = tmdb(
            f"find/{imdb}",
            external_source="imdb_id",
        ) or {}

        matches = [
            ("movie", item)
            for item in result.get("movie_results", [])
        ] + [
            ("tv", item)
            for item in result.get("tv_results", [])
        ]

        if len(matches) != 1:
            unresolved.append({
                "source": row,
                "reason": (
                    "No TMDB match" if not matches
                    else "Multiple TMDB matches"
                ),
                "matches": matches,
            })
            print("  REVIEW REQUIRED")
            continue

        kind, match = matches[0]
        tmdb_id = match["id"]

        details = tmdb(
            f"{kind}/{tmdb_id}",
            append_to_response="credits,external_ids",
            language="en-US",
        )

        if not details:
            unresolved.append({
                "source": row,
                "reason": "Metadata unavailable",
            })
            continue

        resolved.append({
            "imdb": imdb,
            "source_title": title,
            "source_year": row["Year"],
            "source_type": row["Title Type"],
            "source_release_date": row["Release Date"],
            "source_genres": row["Genres"],
            "tmdb": tmdb_id,
            "type": kind,
            "details": details,
        })

        print(f"  OK: {kind}/{tmdb_id}")

    except Exception as error:
        unresolved.append({
            "source": row,
            "reason": str(error),
        })
        print(f"  ERROR: {error}")

report = {
    "source_count": len(rows),
    "resolved_count": len(resolved),
    "unresolved_count": len(unresolved),
    "resolved": resolved,
    "unresolved": unresolved,
}

OUTPUT.write_text(
    json.dumps(report, ensure_ascii=False, indent=2),
    encoding="utf-8",
)

print("\n" + "=" * 50)
print(f"Source titles: {len(rows)}")
print(f"Resolved:      {len(resolved)}")
print(f"Unresolved:    {len(unresolved)}")
print(f"Report:        {OUTPUT}")

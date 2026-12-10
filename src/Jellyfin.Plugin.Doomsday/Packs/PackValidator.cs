namespace Jellyfin.Plugin.Doomsday.Packs;

/// <summary>Checks the rules JSON Schema can't express: unique keys and routes that only use known keys.</summary>
public static class PackValidator
{
    /// <summary>Returns every problem found; empty means the pack is valid.</summary>
    /// <param name="pack">The pack to check.</param>
    /// <returns>Human-readable errors.</returns>
    public static IReadOnlyList<string> Validate(PathPack pack)
    {
        ArgumentNullException.ThrowIfNull(pack);
        var errors = new List<string>();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        var collectionIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var collection in pack.Collections ?? [])
        {
            if (string.IsNullOrWhiteSpace(collection.Id)
                || !System.Text.RegularExpressions.Regex.IsMatch(
                    collection.Id, "^[a-z0-9-]+$"))
            {
                errors.Add($"invalid collection id '{collection.Id}'");
            }

            if (!collectionIds.Add(collection.Id))
            {
                errors.Add($"duplicate collection id '{collection.Id}'");
            }

            if (string.IsNullOrWhiteSpace(collection.Name))
            {
                errors.Add($"collection '{collection.Id}' has no name");
            }
        }

        foreach (var node in pack.Nodes)
        {
            var memberships = new HashSet<string>(StringComparer.Ordinal);

            foreach (var collectionId in node.Collections ?? [])
            {
                if (!collectionIds.Contains(collectionId))
                {
                    errors.Add($"node '{node.Key}' references unknown collection '{collectionId}'");
                }

                if (!memberships.Add(collectionId))
                {
                    errors.Add($"node '{node.Key}' lists collection '{collectionId}' twice");
                }
            }
        }

        foreach (var node in pack.Nodes)
        {
            if (!keys.Add(node.Key))
            {
                errors.Add($"duplicate node key '{node.Key}'");
            }

            if (node.Tmdb <= 0)
            {
                errors.Add($"node '{node.Key}' has no TMDB id");
            }

            if (node.Seasons is not null && node.Type != NodeType.Tv)
            {
                errors.Add($"node '{node.Key}' lists seasons but is not tv");
            }
        }

        // Episode ranges must refer to exactly one television season.
        foreach (var node in pack.Nodes)
        {
            if (node.EpisodeRange is not { } range)
            {
                continue;
            }

            if (node.Type != NodeType.Tv || node.Seasons?.Count != 1)
            {
                errors.Add($"node '{node.Key}' has an episode range without exactly one tv season");
            }

            if (range.Start < 1 || range.End < range.Start)
            {
                errors.Add($"node '{node.Key}' has an invalid episode range");
            }
        }

        // Repeated titles must cover distinct seasons or non-overlapping ranges.
        foreach (var dup in pack.Nodes.GroupBy(n => (n.Type, n.Tmdb)).Where(g => g.Count() > 1))
        {
            var nodes = dup.ToList();

            for (var i = 0; i < nodes.Count; i++)
            {
                for (var j = i + 1; j < nodes.Count; j++)
                {
                    var a = nodes[i];
                    var b = nodes[j];

                    if (a.Type != NodeType.Tv
                        || a.Seasons is null
                        || b.Seasons is null
                        || a.Seasons.Count == 0
                        || b.Seasons.Count == 0)
                    {
                        errors.Add($"TMDB {a.Type} {a.Tmdb} appears more than once without distinct seasons");
                        continue;
                    }

                    if (!a.Seasons.Intersect(b.Seasons).Any())
                    {
                        continue;
                    }

                    if (a.EpisodeRange is { } ar
                        && b.EpisodeRange is { } br
                        && a.Seasons.Count == 1
                        && b.Seasons.Count == 1
                        && (ar.End < br.Start || br.End < ar.Start))
                    {
                        continue;
                    }

                    errors.Add($"nodes '{a.Key}' and '{b.Key}' have overlapping episode coverage");
                }
            }
        }

        // A character debuts once; listing them twice means one entry is wrong.
        var debuts = pack.Nodes.SelectMany(n => (n.Introduces ?? []).Select(c => (c, where: n.Key)))
            .Concat((pack.Finale?.Introduces ?? []).Select(c => (c, where: "finale")));
        foreach (var dup in debuts.GroupBy(d => d.c.Name.Trim(), StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            errors.Add($"character '{dup.Key}' is introduced more than once ({string.Join(", ", dup.Select(d => d.where))})");
        }

        foreach (var (c, where) in debuts)
        {
            if (string.IsNullOrWhiteSpace(c.Name) || string.IsNullOrWhiteSpace(c.Actor))
            {
                errors.Add($"node '{where}' has a character without a name or actor");
            }
        }

        // Curated artwork is a bare TMDB file name; anything else would make the art endpoint a proxy.
        var images = debuts.Select(d => (file: d.c.Image, d.where))
            .Concat(pack.Nodes.Select(n => (file: n.Poster, where: n.Key)))
            .Append((file: pack.Finale?.Backdrop, where: "finale"));
        foreach (var (file, where) in images)
        {
            if (file is not null && !TmdbImageFile.IsValid(file))
            {
                errors.Add($"node '{where}' has an invalid TMDB image '{file}' (expected a file name like abc123.jpg)");
            }
        }

        if (pack.Routes.Count == 0)
        {
            errors.Add("pack has no routes");
        }

        foreach (var (routeId, route) in pack.Routes)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var key in route.Keys)
            {
                if (!keys.Contains(key))
                {
                    errors.Add($"route '{routeId}' uses unknown key '{key}'");
                }

                if (!seen.Add(key))
                {
                    errors.Add($"route '{routeId}' lists '{key}' twice");
                }
            }
        }

        return errors;
    }
}

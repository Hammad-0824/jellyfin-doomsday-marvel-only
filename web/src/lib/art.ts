// Artwork URLs. Everything comes from the user's own Jellyfin library (TMDB metadata), so the
// repo ships no studio art. Jellyfin's image endpoints need no auth, so plain <img> works.
import { serverBase, posterUrl } from './api';
import type { Character, NodeState } from './types';

export const backdropUrl = (itemId: string, width = 1920) =>
  `${serverBase}/Items/${itemId}/Images/Backdrop/0?fillWidth=${width}&quality=82`;

export const logoUrl = (itemId: string, width = 800) => `${serverBase}/Items/${itemId}/Images/Logo?fillWidth=${width}&quality=90`;

/** Poster for a title that isn't in the library, cached by the plugin (from TMDB via Jellyfin). */
export const lockedPosterUrl = (type: 'movie' | 'tv', tmdb: number) => `${serverBase}/Doomsday/api/art/poster/${type}/${tmdb}?v=2`;

export const curatedPosterUrl = (file: string) =>
  `${serverBase}/Doomsday/api/art/curated-poster/${encodeURIComponent(file)}`;

/** Default poster when no curated image is available. */
export function fallbackPosterUrl(node: NodeState, width = 240): string {
  return node.ItemId && node.Status !== 'missing'
    ? posterUrl(node.ItemId, width)
    : lockedPosterUrl(node.Type, node.Tmdb);
}

/** Prefer the correct curated season or title poster. */
export function nodePosterUrl(node: NodeState, width = 240): string {
  return node.Poster
    ? curatedPosterUrl(node.Poster)
    : fallbackPosterUrl(node, width);
}

/** Fall back to the library or provider if curated artwork fails. */
export function recoverPoster(event: Event, node: NodeState, width = 240): void {
  const image = event.currentTarget;
  const fallback = fallbackPosterUrl(node, width);

  if (image instanceof HTMLImageElement) {
    if (image.getAttribute('src') !== fallback) {
      image.src = fallback;
    }
  } else if (image instanceof SVGImageElement) {
    if (image.getAttribute('href') !== fallback) {
      image.setAttribute('href', fallback);
    }
  }
}

export const personUrl = (personId: string, width = 160) =>
  `${serverBase}/Items/${personId}/Images/Primary?fillWidth=${width}&quality=85`;

/** Artwork a pack curates from TMDB (e.g. the finale's backdrop), cached by the plugin. */
export const curatedArtUrl = (file: string) => `${serverBase}/Doomsday/api/art/tmdb/${file}`;

/**
 * Portrait: the pack's curated image (a character in costume) when it has one, else the library's
 * photo of the actor, else the plugin's cached TMDB headshot.
 */
export const characterPhotoUrl = (c: Character, width = 160) =>
  c.Image
    ? curatedArtUrl(c.Image)
    : c.PersonId
      ? personUrl(c.PersonId, width)
      : `${serverBase}/Doomsday/api/art/person/${c.ActorSlug}`;

export interface Debut {
  character: Character;
  node: NodeState;
}

/** Debuts in the given titles, in route order then billing order. */
export const debutsIn = (nodes: NodeState[]): Debut[] =>
  nodes.flatMap((node) => (node.Introduces ?? []).map((character) => ({ character, node })));

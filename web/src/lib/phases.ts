
// Each group (phase) on the map gets its own realm colour.
const PALETTE = ['#6fb4ff', '#b48cff', '#ffcf5a', '#3fe0d0', '#ff7a8a', '#42e39b', '#ff9f4a'];

export function realmColors(groups: (string | undefined)[]): Map<string, string> {
  const map = new Map<string, string>();
  let paletteIndex = 0;

  for (const g of groups) {
    if (!g || map.has(g)) continue;

    if (g === 'Marvel Legacy') {
      map.set(g, '#e2a65c');
    } else {
      map.set(g, PALETTE[paletteIndex % PALETTE.length]);
      paletteIndex++;
    }
  }
  return map;
}

export function releaseTarget(date: string): number {
  if (date === '2026-12-18') {
    return new Date('2026-12-18T13:45:00+05:30').getTime();
  }

  return new Date(date + 'T00:00:00').getTime();
}

export function daysUntil(date: string, now = Date.now()): number {
  const ms = releaseTarget(date) - now;
  return Math.max(0, Math.floor(ms / 86_400_000));
}

export function formatDate(date: string): string {
  return new Date(date + 'T00:00:00').toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' });
}

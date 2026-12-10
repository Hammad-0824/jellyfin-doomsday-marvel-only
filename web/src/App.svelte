<script lang="ts">
  import { onMount } from 'svelte';
  import { api, HttpError } from './lib/api';
  import { restoreSession, saveSession, signOut } from './lib/auth';
  import Login from './lib/Login.svelte';
  import NodeCard from './lib/NodeCard.svelte';
  import PathMap from './lib/PathMap.svelte';
  import PlaylistButton from './lib/PlaylistButton.svelte';
  import Hero from './lib/Hero.svelte';
  import Ticker from './lib/Ticker.svelte';
  import Chapter from './lib/Chapter.svelte';
  import Finale from './lib/Finale.svelte';
import Milestone from './lib/Milestone.svelte';
  import type { NodeState, PackSummary, PathState, Session } from './lib/types';

  let { embedded = false }: { embedded?: boolean } = $props();

  const ROUTE_KEY = 'doomsday_route';
const PACK_KEY = 'doomsday_pack';
  const LEGACY_KEY = 'doomsday_legacy';

  let session = $state<Session | null>(null);
  let phase = $state<'loading' | 'login' | 'ready' | 'error'>('loading');
  let error = $state<string | null>(null);
  let packs = $state<PackSummary[]>([]);
  let packId = $state(readPack());
  let routeId = $state(readRoute());
  let includeLegacy = $state(readLegacy());
  let path = $state<PathState | null>(null);
  let selected = $state<NodeState | null>(null);

  const pack = $derived(packs.find((p) => p.Id === packId) ?? packs[0]);
  const visibleRoutes = $derived.by(() => {
    if (!pack) return [];
    if (pack.Id !== 'mcu') return pack.Routes;

    return pack.Routes
      .filter((r) => !r.Id.endsWith('-legacy'))
      .map((r) => {
        const extended = pack.Routes.find(
          (x) => x.Id === `${r.Id}-legacy`
        );

        return includeLegacy && extended
          ? { ...extended, Name: r.Name }
          : r;
      });
  });

  const nextUp = $derived(path?.Nodes.find((n) => n.Key === path?.NextUpKey));
  // Contiguous runs of the same group (phase) become chapters, in route order.
  const chapters = $derived.by(() => {
    const out: { key: string; title: string; nodes: NodeState[]; offset: number }[] = [];
    path?.Nodes.forEach((node, i) => {
      const title = node.Group ?? 'The saga';
      const last = out[out.length - 1];
      if (last && last.title === title) last.nodes.push(node);
      else out.push({ key: `${title}-${i}`, title, nodes: [node], offset: i });
    });
    return out;
  });

  // A character is "met" once you've watched the title they debut in.
  const heroes = $derived.by(() => {
    const all = (path?.Nodes ?? []).flatMap((n) => (n.Introduces ?? []).map(() => n.Status));
    return { met: all.filter((st) => st === 'watched').length, total: all.length };
  });
  function readLegacy(): boolean {
    try {
      return localStorage.getItem(LEGACY_KEY) === 'true';
    } catch {
      return false;
    }
  }

  function resolveRoute(p: PackSummary, id: string): string {
    if (p.Id !== 'mcu') return id;

    const base = id.replace(/-legacy$/, '');
    const extended = `${base}-legacy`;

    if (includeLegacy &&
        p.Routes.some((r) => r.Id === extended)) {
      return extended;
    }

    return base;
  }

  async function toggleLegacy(enabled: boolean) {
    if (includeLegacy === enabled || packId !== 'mcu') return;

    includeLegacy = enabled;

    try {
      localStorage.setItem(LEGACY_KEY, String(enabled));
    } catch {
      /* ignore */
    }

    if (pack) {
      await pickRoute(resolveRoute(pack, routeId));
    }
  }

function readPack(): string {
  try {
    return localStorage.getItem(PACK_KEY) ?? 'mcu';
  } catch {
    return 'mcu';
  }
}

async function pickPack(id: string) {
  if (id === packId) return;

  const p = packs.find((x) => x.Id === id);
  if (!p || !p.Routes.length) return;

  phase = 'loading';
  selected = null;
  path = null;
  packId = id;

  routeId =
    p.Routes.find((r) => r.Id === 'release')?.Id
    ?? p.Routes[0].Id;

  routeId = resolveRoute(p, routeId);

  try {
    localStorage.setItem(PACK_KEY, packId);
    localStorage.setItem(ROUTE_KEY, routeId);
  } catch {
    /* ignore */
  }

  await loadRoute();

  if (path) phase = 'ready';
}
  function readRoute(): string {
    try {
      return localStorage.getItem(ROUTE_KEY) ?? 'release';
    } catch {
      return 'release';
    }
  }

  onMount(async () => {
    try {
      session = await restoreSession();
      if (!session) {
        phase = 'login';
        return;
      }
      await loadPacks();
    } catch (e) {
      fail(e);
    }
  });

  async function onSignedIn(s: Session) {
    saveSession(s);
    session = s;
    await loadPacks();
  }

  async function loadPacks() {
    phase = 'loading';
    packs = await api.packs(session!.token);
    if (!packs.length) throw new Error('No path packs are installed.');
    if (!packs.some((p) => p.Id === packId)) packId = packs[0].Id;
    const p = packs.find((x) => x.Id === packId)!;
    if (!p.Routes.some((r) => r.Id === routeId)) routeId = p.Routes[0].Id;
    routeId = resolveRoute(p, routeId);
    await loadRoute();
    if (path) phase = 'ready';
  }

  async function loadRoute() {
    try {
      path = await api.route(session!.token, packId, routeId);
      error = null;
    } catch (e) {
      fail(e);
    }
  }

  async function pickRoute(id: string) {
    if (id === routeId && path) return;

    phase = 'loading';
    path = null;
    routeId = id;
    selected = null;
    try {
      localStorage.setItem(ROUTE_KEY, id);
    } catch {
      /* ignore */
    }
    await loadRoute();
    if (path) phase = 'ready';
  }

  function fail(e: unknown) {
    if (e instanceof HttpError && e.status === 401) {
      signOut();
      session = null;
      phase = 'login';
      return;
    }
    error = e instanceof Error ? e.message : String(e);
    phase = 'error';
  }

  function doSignOut() {
    signOut();
    session = null;
    path = null;
    phase = 'login';
  }
</script>

<div class="app" class:embedded>
  {#if phase === 'login'}
    <Login onsignedin={onSignedIn} />
  {:else if phase === 'error'}
    <section class="message">
      <p class="eyebrow">Doomsday</p>
      <h1>Something went wrong</h1>
      <p>{error}</p>
      <button class="btn" onclick={() => location.reload()}>Try again</button>
    </section>
  {:else if phase === 'loading' || !path || !pack}
    <section class="message" aria-busy="true">
      <p class="loading">Loading your path</p>
    </section>
  {:else}
    {#if !embedded}
      <nav class="brandbar">
        <span class="brand">Doomsday</span>
        {#if session?.userName}
          <button class="who" onclick={doSignOut} title="Sign out">{session.userName}</button>
        {/if}
      </nav>
    {/if}
{#if packs.length > 1}
  <div class="franchise-selector" role="group" aria-label="Franchise">
    {#each packs as p (p.Id)}
      <button
        class:active={p.Id === packId}
        aria-pressed={p.Id === packId}
        onclick={() => pickPack(p.Id)}
      >
        {p.Name}
      </button>
    {/each}
  </div>
{/if}
    <Hero packName={pack.Name} {path} {nextUp} {heroes} onopen={(n) => (selected = n)} />

    <div class="page">
      {#if path.Finale}
        <Ticker finale={path.Finale} />
      {/if}

      {#if packId === 'mcu' && pack.Routes.some((r) => r.Id === 'release-legacy')}
        <div class="legacy-option">
          <div class="legacy-copy">
            <span class="legacy-title">Include Legacy Marvel Movies</span>
            <span class="legacy-description">
              Add 10 classic Marvel movies before the MCU.
            </span>
          </div>

          <button
            type="button"
            class="legacy-switch"
            class:enabled={includeLegacy}
            role="switch"
            aria-checked={includeLegacy}
            aria-label="Include Legacy Marvel Movies"
            onclick={() => toggleLegacy(!includeLegacy)}
          >
            <span></span>
          </button>
        </div>
      {/if}

      <div class="controls">
        <div class="routes" role="tablist" aria-label="Routes">
          {#each visibleRoutes as r (r.Id)}
            <button role="tab" class:active={r.Id === routeId} aria-selected={r.Id === routeId} onclick={() => pickRoute(r.Id)}>
              <span class="r-name">{r.Name}</span>
              <span class="r-count">{r.Count}</span>
            </button>
          {/each}
        </div>
        <PlaylistButton token={session!.token} {packId} {routeId} owned={path.Progress.Owned} />
      </div>


<section class="board" aria-label="Map">
  {#each chapters as ch, ci (ch.key)}
    {#if packId === 'spiderman' &&
         ch.nodes.length === 1 &&
         ch.nodes[0].Key === 'no-way-home'}

      <Milestone
        node={ch.nodes[0]}
        onselect={(n) => (selected = n)}
      />

    {:else}

      <Chapter
        index={ch.title === 'Marvel Legacy' ? -1 : chapters.slice(0, ci).filter(c => c.title !== 'Marvel Legacy' && !(packId === 'spiderman' && c.nodes.length === 1 && c.nodes[0].Key === 'no-way-home')).length}
        title={ch.title}
        nodes={ch.nodes}
        onselect={(n) => (selected = n)}
      />

      <PathMap
        nodes={ch.nodes}
        offset={ch.offset}
        nextUpKey={path.NextUpKey}
        selectedKey={selected?.Key}
        continues={ci < chapters.length - 1 || !!path.Finale}
        onselect={(n) => (selected = n)}
      />

    {/if}
  {/each}

  {#if path.Finale}
    <Finale
      finale={path.Finale}
      characters={path.FinaleIntroduces ?? []}
    />
  {/if}
</section>

    </div>

    {#if selected}
      <NodeCard node={selected} onclose={() => (selected = null)} />
    {/if}
  {/if}
</div>

<style>
  .app {
    position: relative;
    min-height: 100vh;
    isolation: isolate;
    background: var(--ink);
  }
  .app.embedded {
    min-height: 0;
    border-radius: 8px;
    overflow: hidden;
  }
  .brandbar {
    position: absolute;
    z-index: 3;
    top: 0;
    left: 0;
    right: 0;
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: max(16px, env(safe-area-inset-top)) max(20px, 4vw) 0;
  }
  .brand {
    font-family: var(--display);
    font-weight: 800;
    font-size: 22px;
    letter-spacing: 0.32em;
    text-transform: uppercase;
  }
  .who {
    border: 1px solid var(--line-strong);
    background: rgba(10, 10, 11, 0.5);
    border-radius: 4px;
    padding: 6px 12px;
    color: var(--muted);
    cursor: pointer;
    font-size: 13px;
    backdrop-filter: blur(6px);
  }
  .page {
    max-width: 1180px;
    margin: 0 auto;
    padding: 26px max(18px, env(safe-area-inset-right)) 72px max(18px, env(safe-area-inset-left));
    display: grid;
    /* minmax(0, …) so no child's minimum width can stretch the page past the screen */
    grid-template-columns: minmax(0, 1fr);
    gap: 26px;
  }
  .controls {
    container: controls / inline-size;
    display: flex;
    align-items: flex-end;
    justify-content: space-between;
    gap: 14px 24px;
    flex-wrap: wrap;
    border-bottom: 1px solid var(--line);
  }
  .routes {
    display: flex;
    gap: 26px;
    max-width: 100%;
    overflow-x: auto;
    scrollbar-width: none;
  }
  .routes button {
    flex: none;
    display: inline-flex;
    align-items: baseline;
    gap: 8px;
    padding: 0 0 12px;
    border: 0;
    border-bottom: 3px solid transparent;
    margin-bottom: -1px;
    background: none;
    color: var(--dim);
    cursor: pointer;
    transition: color 0.15s ease, border-color 0.15s ease;
  }
  .routes button:hover {
    color: var(--muted);
  }
  .routes button.active {
    color: var(--fg);
    border-bottom-color: var(--red);
  }
  .r-name {
    font-family: var(--display);
    font-weight: 800;
    font-size: 22px;
    letter-spacing: 0.06em;
    text-transform: uppercase;
  }
  .r-count {
    font-size: 12px;
    font-weight: 650;
    font-variant-numeric: tabular-nums;
  }
  .controls :global(.playlist) {
    padding-bottom: 12px;
  }
  /* Narrow: the three routes share the full width instead of scrolling sideways. */
  @container controls (max-width: 680px) {
    .routes {
      width: 100%;
      gap: 10px;
    }
    .routes button {
      flex: 1 1 0;
      min-width: 0;
      justify-content: center;
    }
    .r-name {
      font-size: 16px;
      line-height: 1.05;
      text-align: center;
      white-space: normal;
      text-wrap: balance;
    }
    .r-count {
      display: none;
    }
  }
  .board {
    position: relative;
    display: grid;
    grid-template-columns: minmax(0, 1fr);
  }
  .message {
    display: grid;
    justify-items: center;
    gap: 10px;
    max-width: 420px;
    margin: 0 auto;
    padding: 22vh 18px;
    text-align: center;
    color: var(--muted);
  }
  .message h1 {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    text-transform: uppercase;
    color: var(--fg);
  }
  .loading {
    font-family: var(--display);
    font-weight: 800;
    font-size: 20px;
    letter-spacing: 0.24em;
    text-transform: uppercase;
    animation: breathe 1.4s ease-in-out infinite;
  }
  @keyframes breathe {
    50% {
      opacity: 0.35;
    }
  }
.franchise-selector {
  position: relative;
  z-index: 4;
  display: flex;
  justify-content: center;
  flex-wrap: wrap;
  gap: 26px;
  padding: 60px 18px 0;
  background: var(--ink);
  border-bottom: 1px solid var(--line);
}

.embedded .franchise-selector {
  padding-top: 18px;
}

.franchise-selector button {
  font-family: var(--display);
  font-weight: 800;
  font-size: 22px;
  letter-spacing: 0.06em;
  text-transform: uppercase;
  padding: 0 0 12px;
  border: 0;
  border-bottom: 3px solid transparent;
  background: none;
  color: var(--dim);
  cursor: pointer;
  transition: color 0.15s ease,
              border-color 0.15s ease;
}

.franchise-selector button:hover {
  color: var(--muted);
}

.franchise-selector button.active {
  color: var(--fg);
  border-bottom-color: var(--red);
}

@media (max-width: 600px) {
  .franchise-selector {
    gap: 16px;
  }

  .franchise-selector button {
    font-size: 16px;
  }
}
  .legacy-option {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 16px;
    padding: 14px 18px;
    border: 1px solid var(--line);
    border-radius: 8px;
    background: rgba(255, 255, 255, 0.025);
  }

  .legacy-copy {
    display: grid;
    gap: 4px;
  }

  .legacy-title {
    color: var(--fg);
    font-weight: 700;
    font-size: 15px;
  }

  .legacy-description {
    color: var(--muted);
    font-size: 12px;
    line-height: 1.4;
  }

  .legacy-switch {
    position: relative;
    flex: 0 0 46px;
    width: 46px;
    height: 26px;
    padding: 0;
    border: 1px solid var(--line-strong);
    border-radius: 999px;
    background: #414148;
    cursor: pointer;
    transition: background 0.2s ease;
  }

  .legacy-switch span {
    position: absolute;
    top: 3px;
    left: 3px;
    width: 18px;
    height: 18px;
    border-radius: 50%;
    background: #fff;
    transition: transform 0.2s ease;
  }

  .legacy-switch.enabled {
    background: var(--red);
  }

  .legacy-switch.enabled span {
    transform: translateX(20px);
  }

  .legacy-switch:focus-visible {
    outline: 2px solid var(--fg);
    outline-offset: 4px;
  }
</style>

<script lang="ts">
  import { onMount } from 'svelte';
  import { api, HttpError, jellyfinHomeUrl } from './lib/api';
  import type { PreferenceSettings } from './lib/api';
  import { PreferenceSync } from './lib/preferenceSync';

  import { restoreSession, saveSession, signOut } from './lib/auth';
  import Login from './lib/Login.svelte';
  import NodeCard from './lib/NodeCard.svelte';
  import PathMap from './lib/PathMap.svelte';
  import PlaylistButton from './lib/PlaylistButton.svelte';
  import Hero from './lib/Hero.svelte';
  import PathCustomizer from './lib/PathCustomizer.svelte';
  import {
    readCollections,
    saveCollections,
    type CollectionPreferences
  } from './lib/preferences';
  import { effectiveExclusions } from './lib/collections';
  import BackToTop from './lib/BackToTop.svelte';
  import { readExclusions, saveExclusions, readCountdown, saveCountdown } from './lib/preferences';
  import Ticker from './lib/Ticker.svelte';
  import Chapter from './lib/Chapter.svelte';
  import Finale from './lib/Finale.svelte';
import Milestone from './lib/Milestone.svelte';
  import type { NodeState, PackSummary, PathState, Session } from './lib/types';

  let { embedded = false }: { embedded?: boolean } = $props();

  const ROUTE_KEY = 'doomsday_route';
const PACK_KEY = 'doomsday_pack';
  const LEGACY_KEY = 'doomsday_legacy';
  const OPTIONAL_UNIVERSES: Record<string, string> = {
    'fantastic-four': 'doomsday_enable_f4',
    'ssu': 'doomsday_enable_ssu',
    'animation': 'doomsday_enable_animation'
  };

  let session = $state<Session | null>(null);
  let phase = $state<'loading' | 'login' | 'ready' | 'error'>('loading');
  let error = $state<string | null>(null);
  let packs = $state<PackSummary[]>([]);
  let packId = $state(readPack());
  let routeId = $state(readRoute());
  let includeLegacy = $state(readLegacy());
  let enabledUniverses = $state<Record<string, boolean>>(
    Object.fromEntries(
      Object.entries(OPTIONAL_UNIVERSES).map(
        ([id, key]) => [id, readPreference(key)]
      )
    )
  );
  let showUniverseSettings = $state(false);
  let path = $state<PathState | null>(null);
  let fullPath = $state<PathState | null>(null);
  let excludedKeys = $state<string[]>([]);
  let collectionPreferences = $state<CollectionPreferences>({});
  let activeExcludedKeys = $state<string[]>([]);
  const collectionCache = new Map<string, CollectionPreferences>();
  let showPathCustomizer = $state(false);
  let customCountdown = $state<string | null>(null);


  let preferenceSync: PreferenceSync | null = null;
  let syncStatus = $state<'syncing' | 'synced' | 'offline'>('syncing');
  let refreshingPreferences = false;
  let preferenceGeneration = 0;

  function applyServerPreferences(settings: PreferenceSettings) {
    const userId = session?.userId;
    if (!userId) return;

    const before = JSON.stringify([
      packId, routeId, includeLegacy,
      enabledUniverses,
      excludedKeys, collectionPreferences
    ]);

    customCountdown =
      typeof settings.countdown === 'string'
      && Number.isFinite(Date.parse(settings.countdown))
        ? settings.countdown : null;

    saveCountdown(userId, customCountdown);

    includeLegacy = settings.includeLegacy === true;

    enabledUniverses = Object.fromEntries(
      Object.keys(OPTIONAL_UNIVERSES).map(id => [
        id, settings[`universe:${id}`] === true
      ])
    );

    if (typeof settings.selectedPack === 'string') {
      packId = settings.selectedPack;
    }

    if (typeof settings.selectedRoute === 'string') {
      routeId = settings.selectedRoute;
    }

    preferenceCache.clear();
    collectionCache.clear();

    for (const id of PACK_ORDER) {
      const excluded = settings[`excluded:${id}`];
      const collections = settings[`collections:${id}`];

      const keys = Array.isArray(excluded)
        ? excluded.filter(key => typeof key === 'string')
        : [];

      const preferences: CollectionPreferences =
        collections && typeof collections === 'object'
        && !Array.isArray(collections)
          ? collections : {};

      const cacheKey = `${userId}:${id}`;

      preferenceCache.set(cacheKey, keys);
      collectionCache.set(cacheKey, preferences);

      saveExclusions(userId, id, keys);
      saveCollections(userId, id, preferences);
    }

    try {
      localStorage.setItem(PACK_KEY, packId);
      localStorage.setItem(ROUTE_KEY, routeId);
      localStorage.setItem(LEGACY_KEY, String(includeLegacy));

      for (const [id, key] of Object.entries(OPTIONAL_UNIVERSES)) {
        localStorage.setItem(key, String(enabledUniverses[id]));
      }
    } catch {
      /* Storage unavailable. */
    }

    const cacheKey = `${userId}:${packId}`;

    const after = JSON.stringify([
      packId, routeId, includeLegacy,
      enabledUniverses,
      preferenceCache.get(cacheKey) ?? [],
      collectionCache.get(cacheKey) ?? {}
    ]);

    return before !== after;
  }

  async function initializePreferenceSync() {
    preferenceSync?.dispose();
    preferenceSync = null;

    if (!session?.userId) return;

    const sync = new PreferenceSync(
      session.token, session.userId
    );

    preferenceSync = sync;
    syncStatus = 'syncing';

    try {
      const result = await sync.initialize();

      if (preferenceSync !== sync) return;

      applyServerPreferences(result.Settings);
      syncStatus = 'synced';
    } catch {
      if (preferenceSync === sync) {
        syncStatus = 'offline';
      }
    }
  }

  async function persistPreferences(settings: PreferenceSettings) {
    preferenceGeneration++;
    const sync = preferenceSync;

    if (!sync) {
      syncStatus = 'offline';
      return;
    }

    syncStatus = 'syncing';

    try {
      await sync.update(settings);

      if (preferenceSync === sync) {
        syncStatus = sync.hasPendingChanges ? 'syncing' : 'synced';
      }
    } catch {
      if (preferenceSync === sync) {
        syncStatus = 'offline';
      }
    }
  }

  async function refreshPreferences() {
    const sync = preferenceSync;

    if (
      !sync ||
      refreshingPreferences ||
      phase !== 'ready' ||
      showPathCustomizer ||
      showUniverseSettings ||
      selected ||
      document.visibilityState === 'hidden'
    ) return;

    refreshingPreferences = true;
    const generation = preferenceGeneration;

    try {
      const result = await sync.refresh();

      if (
        preferenceSync !== sync ||
        generation !== preferenceGeneration ||
        phase !== 'ready' ||
        showPathCustomizer ||
        showUniverseSettings ||
        selected
      ) return;

      if (result) {
        const changed = applyServerPreferences(result.Settings);

        if (changed) {
          await loadPacks();
        }
      }

      syncStatus = sync.hasPendingChanges ? 'syncing' : 'synced';
    } catch {
      if (preferenceSync === sync) {
        syncStatus = 'offline';
      }
    } finally {
      refreshingPreferences = false;
    }
  }

  function updateCountdown(value: string | null) {
    customCountdown = value;

    if (session?.userId) {
      saveCountdown(session.userId, value);
      void persistPreferences({ countdown: value });
    }
  }
  let preferenceCache = new Map<string, string[]>();
  let selected = $state<NodeState | null>(null);

  const PACK_ORDER = [
    'mcu',
    'spiderman',
    'xmen',
    'fantastic-four',
    'ssu',
    'animation'
  ];

  function packRank(id: string): number {
    const rank = PACK_ORDER.indexOf(id);
    return rank === -1 ? PACK_ORDER.length : rank;
  }

  const visiblePacks = $derived(
    packs
      .filter((p) => isPackEnabled(p.Id))
      .sort((a, b) => packRank(a.Id) - packRank(b.Id))
  );

  const optionalPacks = $derived(
    packs
      .filter((p) => Object.hasOwn(OPTIONAL_UNIVERSES, p.Id))
      .sort((a, b) => packRank(a.Id) - packRank(b.Id))
  );

  const pack = $derived(
    visiblePacks.find((p) => p.Id === packId)
      ?? visiblePacks[0]
  );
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
      const title = packId === 'ssu' && routeId === 'release'
        ? "Sony's Spider-Man Universe"
        : (node.Group ?? 'The saga');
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
  function readPreference(key: string): boolean {
    try {
      return localStorage.getItem(key) === 'true';
    } catch {
      return false;
    }
  }

  function isPackEnabled(id: string): boolean {
    return !Object.hasOwn(OPTIONAL_UNIVERSES, id)
      || enabledUniverses[id] === true;
  }

  async function toggleUniverse(id: string) {
    if (!Object.hasOwn(OPTIONAL_UNIVERSES, id)) return;

    const enabled = !isPackEnabled(id);

    enabledUniverses[id] = enabled;

    try {
      localStorage.setItem(
        OPTIONAL_UNIVERSES[id],
        String(enabled)
      );
    } catch {
      /* ignore */
    }

    if (!enabled && packId === id) {
      const fallback = packs.find((p) => p.Id === 'mcu')
        ?? packs.find((p) => isPackEnabled(p.Id));

      if (fallback) await pickPack(fallback.Id);
    }

    void persistPreferences({
      [`universe:${id}`]: enabled,
      selectedPack: packId,
      selectedRoute: routeId
    });
  }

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
  if (!p || !p.Routes.length || !isPackEnabled(id)) return;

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

  void persistPreferences({
    selectedPack: packId,
    selectedRoute: routeId
  });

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
      await initializePreferenceSync();
      await loadPacks();
    } catch (e) {
      fail(e);
    }
  });


  onMount(() => {
    const refresh = () => {
      void refreshPreferences();
    };

    window.addEventListener('focus', refresh);
    window.addEventListener('online', refresh);
    document.addEventListener('visibilitychange', refresh);

    const interval = window.setInterval(refresh, 30000);

    return () => {
      window.removeEventListener('focus', refresh);
      window.removeEventListener('online', refresh);
      document.removeEventListener('visibilitychange', refresh);
      window.clearInterval(interval);

      preferenceSync?.dispose();
      preferenceSync = null;
    };
  });

  async function onSignedIn(s: Session) {
    saveSession(s);
    session = s;
    await initializePreferenceSync();
    await loadPacks();
  }

  async function loadPacks() {
    customCountdown = session?.userId
      ? readCountdown(session.userId)
      : null;
    phase = 'loading';
    packs = await api.packs(session!.token);
    if (!packs.length) throw new Error('No path packs are installed.');
    if (!packs.some((p) =>
      p.Id === packId && isPackEnabled(p.Id)
    )) {
      const fallback = packs.find((p) => p.Id === 'mcu')
        ?? packs.find((p) => isPackEnabled(p.Id));

      if (!fallback) throw new Error('No enabled universes.');

      packId = fallback.Id;
      routeId = fallback.Routes.find((r) => r.Id === 'release')?.Id
        ?? fallback.Routes[0].Id;

      try {
        localStorage.setItem(PACK_KEY, packId);
        localStorage.setItem(ROUTE_KEY, routeId);
      } catch {
        /* ignore */
      }
    }
    const p = packs.find((x) => x.Id === packId)!;
    if (!p.Routes.some((r) => r.Id === routeId)) routeId = p.Routes[0].Id;
    routeId = resolveRoute(p, routeId);
    await loadRoute();
    if (path) phase = 'ready';
  }

  async function loadRoute() {
    try {
      showPathCustomizer = false;

      const userId = session!.userId;
      const cacheKey = `${userId ?? ''}:${packId}`;

      excludedKeys = preferenceCache.get(cacheKey)
        ?? (userId ? readExclusions(userId, packId) : []);

      fullPath = await api.route(
        session!.token, packId, routeId
      );

      collectionPreferences = collectionCache.get(cacheKey)
        ?? (userId ? readCollections(userId, packId) : {});

      const collections =
        packs.find(p => p.Id === packId)?.Collections ?? [];

      const activeExclusions = effectiveExclusions(
        fullPath.Nodes,
        excludedKeys,
        collections,
        collectionPreferences
      );

      activeExcludedKeys = activeExclusions;

      path = activeExclusions.length
        ? await api.route(
            session!.token, packId, routeId, activeExclusions
          )
        : fullPath;

      error = null;
    } catch (e) {
      fail(e);
    }
  }

  async function applyCustomization(
    keys: string[],
    preferences: CollectionPreferences,
    legacy: boolean | undefined
  ) {
    showPathCustomizer = false;
    selected = null;
    phase = 'loading';
    path = null;

    const userId = session!.userId;
    const cacheKey = `${userId ?? ''}:${packId}`;

    preferenceCache.set(cacheKey, [...keys]);
    collectionCache.set(cacheKey, { ...preferences });

    if (userId) {
      saveExclusions(userId, packId, keys);
      saveCollections(userId, packId, preferences);
    }

    if (packId === 'mcu' && pack && legacy !== undefined) {
      includeLegacy = legacy;
      routeId = resolveRoute(pack, routeId);

      try {
        localStorage.setItem(LEGACY_KEY, String(legacy));
        localStorage.setItem(ROUTE_KEY, routeId);
      } catch {
        /* ignore */
      }
    }

    const changes: PreferenceSettings = {
      [`excluded:${packId}`]: [...keys],
      [`collections:${packId}`]: { ...preferences }
    };

    if (packId === 'mcu' && legacy !== undefined) {
      changes.includeLegacy = includeLegacy;
      changes.selectedRoute = routeId;
    }

    void persistPreferences(changes);

    await loadRoute();

    if (path) phase = 'ready';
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
    void persistPreferences({
      selectedPack: packId,
      selectedRoute: routeId
    });

    await loadRoute();
    if (path) phase = 'ready';
  }

  function fail(e: unknown) {
    if (e instanceof HttpError && e.status === 401) {
      preferenceSync?.dispose();
      preferenceSync = null;
      preferenceCache.clear();
      collectionCache.clear();
      signOut();
      session = null;
      phase = 'login';
      return;
    }
    error = e instanceof Error ? e.message : String(e);
    phase = 'error';
  }

  function doSignOut() {
    preferenceSync?.dispose();
    preferenceSync = null;
    preferenceCache.clear();
    collectionCache.clear();
    syncStatus = 'syncing';
    customCountdown = null;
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
    <nav class="brandbar" class:embedded-nav={embedded} aria-label="Doomsday navigation">
        <div class="brand-navigation">
          <a
            class="jellyfin-home"
            href={jellyfinHomeUrl()}
            title="Return to Jellyfin homepage"
            aria-label="Return to Jellyfin homepage"
          >
            <svg
              width="17"
              height="17"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
              stroke-linecap="round"
              stroke-linejoin="round"
              aria-hidden="true"
            >
              <path d="M19 12H5" />
              <path d="m12 19-7-7 7-7" />
            </svg>
            <span>Jellyfin Home</span>
          </a>

          {#if !embedded}
            <span class="brand">Doomsday</span>
          {/if}
        </div>


        <button
          type="button"
          class="sync-indicator"
          class:synced={syncStatus === 'synced'}
          class:offline={syncStatus === 'offline'}
          onclick={() => void refreshPreferences()}
          disabled={syncStatus === 'syncing'}
          title="Refresh synchronized preferences"
          aria-live="polite"
        >
          <span class="sync-dot"></span>
          {syncStatus === 'synced'
            ? 'Synced'
            : syncStatus === 'syncing'
              ? 'Syncing...'
              : 'Sync failed - Retry'}
        </button>

        {#if !embedded && session?.userName}
          <button class="who" onclick={doSignOut} title="Sign out">
            {session.userName}
          </button>
        {/if}
      </nav>
<div class="universe-navigation">
{#if visiblePacks.length > 1 || optionalPacks.length}
  <div class="franchise-selector" role="group" aria-label="Franchise">
    {#each visiblePacks as p (p.Id)}
      <button
        class:active={p.Id === packId}
        aria-pressed={p.Id === packId}
        onclick={() => pickPack(p.Id)}
      >
        {p.Name}
      </button>
    {/each}

    {#if optionalPacks.length}
      <button
        type="button"
        class="universe-settings-button"
        aria-label="Customize Universes"
        aria-expanded={showUniverseSettings}
        title="Customize Universes"
        onclick={() => showUniverseSettings = !showUniverseSettings}
      >
        <svg
          width="22"
          height="22"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          stroke-width="1.8"
          stroke-linecap="round"
          aria-hidden="true"
        >
          <path d="M4 6h16M4 12h16M4 18h16"/>
          <circle cx="8" cy="6" r="2.5" fill="var(--ink)"/>
          <circle cx="16" cy="12" r="2.5" fill="var(--ink)"/>
          <circle cx="10" cy="18" r="2.5" fill="var(--ink)"/>
        </svg>
      </button>
    {/if}
  </div>
{/if}

{#if showUniverseSettings && optionalPacks.length}
  <section class="universe-settings" aria-label="Customize Universes">
    <div class="settings-heading">
      <h2>Customize Universes</h2>
      <button
        type="button"
        class="settings-close"
        aria-label="Close universe settings"
        onclick={() => showUniverseSettings = false}
      >&#215;</button>
    </div>

    <p class="settings-description">
      Choose which additional Marvel universes appear on your watch map.
    </p>

    {#each optionalPacks as p (p.Id)}
      <div class="universe-option">
        <div class="legacy-copy">
          <span class="legacy-title">{p.Name}</span>
          <span class="legacy-description">
            {p.Routes.find((r) => r.Id === 'release')?.Count ?? 0}
            entries · {p.Routes.length} viewing routes
          </span>
        </div>

        <button
          type="button"
          class="legacy-switch"
          class:enabled={isPackEnabled(p.Id)}
          role="switch"
          aria-checked={isPackEnabled(p.Id)}
          aria-label={'Enable ' + p.Name}
          onclick={() => toggleUniverse(p.Id)}
        >
          <span></span>
        </button>
      </div>
    {/each}

    <button
      type="button"
      class="settings-done"
      onclick={() => showUniverseSettings = false}
    >Done</button>
  </section>
{/if}

</div>

    <Hero packName={pack.Name} {path} {nextUp} {heroes} onopen={(n) => (selected = n)} />

    <div class="page">
      {#if path.Finale}
        <Ticker finale={path.Finale} customTarget={customCountdown} />
      {/if}



      <div class="controls">
        <div
          class="routes"
          class:many-routes={visibleRoutes.length > 4}
          role="tablist"
          aria-label="Routes"
        >
          {#each visibleRoutes as r (r.Id)}
            <button role="tab" class:active={r.Id === routeId} aria-selected={r.Id === routeId} onclick={() => pickRoute(r.Id)}>
              <span class="r-name">{r.Name}</span>
              <span class="r-count">{r.Id === routeId ? path.Progress.Total : r.Count}</span>
            </button>
          {/each}
        </div>
        <div class="personalization-actions">
          <button
            class="btn customize-path"
            onclick={() => showPathCustomizer = true}
            disabled={!fullPath}
          >
            <svg viewBox="0 0 24 24" width="18" height="18"
              fill="none" stroke="currentColor"
              stroke-width="1.8" aria-hidden="true">
              <path d="M4 6h16M4 12h16M4 18h16"/>
              <circle cx="8" cy="6" r="2.5" fill="var(--ink)"/>
              <circle cx="16" cy="12" r="2.5" fill="var(--ink)"/>
              <circle cx="10" cy="18" r="2.5" fill="var(--ink)"/>
            </svg>
            Personalize
            {#if fullPath && fullPath.Nodes.length > path.Nodes.length}
              <span class="excluded-count">
                {fullPath.Nodes.length - path.Nodes.length} hidden
              </span>
            {/if}
          </button>

          <PlaylistButton
            token={session!.token}
            {packId}
            {routeId}
            owned={path.Progress.Owned}
            excludedKeys={activeExcludedKeys}
          />
        </div>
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
      customTarget={customCountdown}
    />
  {/if}
</section>

    </div>

    {#if showPathCustomizer && fullPath}
      <PathCustomizer
        nodes={fullPath.Nodes}
        {excludedKeys}
      collections={pack?.Collections ?? []}
      {collectionPreferences}
        legacyEnabled={
          packId === 'mcu' &&
          pack.Routes.some(r => r.Id === 'release-legacy')
            ? includeLegacy
            : undefined
        }
        packName={pack.Name}
        routeName={fullPath.Route.Name}
        releaseDate={path.Finale?.ReleaseDate}
        {customCountdown}
        oncountdownchange={updateCountdown}
        onapply={applyCustomization}
        onclose={() => showPathCustomizer = false}
      />
    {/if}

    {#if selected}
      <NodeCard node={selected} onclose={() => (selected = null)} />
    {/if}
  {/if}
</div>

{#if phase === 'ready' && path}
  <BackToTop />
{/if}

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
    position: relative;
    z-index: 6;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 16px max(20px, 4vw) 12px;
    box-sizing: border-box;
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
  .routes.many-routes {
    width: 100%;
    min-width: 0;
    overflow-x: auto;
    scrollbar-width: thin;
    scroll-snap-type: x proximity;
  }

  .routes.many-routes button {
    flex: 0 0 auto;
    scroll-snap-align: start;
  }

  .routes.many-routes .r-name {
    white-space: nowrap;
  }

  @container controls (max-width: 680px) {
    .routes.many-routes {
      gap: 20px;
      padding-bottom: 4px;
    }

    .routes.many-routes button {
      flex: 0 0 auto;
      min-width: max-content;
      justify-content: flex-start;
    }

    .routes.many-routes .r-name {
      font-size: 17px;
      white-space: nowrap;
      text-align: left;
    }

    .routes.many-routes .r-count {
      display: inline;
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
  .franchise-selector .universe-settings-button {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    padding: 0 8px 12px;
  }

  .universe-settings-button:focus-visible,
  .settings-close:focus-visible,
  .settings-done:focus-visible {
    outline: 2px solid var(--fg);
    outline-offset: 3px;
  }

  .universe-navigation {
    position: relative;
    z-index: 5;
  }

  .universe-settings {
    position: absolute;
    top: calc(100% + 12px);
    left: 50%;
    transform: translateX(-50%);
    z-index: 10;
    box-shadow: 0 18px 60px rgba(0, 0, 0, 0.65);
    max-height: 70vh;
    overflow-y: auto;
    box-sizing: border-box;
    display: grid;
    gap: 18px;
    width: calc(100% - 36px);
    max-width: 620px;
    margin: 0;
    padding: 22px;
    background: var(--ink-3);
    border: 1px solid var(--line-strong);
    border-radius: 10px;
  }

  .settings-heading {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
  }

  .settings-heading h2 {
    margin: 0;
    color: var(--fg);
    font-family: var(--display);
    font-size: 26px;
    font-weight: 800;
    text-transform: uppercase;
  }

  .settings-description {
    margin: 0;
    color: var(--muted);
    font-size: 13px;
    line-height: 1.5;
  }

  .settings-close {
    border: 0;
    background: none;
    color: var(--muted);
    font-size: 28px;
    cursor: pointer;
  }

  .universe-option {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 18px;
    padding: 14px 0;
    border-top: 1px solid var(--line);
  }

  .settings-done {
    justify-self: end;
    padding: 8px 24px;
    border: 1px solid var(--line-strong);
    border-radius: 6px;
    background: var(--ink);
    color: var(--fg);
    font-weight: 700;
    cursor: pointer;
  }

  .settings-done:hover {
    border-color: var(--red);
  }

  @media (max-width: 600px) {
    .universe-settings {
      padding: 16px;
      gap: 14px;
    }

    .settings-heading h2 {
      font-size: 22px;
    }
  }
  .personalization-actions {
    display: flex;
    flex-wrap: wrap;
    align-items: flex-start;
    gap: 12px;
    padding-bottom: 12px;
  }

  .customize-path {
    min-height: 36px;
    padding: 0 14px;
    font-size: 14px;
  }

  .customize-path:hover {
    border-color: var(--red);
  }

  .excluded-count {
    font-family: var(--body);
    font-size: 11px;
    color: var(--amber);
    letter-spacing: 0;
    text-transform: none;
  }

  .personalization-actions :global(.playlist) {
    padding-bottom: 0;
  }

  .brand-navigation {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 16px;
    min-width: 0;
  }

  .jellyfin-home {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 8px;
    min-height: 36px;
    padding: 7px 12px;
    box-sizing: border-box;
    border: 1px solid var(--line-strong);
    border-radius: 5px;
    background: rgba(10, 10, 11, 0.65);
    color: var(--fg);
    font-size: 13px;
    font-weight: 600;
    text-decoration: none;
    white-space: nowrap;
    transition: background 160ms ease, border-color 160ms ease;
  }

  .jellyfin-home:hover {
    background: rgba(229, 72, 77, 0.15);
    border-color: #e5484d;
    color: var(--fg);
  }

  .jellyfin-home:focus-visible {
    outline: 2px solid #e5484d;
    outline-offset: 4px;
  }

  .jellyfin-home svg {
    flex-shrink: 0;
  }

  .brandbar.embedded-nav {
    position: relative;
    padding: 12px 16px;
  }

  @media (max-width: 600px) {
    .brand-navigation {
      gap: 8px;
    }

    .brand-navigation .brand {
      display: none;
    }

    .jellyfin-home {
      min-height: 40px;
      padding: 8px 10px;
      font-size: 12px;
    }
  }

  @media (prefers-reduced-motion: reduce) {
    .jellyfin-home {
      transition: none;
    }
  }


  .sync-indicator {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 6px;
    padding: 7px 10px;
    border: 1px solid var(--line);
    border-radius: 5px;
    background: var(--ink-2);
    color: var(--muted);
    font-size: 11px;
    white-space: nowrap;
    cursor: pointer;
  }

  .sync-indicator:disabled {
    cursor: wait;
  }

  .sync-indicator.synced {
    color: #55c98b;
  }

  .sync-indicator.offline {
    color: #e9b45c;
  }

  .sync-dot {
    width: 7px;
    height: 7px;
    border-radius: 50%;
    background: currentColor;
    flex-shrink: 0;
  }

  @media (max-width: 600px) {
    .sync-indicator {
      padding: 6px 8px;
      font-size: 10px;
    }
  }

</style>

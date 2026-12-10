<script lang="ts">
  import { onMount, tick, untrack } from 'svelte';
  import type { PackSummary } from './types';
  import yggdrasil from './assets/yggdrasil.webp';

  let {
    packs,
    activeId,
    onselect,
    homeUrl,
    syncStatus,
    onsync,
    showSettings,
    settingsAvailable,
    ontoggleSettings
  }: {
    packs: PackSummary[];
    activeId: string;
    onselect: (id: string) => void;
    homeUrl: string;
    syncStatus: 'synced' | 'syncing' | 'offline';
    onsync: () => void;
    showSettings: boolean;
    settingsAvailable: boolean;
    ontoggleSettings: () => void;
  } = $props();

  let root: HTMLElement;
  let logo: HTMLImageElement;
  let rail: HTMLDivElement;

  let width = $state(1200);
  let height = $state(108);

  type Branch = {
    id: string;
    x: number;
    y: number;
    sx: number;
    sy: number;
  };

  let branches = $state<Branch[]>([]);

  function measure() {
    if (!root || !logo || !rail) return;

    const bounds = root.getBoundingClientRect();
    const origin = logo.getBoundingClientRect();

    width = Math.max(1, bounds.width);
    height = Math.max(1, bounds.height);

    const viewport = rail.getBoundingClientRect();

    branches = Array.from(
      rail.querySelectorAll<HTMLButtonElement>('[data-universe]')
    ).flatMap(button => {
      const rect = button.getBoundingClientRect();
      const center = rect.left + rect.width / 2;

      if (center < viewport.left || center > viewport.right) {
        return [];
      }

      return [{
        id: button.dataset.universe ?? '',
        x: center - bounds.left,
        y: rect.top - bounds.top + 2,
        sx: origin.left + origin.width / 2 - bounds.left,
        sy: origin.top + origin.height * 0.78 - bounds.top
      }];
    });
  }

  function filamentOffsets(id: string): number[] {
    if (id === 'mcu') return [];
    if (id === 'xmen' || id === 'fantastic-four') return [-1, 1];
    return [-2, -1, 1, 2];
  }

  function strand(b: Branch, offset: number): string {
    const dx = b.x - b.sx;
    const dy = b.y - b.sy;
    const spread = b.id === 'mcu' ? 0 : offset;
    const direction = dx < 0 ? -1 : 1;

    const startX = b.sx + spread * 5;
    const startY = b.sy + Math.abs(spread) * 2;
    const endX = b.x + spread * 7;

    return `M ${startX} ${startY}
      C ${startX + direction * 12 + spread * 5}
        ${b.sy + dy * 0.55},
        ${b.sx + dx * 0.24 - spread * 12}
        ${b.sy + dy * 0.25 + spread * 5},
        ${b.sx + dx * 0.48}
        ${b.sy + dy * 0.52 + spread * 4}
      S ${endX - dx * 0.16 + spread * 8}
        ${b.y - 12 + spread * 3},
        ${endX} ${b.y}`;
  }

  $effect(() => {
    const enabledIds = new Set(packs.map(p => p.Id));
    const selectedId = activeId;

    // Remove disabled branches immediately.
    branches = untrack(() => branches).filter(
      branch => enabledIds.has(branch.id)
    );

    // Wait for Svelte to update the franchise buttons.
    void tick().then(() => {
      if (!root?.isConnected || !rail) return;

      const selected = Array.from(
        rail.querySelectorAll<HTMLButtonElement>('[data-universe]')
      ).find(button => button.dataset.universe === selectedId);

      if (selected) {
        const viewport = rail.getBoundingClientRect();
        const rect = selected.getBoundingClientRect();

        if (rect.left < viewport.left) {
          rail.scrollLeft += rect.left - viewport.left - 8;
        } else if (rect.right > viewport.right) {
          rail.scrollLeft += rect.right - viewport.right + 8;
        }
      }

      measure();
    });
  });

  onMount(() => {
    const observer = new ResizeObserver(measure);

    observer.observe(root);
    observer.observe(rail);
    observer.observe(logo);

    window.addEventListener('resize', measure);

    void document.fonts?.ready.then(measure);

    measure();

    return () => {
      observer.disconnect();
      window.removeEventListener('resize', measure);
    };
  });
</script>

<header class="multiverse" bind:this={root}>
  <div class="topbar">
    <a class="home" href={homeUrl} aria-label="Return to Jellyfin homepage">
      <svg viewBox="0 0 24 24" width="16" height="16"
        fill="none" stroke="currentColor" stroke-width="2"
        aria-hidden="true">
        <path d="M19 12H5m7-7-7 7 7 7"/>
      </svg>
      <span>Jellyfin Home</span>
    </a>

    <img
      bind:this={logo}
      class="yggdrasil-tree"
      src={yggdrasil}
      alt="Yggdrasil"
      onload={measure}
    />

    <div class="tools">
      <button
        type="button"
        class="sync"
        class:synced={syncStatus === 'synced'}
        class:offline={syncStatus === 'offline'}
        disabled={syncStatus === 'syncing'}
        onclick={onsync}
        title="Refresh synchronized preferences"
        aria-live="polite"
      >
        <span class="sync-dot"></span>
        <span>
          {syncStatus === 'synced'
            ? 'Synced'
            : syncStatus === 'syncing'
              ? 'Syncing'
              : 'Retry sync'}
        </span>
      </button>

      {#if settingsAvailable}
        <button
          type="button"
          class="settings"
          class:opened={showSettings}
          aria-label="Customize Universes"
          aria-expanded={showSettings}
          title="Customize Universes"
          onclick={ontoggleSettings}
        >
          <svg viewBox="0 0 24 24" width="18" height="18"
            fill="none" stroke="currentColor" stroke-width="1.8"
            stroke-linecap="round" aria-hidden="true">
            <path d="M4 6h16M4 12h16M4 18h16"/>
            <circle cx="8" cy="6" r="2.5" fill="var(--ink)"/>
            <circle cx="16" cy="12" r="2.5" fill="var(--ink)"/>
            <circle cx="10" cy="18" r="2.5" fill="var(--ink)"/>
          </svg>
        </button>
      {/if}
    </div>
  </div>

  <svg
    class="timelines"
    viewBox={`0 0 ${width} ${height}`}
    preserveAspectRatio="none"
    aria-hidden="true"
  >
    {#each branches as branch (branch.id)}
      <g class:active={branch.id === activeId}>
        <path class="aura" d={strand(branch, 0)}/>

        {#each filamentOffsets(branch.id) as offset}
          <path
            class="filament"
            class:cyan={offset % 2 !== 0}
            d={strand(branch, offset)}
          />
          <path
            class="energy filament-energy"
            d={strand(branch, offset)}
            pathLength="100"
          />
        {/each}

        <path class="core" d={strand(branch, 0)}/>

        <path
          class="energy"
          d={strand(branch, 0)}
          pathLength="100"
        />

        <circle
          class="endpoint"
          cx={branch.x}
          cy={branch.y}
          r="2"
        />
      </g>
    {/each}
  </svg>

  <div
    class="franchises"
    bind:this={rail}
    onscroll={measure}
    role="group"
    aria-label="Marvel universes"
  >
    {#each packs as pack (pack.Id)}
      <button
        type="button"
        data-universe={pack.Id}
        class:active={pack.Id === activeId}
        aria-pressed={pack.Id === activeId}
        onclick={() => onselect(pack.Id)}
      >
        {pack.Name}
      </button>
    {/each}
  </div>
</header>

<style>
  .multiverse {
    position: relative;
    isolation: isolate;
    padding: 0 16px;
    background:
      linear-gradient(
        180deg,
        transparent 0%,
        transparent 45%,
        var(--ink) 100%
      ),
      url('./assets/cosmic-fog.webp') center center / cover no-repeat,
      var(--ink);
    border-bottom: 1px solid var(--line);
  }

  .topbar {
    position: relative;
    z-index: 2;
    height: 76px;
    display: grid;
    grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr);
    align-items: center;
    gap: 8px;
  }


  .yggdrasil-tree {
    display: block;
    width: 108px;
    height: 76px;
    object-fit: contain;
    transform: scale(1.25);
    transform-origin: center top;
    mask-image: radial-gradient(
      ellipse 65% 65% at 50% 50%,
      black 65%,
      rgba(0, 0, 0, .85) 80%,
      transparent 100%
    );
    filter:
      drop-shadow(0 0 4px rgba(72, 235, 147, .35))
      drop-shadow(0 0 12px rgba(35, 190, 115, .18));
    justify-self: center;
    pointer-events: none;
    user-select: none;
  }

  .home, .sync, .settings {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 6px;
    min-height: 32px;
    padding: 4px 9px;
    border: 1px solid var(--line);
    border-radius: 5px;
    background: var(--ink-2);
    color: var(--muted);
    font-size: 11px;
    font-weight: 600;
    white-space: nowrap;
    text-decoration: none;
    cursor: pointer;
  }

  .home, .settings {
    box-sizing: border-box;
    height: 44px;
    min-height: 44px;
    border-radius: 7px;
    background: rgba(5, 14, 18, .85);
  }

  .home {
    justify-self: start;
    font-size: 14px;
    padding: 8px 14px;
  }

  .home svg {
    width: 20px;
    height: 20px;
    flex-shrink: 0;
  }

  .home:hover, .settings:hover, .sync:hover {
    border-color: var(--line-strong);
    color: var(--fg);
  }

  .tools {
    display: flex;
    align-items: center;
    justify-content: flex-end;
    gap: 6px;
    min-width: 0;
  }

  .sync.synced {
    color: var(--doom);
  }

  .sync.offline {
    color: var(--amber);
  }

  .sync:disabled {
    cursor: wait;
  }

  .sync-dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    background: currentColor;
    flex-shrink: 0;
  }

  .settings {
    width: 44px;
    padding: 0;
    flex-shrink: 0;
  }

  .settings svg {
    width: 22px;
    height: 22px;
  }

  .settings.opened {
    color: var(--doom);
    border-color: var(--doom);
  }

  /* Multiverse timelines */

  .timelines {
    position: absolute;
    inset: 0;
    width: 100%;
    height: 100%;
    pointer-events: none;
    z-index: 0;
    overflow: hidden;
  }

  .timelines path {
    fill: none;
    stroke-linecap: round;
  }

  .timelines g {
    animation: branch-emerge 450ms ease-out both;
  }

  .aura {
    stroke: #2bd99b;
    stroke-width: 7;
    opacity: .055;
  }

  .filament {
    stroke: #55dca1;
    stroke-width: .85;
    opacity: .72;
  }

  .filament.cyan {
    stroke: #70c5df;
    opacity: .65;
  }

  .core {
    stroke: #8be6b5;
    stroke-width: 1;
    opacity: .5;
  }

  .energy {
    stroke: #dcfff0;
    stroke-width: 1.5;
    stroke-dasharray: 5 95;
    opacity: 0;
  }

  .endpoint {
    fill: #65bd94;
    opacity: .6;
  }

  .active .aura {
    stroke-width: 9;
    opacity: .23;
  }

  .active .filament {
    stroke: #c6ffe0;
    stroke-width: 1.35;
    opacity: 1;
    filter: drop-shadow(0 0 3px #5ce39a);
  }

  .active .filament.cyan {
    stroke: #b8f5f4;
    filter: drop-shadow(0 0 3px #62dce1);
  }

  .filament-energy {
    stroke-width: 1.3;
  }

  .active .core {
    stroke: #c6ffe0;
    opacity: 1;
    stroke-width: 1.6;
    filter: drop-shadow(0 0 3px #5ce39a);
  }

  .active .endpoint {
    fill: #d4ffe5;
    opacity: 1;
  }

  .active .energy {
    opacity: .9;
    animation: flow 4s linear infinite;
  }

  @keyframes flow {
    from { stroke-dashoffset: 100; }
    to { stroke-dashoffset: 0; }
  }

  @keyframes branch-emerge {
    from { opacity: 0; }
    to { opacity: 1; }
  }

  /* Franchise navigation */

  .franchises {
    position: relative;
    z-index: 1;
    display: flex;
    justify-content: safe center;
    align-items: stretch;
    gap: 18px;
    margin-top: 24px;
    min-width: 0;
    overflow-x: auto;
    overscroll-behavior-x: contain;
    scrollbar-width: none;
  }

  .franchises::-webkit-scrollbar {
    display: none;
  }

  .franchises button {
    flex: 0 0 auto;
    min-height: 36px;
    padding: 6px 5px;
    border: 0;
    border-bottom: 2px solid transparent;
    background: transparent;
    color: var(--muted);
    font-family: var(--display);
    font-size: 17px;
    font-weight: 800;
    text-transform: uppercase;
    white-space: nowrap;
    cursor: pointer;
  }

  .franchises button:hover {
    color: var(--fg);
  }

  .franchises button.active {
    color: var(--fg);
    border-bottom-color: var(--red);
  }

  .franchises button:focus-visible {
    outline-offset: -3px;
  }

  /* Responsive layout */

  @media (max-width: 600px) {
    .multiverse {
      padding: 0 10px;
      padding-left: max(10px, env(safe-area-inset-left));
      padding-right: max(10px, env(safe-area-inset-right));
    }

    .topbar {
      height: 64px;
      gap: 4px;
    }

    .yggdrasil-tree {
      width: 88px;
      height: 64px;
    }

    .home {
      width: 44px;
      padding: 0;
    }

    .home span {
      display: none;
    }

    .sync {
      min-height: 36px;
      font-size: 10px;
      padding: 4px 6px;
    }

    .tools {
      gap: 4px;
    }

    .franchises {
      margin-top: 22px;
      gap: 16px;
    }

    .franchises button {
      min-height: 40px;
      font-size: 15px;
    }
  }

  @media (max-width: 380px) {
    .yggdrasil-tree {
      width: 76px;
      height: 58px;
    }

    .sync {
      gap: 4px;
      padding: 4px;
    }
  }

  @media (prefers-reduced-motion: reduce) {
    .energy {
      animation: none;
      opacity: 0;
    }

    .timelines g {
      animation: none;
    }
  }
</style>

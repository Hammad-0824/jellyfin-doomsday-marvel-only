<script lang="ts">
  import type { NodeState } from './types';
  import CountdownCustomizer from './CountdownCustomizer.svelte';

  let {
    nodes,
    excludedKeys,
    packName,
    routeName,
    releaseDate,
    customCountdown,
    oncountdownchange,
    onapply,
    onclose,
  }: {
    nodes: NodeState[];
    excludedKeys: string[];
    packName: string;
    routeName: string;
    releaseDate?: string;
    customCountdown: string | null;
    oncountdownchange: (value: string | null) => void;
    onapply: (keys: string[]) => void;
    onclose: () => void;
  } = $props();

  let activeTab = $state<'path' | 'countdown'>('path');
  let draft = $state<string[]>([]);
  let search = $state('');
  let filter = $state<'all' | 'movie' | 'tv'>('all');
  let dialog: HTMLDialogElement;

  $effect(() => {
    draft = [...excludedKeys];
  });

  $effect(() => {
    if (dialog && !dialog.open) dialog.showModal();
  });

  const filtered = $derived(
    nodes.filter((node) => {
      const matchesType =
        filter === 'all' || node.Type === filter;

      const text =
        `${node.Title} ${node.Year} ${node.Group ?? ''}`.toLowerCase();

      return matchesType &&
        text.includes(search.trim().toLowerCase());
    })
  );

  const groups = $derived.by(() => {
    const result = new Map<string, NodeState[]>();

    for (const node of filtered) {
      const group = node.Group ?? 'The saga';
      const list = result.get(group) ?? [];
      list.push(node);
      result.set(group, list);
    }

    return [...result.entries()];
  });

  const included = $derived(
    nodes.filter((node) => !draft.includes(node.Key)).length
  );

  function toggle(key: string) {
    draft = draft.includes(key)
      ? draft.filter((item) => item !== key)
      : [...draft, key];
  }

  function selectShown() {
    const keys = new Set(filtered.map((node) => node.Key));
    draft = draft.filter((key) => !keys.has(key));
  }

  function deselectShown() {
    draft = [...new Set([
      ...draft,
      ...filtered.map((node) => node.Key),
    ])];
  }

  function reset() {
    const keys = new Set(nodes.map((node) => node.Key));
    draft = draft.filter((key) => !keys.has(key));
  }

  function apply() {
    onapply([...draft]);
  }
</script>

<dialog
  bind:this={dialog}
  aria-labelledby="customizer-title"
  oncancel={(event) => {
    event.preventDefault();
    onclose();
  }}
>
  <header>
    <div>
      <p class="eyebrow">Make it yours</p>
      <h2 id="customizer-title">Personalize</h2>
      {#if activeTab === 'path'}
        <p class="subtitle">{packName} · {routeName}</p>
      {:else}
        <p class="subtitle">Your personal screening</p>
      {/if}
    </div>

    <button
      class="close"
      type="button"
      aria-label="Close customizer"
      onclick={onclose}
    >&#215;</button>
  </header>

  <div class="personalize-tabs" role="group" aria-label="Personalization settings">
    <button
      type="button"
      class:active={activeTab === 'path'}
      aria-pressed={activeTab === 'path'}
      onclick={() => activeTab = 'path'}
    >
      Watch Path
    </button>

    {#if releaseDate}
      <button
        type="button"
        class:active={activeTab === 'countdown'}
        aria-pressed={activeTab === 'countdown'}
        onclick={() => activeTab = 'countdown'}
      >
        Countdown
      </button>
    {/if}
  </div>

  {#if activeTab === 'path'}

  <p class="description">
    Choose the titles you want on your watch map.
    Your progress and playlists will reflect your selection.
  </p>

  <input
    type="search"
    placeholder="Search movies and TV shows..."
    aria-label="Search titles"
    bind:value={search}
  />

  <div class="filters" role="group" aria-label="Title type">
    <button
      class:active={filter === 'all'}
      aria-pressed={filter === 'all'}
      onclick={() => filter = 'all'}
    >All</button>

    <button
      class:active={filter === 'movie'}
      aria-pressed={filter === 'movie'}
      onclick={() => filter = 'movie'}
    >Movies</button>

    <button
      class:active={filter === 'tv'}
      aria-pressed={filter === 'tv'}
      onclick={() => filter = 'tv'}
    >TV Shows</button>
  </div>

  <div class="summary">
    <strong>{included} of {nodes.length} included</strong>
    <span>{nodes.length - included} excluded</span>
  </div>

  <div class="progress">
    <span style:width={`${nodes.length ? included / nodes.length * 100 : 0}%`}></span>
  </div>

  <div class="bulk">
    <button onclick={selectShown}>Select all shown</button>
    <button onclick={deselectShown}>Deselect all shown</button>
  </div>

  <div class="titles">
    {#each groups as [group, items] (group)}
      <h3>{group}</h3>

      {#each items as node (node.Key)}
        <label class="title-row" class:excluded={draft.includes(node.Key)}>
          <input
            type="checkbox"
            checked={!draft.includes(node.Key)}
            onchange={() => toggle(node.Key)}
          />

          <span class="title-copy">
            <strong>{node.Title}</strong>
            <small>
              {node.Year} · {node.Type === 'movie' ? 'Movie' : 'TV Show'}
              {#if node.Seasons?.length}
                · Season {node.Seasons.join(', ')}
              {/if}
            </small>
          </span>
        </label>
      {/each}
    {:else}
      <p class="description">No matching titles.</p>
    {/each}
  </div>

  {#if included === 0}
    <p class="warning">
      All titles are excluded. You can restore them at any time.
    </p>
  {/if}

  <footer>
    <button class="btn" onclick={reset}>Reset route</button>

    <div class="actions">
      <button class="btn" onclick={onclose}>Cancel</button>
      <button class="btn primary" onclick={apply}>Apply Changes</button>
    </div>
  </footer>
  {:else if releaseDate}
    <CountdownCustomizer
      {releaseDate}
      value={customCountdown}
      onsave={(value) => {
        oncountdownchange(value);
        onclose();
      }}
      {onclose}
    />
  {/if}
</dialog>

<style>
  dialog {
    width: min(680px, calc(100% - 28px));
    max-height: 90vh;
    max-height: 90dvh;
    padding: 24px;
    border: 1px solid var(--line-strong);
    border-radius: 12px;
    background: var(--ink-2);
    color: var(--fg);
    box-shadow: 0 24px 80px #000a;
    overflow-y: auto;
  }

  dialog::backdrop {
    background: rgba(0, 0, 0, 0.78);
  }

  header, footer, .summary {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
  }

  h2 {
    font: 800 30px var(--display);
    text-transform: uppercase;
    margin: 4px 0;
  }

  .subtitle, .description {
    color: var(--muted);
    font-size: 13px;
    margin: 8px 0 16px;
  }

  .close {
    align-self: flex-start;
    border: 0;
    background: none;
    font-size: 30px;
    cursor: pointer;
  }

  input[type="search"] {
    width: 100%;
    padding: 12px;
    border: 1px solid var(--line-strong);
    border-radius: 6px;
    background: var(--ink);
    color: var(--fg);
    font: inherit;
  }

  .filters, .bulk, .actions {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
  }

  .filters {
    margin: 12px 0 18px;
  }

  .filters button, .bulk button {
    padding: 7px 12px;
    border: 1px solid var(--line-strong);
    border-radius: 5px;
    background: var(--ink-3);
    cursor: pointer;
    font-size: 12px;
  }

  .filters button.active {
    background: var(--red);
    border-color: var(--red);
    color: white;
  }

  .summary {
    font-size: 13px;
  }

  .summary span {
    color: var(--muted);
  }

  .progress {
    height: 5px;
    border-radius: 5px;
    overflow: hidden;
    background: var(--ink-3);
    margin: 10px 0 16px;
  }

  .progress span {
    display: block;
    height: 100%;
    background: var(--red);
    transition: width 0.2s ease;
  }

  .titles {
    max-height: 38vh;
    overflow-y: auto;
    margin: 14px 0;
    padding-right: 6px;
  }

  h3 {
    font: 800 17px var(--display);
    text-transform: uppercase;
    letter-spacing: 0.08em;
    color: var(--muted);
    margin: 16px 0 8px;
  }

  .title-row {
    display: flex;
    align-items: center;
    gap: 14px;
    padding: 12px;
    margin-bottom: 6px;
    border: 1px solid var(--line);
    border-radius: 6px;
    background: var(--ink-3);
    cursor: pointer;
  }

  .title-row:hover {
    border-color: var(--line-strong);
  }

  .title-row input {
    width: 18px;
    height: 18px;
    flex-shrink: 0;
    accent-color: var(--red);
  }

  .title-copy {
    display: grid;
    gap: 3px;
  }

  .title-copy small {
    color: var(--muted);
    font-size: 12px;
  }

  .excluded .title-copy {
    opacity: 0.5;
  }

  .warning {
    color: var(--amber);
    font-size: 12px;
  }

  footer {
    flex-wrap: wrap;
    border-top: 1px solid var(--line);
    padding-top: 16px;
  }

  footer .btn {
    min-height: 38px;
    padding: 0 14px;
    font-size: 14px;
  }

  @media (max-width: 600px) {
    dialog {
      padding: 16px;
    }

    h2 {
      font-size: 24px;
    }

    footer .actions {
      width: 100%;
    }

    footer .actions .btn {
      flex: 1;
    }
  }
  .personalize-tabs {
    display: flex;
    gap: 4px;
    padding: 4px;
    margin: 12px 0 18px;
    border: 1px solid var(--line);
    border-radius: 6px;
    background: var(--ink);
  }

  .personalize-tabs button {
    flex: 1;
    padding: 10px 14px;
    border: 1px solid transparent;
    border-radius: 4px;
    background: transparent;
    color: var(--muted);
    font-size: 13px;
    font-weight: 700;
    cursor: pointer;
  }

  .personalize-tabs button:hover {
    color: var(--fg);
  }

  .personalize-tabs button.active {
    background: var(--ink-3);
    border-color: var(--line-strong);
    color: var(--fg);
  }
</style>
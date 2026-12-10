<script lang="ts">
  import { onMount } from 'svelte';
  import type { NodeState, PackCollection } from './types';
  import type { CollectionPreferences } from './preferences';
  import { collectionEnabled, effectiveExclusions } from './collections';
  import CountdownCustomizer from './CountdownCustomizer.svelte';

  let {
    nodes,
    excludedKeys,
    collections = [],
    collectionPreferences = {},
    legacyEnabled,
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
    collections?: PackCollection[];
    collectionPreferences?: CollectionPreferences;
    legacyEnabled?: boolean;
    packName: string;
    routeName: string;
    releaseDate?: string;
    customCountdown: string | null;
    oncountdownchange: (value: string | null) => void;
    onapply: (
      keys: string[],
      preferences: CollectionPreferences,
      legacy: boolean | undefined
    ) => void;
    onclose: () => void;
  } = $props();

  let activeTab = $state<'path' | 'countdown'>('path');
  let draft = $state<string[]>([]);
  let collectionDraft = $state<CollectionPreferences>({});
  let legacyDraft = $state<boolean | undefined>(undefined);

  const effectiveDraft = $derived(new Set(
    effectiveExclusions(
      nodes, draft, collections, collectionDraft
    )
  ));

  function toggleCollection(collection: PackCollection) {
    collectionDraft = {
      ...collectionDraft,
      [collection.Id]: !collectionEnabled(
        collection, collectionDraft
      ),
    };
  }

  function blockedByCollection(node: NodeState): boolean {
    return collections.some(collection =>
      node.Collections?.includes(collection.Id) &&
      !collectionEnabled(collection, collectionDraft)
    );
  }
  let search = $state('');
  let filter = $state<'all' | 'movie' | 'tv'>('all');
  let dialog: HTMLDialogElement;
  let expandedGroups = $state<string[]>([]);

  const filtering = $derived(
    search.trim().length > 0 || filter !== 'all'
  );

  $effect(() => {
    draft = [...excludedKeys];
    collectionDraft = { ...collectionPreferences };
    legacyDraft = legacyEnabled;
  });

  onMount(() => {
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

  const allGroups = $derived.by(() => {
    const result = new Map<string, NodeState[]>();

    for (const node of nodes) {
      const group = node.Group ?? 'The saga';
      const list = result.get(group) ?? [];
      list.push(node);
      result.set(group, list);
    }

    return result;
  });

  function groupItems(group: string): NodeState[] {
    return allGroups.get(group) ?? [];
  }

  function groupIncluded(group: string): number {
    return groupItems(group).filter(
      node => !effectiveDraft.has(node.Key)
    ).length;
  }

  function selectableGroupItems(group: string): NodeState[] {
    return groupItems(group).filter(
      node => !blockedByCollection(node)
    );
  }

  function selectableGroupIncluded(group: string): number {
    return selectableGroupItems(group).filter(
      node => !effectiveDraft.has(node.Key)
    ).length;
  }

  function toggleGroup(group: string) {
    const items = selectableGroupItems(group);
    if (!items.length) return;
    const keys = new Set(items.map(node => node.Key));

    if (items.every(node => !effectiveDraft.has(node.Key))) {
      draft = [...new Set([...draft, ...keys])];
    } else {
      draft = draft.filter(key => !keys.has(key));
    }
  }

  function toggleExpanded(group: string) {
    expandedGroups = expandedGroups.includes(group)
      ? expandedGroups.filter(name => name !== group)
      : [...expandedGroups, group];
  }

  function expandAll() {
    expandedGroups = [...allGroups.keys()];
  }

  function collapseAll() {
    expandedGroups = [];
  }

  const included = $derived(
    nodes.filter((node) => !effectiveDraft.has(node.Key)).length
  );

  function toggle(key: string) {
    draft = draft.includes(key)
      ? draft.filter((item) => item !== key)
      : [...draft, key];
  }

  function selectShown() {
    const keys = new Set(
      filtered
        .filter(node => !blockedByCollection(node))
        .map(node => node.Key)
    );
    draft = draft.filter((key) => !keys.has(key));
  }

  function deselectShown() {
    draft = [...new Set([
      ...draft,
      ...filtered
        .filter(node => !blockedByCollection(node))
        .map(node => node.Key),
    ])];
  }

  function reset() {
    const keys = new Set(nodes.map((node) => node.Key));
    draft = draft.filter((key) => !keys.has(key));
  }

  function apply() {
    onapply([...draft], { ...collectionDraft }, legacyDraft);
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

  {#if collections.length || legacyEnabled !== undefined}
    <section class="collections-panel">
      <h3>Content collections</h3>
      <p class="description">
        Enable or disable entire collections across viewing routes.
        Your individual title selections will be preserved.
      </p>

      {#if legacyEnabled !== undefined}
        <label class="collection-row">
          <span class="collection-copy">
            <strong>Marvel Legacy</strong>
            <small>
              Include 10 classic Marvel movies before the MCU.
            </small>
          </span>
          <input
            type="checkbox"
            role="switch"
            class="collection-switch"
            checked={legacyDraft === true}
            onchange={() => legacyDraft = !legacyDraft}
          />
        </label>

        {#if legacyDraft !== legacyEnabled}
          <p class="description">
            The Legacy route will update after applying your changes.
          </p>
        {/if}
      {/if}

      {#each collections as collection (collection.Id)}
        <label class="collection-row">
          <span class="collection-copy">
            <strong>{collection.Name}</strong>
            {#if collection.Description}
              <small>{collection.Description}</small>
            {/if}
          </span>

          <input
            type="checkbox"
            role="switch"
            class="collection-switch"
            checked={collectionEnabled(collection, collectionDraft)}
            onchange={() => toggleCollection(collection)}
          />
        </label>
      {/each}

      <button
        type="button"
        class="collection-reset"
        onclick={() => {
          collectionDraft = {};
          if (legacyEnabled !== undefined) legacyDraft = false;
        }}
      >
        Restore collection defaults
      </button>
    </section>
  {/if}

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
    <button onclick={expandAll} disabled={filtering}>Expand all</button>
    <button onclick={collapseAll} disabled={filtering}>Collapse all</button>
  </div>

  <div class="titles">
    {#each groups as [group, items] (group)}
      {@const total = groupItems(group).length}
      {@const count = groupIncluded(group)}
      {@const selectable = selectableGroupItems(group).length}
      {@const selected = selectableGroupIncluded(group)}
      {@const expanded = filtering || expandedGroups.includes(group)}

      <section class="title-group">
        <div class="group-header">
          <input
            type="checkbox"
            checked={selectable > 0 && selected === selectable}
            indeterminate={selected > 0 && selected < selectable}
            disabled={selectable === 0}
            aria-label={'Include all titles in ' + group}
            onchange={() => toggleGroup(group)}
          />

          <button
            type="button"
            class="group-expand"
            aria-expanded={expanded}
            disabled={filtering}
            onclick={() => toggleExpanded(group)}
          >
            <span class="group-name">{group}</span>
            <span class="group-count">{count}/{total}</span>
            <svg
              class:rotated={expanded}
              width="16"
              height="16"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
              aria-hidden="true"
            >
              <path d="m6 9 6 6 6-6"/>
            </svg>
          </button>
        </div>

        {#if expanded}
          <div class="group-content">
      {#each items as node (node.Key)}
        <label
          class="title-row"
          class:excluded={effectiveDraft.has(node.Key)}
          class:collection-blocked={blockedByCollection(node)}
        >
          <input
            type="checkbox"
            checked={!effectiveDraft.has(node.Key)}
            disabled={blockedByCollection(node)}
            onchange={() => toggle(node.Key)}
          />

          <span class="title-copy">
            <strong>{node.Title}</strong>
            {#if blockedByCollection(node)}
              <small class="collection-note">
                Hidden by collection settings
              </small>
            {/if}
            <small>
              {node.Year} · {node.Type === 'movie' ? 'Movie' : 'TV Show'}
              {#if node.Seasons?.length}
                · Season {node.Seasons.join(', ')}
              {/if}
              {#if node.EpisodeRange}
                · Episodes {node.EpisodeRange.Start}–{node.EpisodeRange.End}
              {/if}
            </small>
          </span>
        </label>
      {/each}
          </div>
        {/if}
      </section>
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
        activeTab = 'path';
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

  .collections-panel {
    padding: 14px;
    margin-bottom: 18px;
    border: 1px solid var(--line);
    border-radius: 8px;
    background: var(--ink);
  }

  .collections-panel h3 {
    margin: 0;
    font: 800 20px var(--display);
    text-transform: uppercase;
  }

  .collection-row {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 16px;
    padding: 12px 0;
    border-top: 1px solid var(--line);
    cursor: pointer;
  }

  .collection-copy {
    display: grid;
    gap: 5px;
    min-width: 0;
  }

  .collection-copy small {
    color: var(--muted);
    font-size: 12px;
    line-height: 1.4;
  }

  .collection-switch {
    appearance: none;
    position: relative;
    width: 42px;
    height: 24px;
    flex-shrink: 0;
    border: 1px solid var(--line-strong);
    border-radius: 20px;
    background: #555;
    cursor: pointer;
  }

  .collection-switch::before {
    content: '';
    position: absolute;
    width: 16px;
    height: 16px;
    top: 3px;
    left: 3px;
    border-radius: 50%;
    background: white;
    transition: transform 0.15s ease;
  }

  .collection-switch:checked {
    background: #287c4b;
  }

  .collection-switch:checked::before {
    transform: translateX(18px);
  }

  .collection-switch:focus-visible {
    outline: 2px solid var(--fg);
    outline-offset: 3px;
  }

  .collection-reset {
    padding: 7px 0 0;
    border: 0;
    background: none;
    color: var(--muted);
    font-size: 12px;
    cursor: pointer;
    text-decoration: underline;
  }

  .collection-blocked {
    cursor: default;
  }

  .collection-note {
    color: var(--amber) !important;
  }

  .title-group {
    margin-bottom: 10px;
    border: 1px solid var(--line);
    border-radius: 8px;
    overflow: hidden;
    background: var(--ink-3);
  }

  .group-header {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 12px 14px;
  }

  .group-header input {
    width: 19px;
    height: 19px;
    flex-shrink: 0;
    accent-color: var(--red);
    cursor: pointer;
  }

  .group-header input:disabled,
  .title-row input:disabled {
    opacity: 0.45;
    cursor: default;
  }

  .group-expand {
    flex: 1;
    min-width: 0;
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 4px 0;
    border: 0;
    background: none;
    color: var(--fg);
    text-align: left;
    cursor: pointer;
  }

  .group-name {
    flex: 1;
    font: 800 19px var(--display);
    text-transform: uppercase;
    letter-spacing: 0.04em;
  }

  .group-count {
    color: var(--muted);
    font-size: 12px;
    font-variant-numeric: tabular-nums;
  }

  .group-expand svg {
    flex-shrink: 0;
    transition: transform 0.15s ease;
  }

  .group-expand svg.rotated {
    transform: rotate(180deg);
  }

  .group-content {
    padding: 8px;
    border-top: 1px solid var(--line);
  }

  .group-content .title-row:last-child {
    margin-bottom: 0;
  }

  .bulk button:disabled {
    opacity: 0.4;
    cursor: default;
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

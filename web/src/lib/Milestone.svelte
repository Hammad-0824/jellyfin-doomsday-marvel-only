
<script lang="ts">
  import { backdropUrl, characterPhotoUrl } from './art';
  import type { NodeState, Character } from './types';

  let { node, onselect }: {
    node: NodeState;
    onselect: (n: NodeState) => void;
  } = $props();

  const characters: Character[] = [
    {
      Name: 'Spider-Man (Raimi)',
      Actor: 'Tobey Maguire',
      ActorSlug: 'tobey-maguire'
    },
    {
      Name: 'Spider-Man (Webb)',
      Actor: 'Andrew Garfield',
      ActorSlug: 'andrew-garfield'
    },
    {
      Name: 'Spider-Man (MCU)',
      Actor: 'Tom Holland',
      ActorSlug: 'tom-holland'
    }
  ];
</script>

<button
  class="milestone"
  class:has-art={!!node.ItemId && !!node.Art?.Backdrop}
  onclick={() => onselect(node)}
>
  {#if node.ItemId && node.Art?.Backdrop}
    <img
      class="bg"
      src={backdropUrl(node.ItemId, 1600)}
      alt=""
      loading="lazy"
    />
  {/if}

  <span class="shade"></span>

  <span class="kicker">Worlds collide</span>
  <span class="title">{node.Title}</span>

  <span class="when">
    2021 · The Multiverse Crossover
  </span>

  <span class="status">
    {node.Status === 'watched' ? 'Watched' :
     node.Status === 'missing' ? 'Not in library' :
     node.Status === 'inProgress' ? 'In progress' :
     'Ready to watch'}
  </span>

  <span class="cast">
    {#each characters as c (c.Name)}
      <span class="character">
        <span class="face">
          <img
            src={characterPhotoUrl(c, 240)}
            alt={c.Actor}
            loading="lazy"
          />
        </span>
        <span class="name">{c.Name}</span>
        <span class="actor">{c.Actor}</span>
      </span>
    {/each}
  </span>
</button>

<style>
  .milestone {
    position: relative;
    isolation: isolate;
    overflow: hidden;
    display: grid;
    justify-items: center;
    gap: 8px;
    width: 100%;
    padding: 56px 18px 64px;
    border-radius: var(--radius);
    border: 1px solid rgba(220, 38, 38, 0.45);
    background: #16090d;
    color: var(--fg);
    text-align: center;
    cursor: pointer;
  }

  .has-art {
    padding-top: clamp(100px, 24vw, 360px);
  }

  .bg {
    position: absolute;
    inset: 0;
    z-index: -2;
    width: 100%;
    height: 100%;
    object-fit: cover;
    object-position: center 15%;
  }

  .shade {
    position: absolute;
    inset: 0;
    z-index: -1;
    background:
      linear-gradient(
        180deg,
        rgba(10, 10, 11, 0.1),
        rgba(15, 5, 8, 0.55) 45%,
        #100609 100%
      ),
      var(--halftone) 0 0 / 7px 7px;
  }

  .kicker {
    font-family: var(--display);
    font-weight: 800;
    font-size: 15px;
    letter-spacing: 0.26em;
    text-transform: uppercase;
    color: var(--red);
  }

  .title {
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(48px, 10vw, 120px);
    line-height: 0.85;
    text-transform: uppercase;
    text-wrap: balance;
    text-shadow: 0 4px 40px #000;
  }

  .when, .status {
    font-family: var(--display);
    font-weight: 700;
    font-size: 18px;
    letter-spacing: 0.1em;
    text-transform: uppercase;
    color: var(--muted);
  }

  .status {
    color: var(--fg);
    font-size: 15px;
  }

  .cast {
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    gap: 24px;
    margin-top: 26px;
  }

  .character {
    display: grid;
    justify-items: center;
    gap: 5px;
  }

  .face {
    width: clamp(76px, 12vw, 116px);
    aspect-ratio: 1;
    border-radius: 50%;
    overflow: hidden;
    background: var(--ink-3);
    box-shadow: 0 0 0 3px var(--red);
  }

  .face img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    object-position: center 20%;
  }

  .name {
    font-family: var(--display);
    font-size: 20px;
    font-weight: 800;
    text-transform: uppercase;
  }

  .actor {
    font-size: 13px;
    color: var(--muted);
  }
</style>

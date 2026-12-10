<script lang="ts">
  import { onMount } from 'svelte';

  let anchor: HTMLSpanElement;
  let visible = $state(false);

  function findScrollContainer(): HTMLElement | null {
    let parent = anchor?.parentElement;

    while (parent) {
      const style = getComputedStyle(parent);

      if (
        /auto|scroll|overlay/.test(style.overflowY) &&
        parent.scrollHeight > parent.clientHeight + 1
      ) {
        return parent;
      }

      parent = parent.parentElement;
    }

    return null;
  }

  function updateVisibility() {
    const container = findScrollContainer();

    const position = container
      ? container.scrollTop
      : window.scrollY;

    visible = position > 500;
  }

  function scrollToTop() {
    const behavior: ScrollBehavior =
      window.matchMedia('(prefers-reduced-motion: reduce)').matches
        ? 'instant'
        : 'smooth';

    const container = findScrollContainer();

    if (container) {
      container.scrollTo({ top: 0, behavior });
    } else {
      window.scrollTo({ top: 0, behavior });
    }
  }

  onMount(() => {
    window.addEventListener('scroll', updateVisibility, {
      capture: true,
      passive: true,
    });

    window.addEventListener('resize', updateVisibility);

    updateVisibility();

    return () => {
      window.removeEventListener('scroll', updateVisibility, true);
      window.removeEventListener('resize', updateVisibility);
    };
  });
</script>

<span bind:this={anchor} class="anchor" aria-hidden="true"></span>

{#if visible}
  <button
    class="back-to-top"
    type="button"
    aria-label="Back to top"
    title="Back to top"
    onclick={scrollToTop}
  >
    <svg
      width="23"
      height="23"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      stroke-width="2"
      stroke-linecap="round"
      stroke-linejoin="round"
      aria-hidden="true"
    >
      <path d="m6 15 6-6 6 6"/>
    </svg>
  </button>
{/if}

<style>
  .anchor {
    display: none;
  }

  .back-to-top {
    position: fixed;
    right: max(24px, env(safe-area-inset-right));
    bottom: max(24px, env(safe-area-inset-bottom));
    z-index: 40;

    display: grid;
    place-items: center;

    width: 46px;
    height: 46px;
    padding: 0;

    border: 1px solid var(--line-strong);
    border-radius: 50%;

    background: rgba(17, 17, 19, 0.92);
    backdrop-filter: blur(10px);
    color: var(--fg);

    box-shadow: 0 4px 20px #0006;
    cursor: pointer;

    animation: appear 0.2s ease-out;
    transition:
      background 0.2s,
      border-color 0.2s,
      transform 0.2s;
  }

  .back-to-top:hover {
    background: var(--red-deep);
    border-color: var(--red);
    transform: translateY(-3px);
  }

  .back-to-top:focus-visible {
    outline: 2px solid var(--red);
    outline-offset: 4px;
  }

  @keyframes appear {
    from {
      opacity: 0;
      transform: translateY(8px);
    }

    to {
      opacity: 1;
      transform: translateY(0);
    }
  }

  @media (max-width: 600px) {
    .back-to-top {
      width: 42px;
      height: 42px;
      right: max(16px, env(safe-area-inset-right));
      bottom: max(20px, env(safe-area-inset-bottom));
    }
  }

  @media (prefers-reduced-motion: reduce) {
    .back-to-top {
      animation: none;
      transition: none;
    }
  }
</style>
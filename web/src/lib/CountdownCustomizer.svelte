<script lang="ts">
  import { releaseTarget } from './phases';

  let {
    releaseDate,
    value,
    onsave,
    onclose,
  }: {
    releaseDate: string;
    value: string | null;
    onsave: (value: string | null) => void;
    onclose: () => void;
  } = $props();

  function localDateTime(timestamp: number): string {
    const d = new Date(timestamp);
    const pad = (n: number) => String(n).padStart(2, '0');

    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
  }

  let draft = $state('');
  let error = $state('');

  $effect(() => {
    draft = localDateTime(
      value ? Date.parse(value) : releaseTarget(releaseDate)
    );
  });

  const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;

  function save() {
    const timestamp = new Date(draft).getTime();

    if (!draft || !Number.isFinite(timestamp)) {
      error = 'Please enter a valid date and time.';
      return;
    }

    if (timestamp <= Date.now()) {
      error = 'Please choose a future date and time.';
      return;
    }

    if (localDateTime(timestamp) !== draft) {
      error = 'This time is not valid in your local timezone.';
      return;
    }

    onsave(new Date(timestamp).toISOString());
  }
</script>

<div class="settings">
  <h3>Your Doomsday Countdown</h3>

  <p class="description">
    Count down to your personal screening of Avengers: Doomsday.
  </p>

  <label for="screening-time">Screening date and time</label>

  <input
    id="screening-time"
    type="datetime-local"
    bind:value={draft}
    onchange={() => error = ''}
  />

  <p class="timezone">Local timezone: {timezone}</p>

  <div class="note">
    This countdown applies to all Marvel universes.
    Your theatrical release date remains unchanged.
  </div>

  {#if error}
    <p class="error" role="alert">{error}</p>
  {/if}

  <footer>
    <button
      type="button"
      class="btn"
      onclick={() => onsave(null)}
    >Reset to default</button>

    <div class="actions">
      <button class="btn" onclick={onclose}>Cancel</button>

      <button class="btn save" onclick={save}>
        Save Countdown
      </button>
    </div>
  </footer>
</div>

<style>
  .settings {
    display: grid;
    gap: 14px;
    padding-top: 8px;
  }

  h3 {
    margin: 0;
    font: 800 25px var(--display);
    text-transform: uppercase;
    color: var(--doom);
  }

  .description, .timezone {
    margin: 0;
    color: var(--muted);
    font-size: 13px;
  }

  label {
    font-size: 13px;
    font-weight: 700;
  }

  input {
    width: 100%;
    min-width: 0;
    padding: 13px;
    border: 1px solid var(--line-strong);
    border-radius: 6px;
    background: var(--ink);
    color: var(--fg);
    color-scheme: dark;
    font: inherit;
  }

  .note {
    padding: 12px;
    border-left: 2px solid var(--doom);
    background: rgba(92, 227, 154, 0.05);
    color: var(--muted);
    font-size: 12px;
  }

  .error {
    color: var(--danger);
    font-size: 13px;
  }

  footer, .actions {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 8px;
  }

  footer {
    justify-content: space-between;
    border-top: 1px solid var(--line);
    padding-top: 16px;
    margin-top: 8px;
  }

  footer .btn {
    min-height: 38px;
    padding: 0 14px;
    font-size: 14px;
  }

  .save {
    background: var(--doom-deep);
    border-color: var(--doom);
    color: var(--doom);
  }

  @media (max-width: 600px) {
    .actions {
      width: 100%;
    }

    .actions .btn {
      flex: 1;
    }
  }
</style>
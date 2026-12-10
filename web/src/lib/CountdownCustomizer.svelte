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

  let year = $state(2026);
  let month = $state(12);
  let day = $state(18);
  let hour = $state(1);
  let minute = $state(45);
  let period = $state('PM');
  let error = $state('');

  const months = [
    'January', 'February', 'March', 'April',
    'May', 'June', 'July', 'August',
    'September', 'October', 'November', 'December'
  ];

  const pad = (n: number) => String(n).padStart(2, '0');

  $effect(() => {
    const timestamp = value
      ? Date.parse(value)
      : releaseTarget(releaseDate);

    const d = new Date(
      Number.isFinite(timestamp)
        ? timestamp
        : releaseTarget(releaseDate)
    );

    year = d.getFullYear();
    month = d.getMonth() + 1;
    day = d.getDate();
    hour = d.getHours() % 12 || 12;
    minute = d.getMinutes();
    period = d.getHours() >= 12 ? 'PM' : 'AM';
  });

  function adjust(
    field: 'day' | 'month' | 'year' | 'hour' | 'minute' | 'period',
    delta: number
  ) {
    switch (field) {
      case 'day': {
        const max = new Date(year, month, 0).getDate();
        day = (day - 1 + delta + max) % max + 1;
        break;
      }
      case 'month':
        month = (month - 1 + delta + 12) % 12 + 1;
        break;
      case 'year':
        year = Math.max(1900, Math.min(9999, year + delta));
        break;
      case 'hour':
        hour = (hour - 1 + delta + 12) % 12 + 1;
        break;
      case 'minute':
        minute = (minute + delta + 60) % 60;
        break;
      case 'period':
        period = period === 'AM' ? 'PM' : 'AM';
        break;
    }

    day = Math.min(day, new Date(year, month, 0).getDate());
    error = '';
  }

  const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;

  function save() {
    const hour24 = hour % 12 + (period === 'PM' ? 12 : 0);
    const draft = `${year}-${pad(month)}-${pad(day)}T${pad(hour24)}:${pad(minute)}`;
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

  <div class="field-heading">Screening date</div>

  <div class="picker-grid">
    {#each [
      { field: 'day' as const, label: 'Day', display: String(day) },
      { field: 'month' as const, label: 'Month', display: months[month - 1].slice(0, 3) },
      { field: 'year' as const, label: 'Year', display: String(year) }
    ] as item (item.field)}
      <div class="stepper" role="group" aria-label={item.label}>
        <span class="stepper-label">{item.label}</span>
        <button
          type="button"
          aria-label={'Increase ' + item.label}
          onclick={() => adjust(item.field, 1)}
        >&#9650;</button>
        <strong aria-live="polite">{item.display}</strong>
        <button
          type="button"
          aria-label={'Decrease ' + item.label}
          onclick={() => adjust(item.field, -1)}
        >&#9660;</button>
      </div>
    {/each}
  </div>

  <div class="field-heading">Screening time</div>

  <div class="picker-grid">
    {#each [
      { field: 'hour' as const, label: 'Hour', display: pad(hour) },
      { field: 'minute' as const, label: 'Minute', display: pad(minute) },
      { field: 'period' as const, label: 'AM / PM', display: period }
    ] as item (item.field)}
      <div class="stepper" role="group" aria-label={item.label}>
        <span class="stepper-label">{item.label}</span>
        <button
          type="button"
          aria-label={'Increase ' + item.label}
          onclick={() => adjust(item.field, 1)}
        >&#9650;</button>
        <strong aria-live="polite">{item.display}</strong>
        <button
          type="button"
          aria-label={'Decrease ' + item.label}
          onclick={() => adjust(item.field, -1)}
        >&#9660;</button>
      </div>
    {/each}
  </div>

  <div class="screening-preview">
    <span>Your screening</span>
    <strong>
      {day} {months[month - 1]} {year}
      &middot; {hour}:{pad(minute)} {period}
    </strong>
  </div>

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

  .field-heading {
    font-size: 13px;
    font-weight: 700;
  }

  .picker-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 10px;
  }



  .screening-preview {
    display: grid;
    gap: 6px;
    padding: 14px;
    border: 1px solid var(--doom);
    border-radius: 8px;
    background: rgba(92, 227, 154, 0.06);
    color: var(--doom);
  }

  .screening-preview span {
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: 0.1em;
  }

  .screening-preview strong {
    font-size: 17px;
  }


  .stepper {
    display: grid;
    justify-items: center;
    gap: 6px;
    min-width: 0;
    padding: 10px;
    border: 1px solid var(--line-strong);
    border-radius: 8px;
    background: var(--ink);
  }

  .stepper-label {
    color: var(--muted);
    font-size: 12px;
    font-weight: 700;
  }

  .stepper strong {
    font-size: 24px;
    font-variant-numeric: tabular-nums;
    padding: 3px 0;
    color: var(--fg);
  }

  .stepper button {
    width: 100%;
    min-height: 36px;
    border: 1px solid var(--line);
    border-radius: 5px;
    background: var(--ink-3);
    color: var(--fg);
    cursor: pointer;
    touch-action: manipulation;
  }

  .stepper button:hover {
    border-color: var(--doom);
    color: var(--doom);
  }

  .stepper button:focus-visible {
    outline: 2px solid var(--doom);
    outline-offset: 2px;
  }

  .stepper button:active {
    background: var(--doom-deep);
  }

</style>
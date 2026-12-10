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

  const currentYear = new Date().getFullYear();

  const years = $derived(
    Array.from(
      { length: Math.max(currentYear + 10, year) - Math.min(currentYear, year) + 1 },
      (_, i) => Math.min(currentYear, year) + i
    )
  );

  const daysInMonth = $derived(
    new Date(year, month, 0).getDate()
  );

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

  function dateChanged() {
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
    <label>
      Day
      <select bind:value={day} onchange={() => error = ''}>
        {#each Array.from({ length: daysInMonth }, (_, i) => i + 1) as d}
          <option value={d}>{d}</option>
        {/each}
      </select>
    </label>

    <label>
      Month
      <select bind:value={month} onchange={dateChanged}>
        {#each months as name, i}
          <option value={i + 1}>{name}</option>
        {/each}
      </select>
    </label>

    <label>
      Year
      <select bind:value={year} onchange={dateChanged}>
        {#each years as y}
          <option value={y}>{y}</option>
        {/each}
      </select>
    </label>
  </div>

  <div class="field-heading">Screening time</div>

  <div class="picker-grid">
    <label>
      Hour
      <select bind:value={hour} onchange={() => error = ''}>
        {#each Array.from({ length: 12 }, (_, i) => i + 1) as h}
          <option value={h}>{pad(h)}</option>
        {/each}
      </select>
    </label>

    <label>
      Minute
      <select bind:value={minute} onchange={() => error = ''}>
        {#each Array.from({ length: 60 }, (_, i) => i) as m}
          <option value={m}>{pad(m)}</option>
        {/each}
      </select>
    </label>

    <label>
      AM / PM
      <select bind:value={period} onchange={() => error = ''}>
        <option value="AM">AM</option>
        <option value="PM">PM</option>
      </select>
    </label>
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

  label {
    font-size: 13px;
    font-weight: 700;
  }

  select {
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

  .field-heading {
    font-size: 13px;
    font-weight: 700;
  }

  .picker-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 10px;
  }

  .picker-grid label {
    display: grid;
    gap: 6px;
    min-width: 0;
    color: var(--muted);
    font-size: 12px;
  }

  .picker-grid select {
    box-sizing: border-box;
    padding: 10px 8px;
    font-size: 14px;
    cursor: pointer;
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

</style>
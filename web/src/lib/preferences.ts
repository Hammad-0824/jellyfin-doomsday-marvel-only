import { serverBase } from './api';

function preferenceKey(userId: string, setting: string): string {
  return [
    'doomsday_preferences_v1',
    encodeURIComponent(serverBase.replace(/\/$/, '')),
    encodeURIComponent(userId),
    setting,
  ].join(':');
}

export function readExclusions(
  userId: string,
  packId: string
): string[] {
  try {
    const raw = localStorage.getItem(
      preferenceKey(userId, `excluded:${packId}`)
    );

    const value: unknown = JSON.parse(raw ?? '[]');

    if (!Array.isArray(value)) return [];

    return [...new Set(
      value.filter((key): key is string =>
        typeof key === 'string' && key.length > 0
      )
    )];
  } catch {
    return [];
  }
}

export function saveExclusions(
  userId: string,
  packId: string,
  keys: string[]
): void {
  try {
    localStorage.setItem(
      preferenceKey(userId, `excluded:${packId}`),
      JSON.stringify([...new Set(keys)])
    );
  } catch {
    /* Preferences remain available in memory. */
  }
}

export function readCountdown(userId: string): string | null {
  try {
    const value = localStorage.getItem(
      preferenceKey(userId, 'countdown')
    );

    return value && Number.isFinite(Date.parse(value))
      ? value
      : null;
  } catch {
    return null;
  }
}

export function saveCountdown(
  userId: string,
  value: string | null
): void {
  try {
    const key = preferenceKey(userId, 'countdown');

    if (value === null) {
      localStorage.removeItem(key);
    } else if (Number.isFinite(Date.parse(value))) {
      localStorage.setItem(key, value);
    }
  } catch {
    /* Ignore unavailable storage. */
  }
}

export type CollectionPreferences = Record<string, boolean>;

export function readCollections(
  userId: string,
  packId: string
): CollectionPreferences {
  try {
    const raw = localStorage.getItem(
      preferenceKey(userId, `collections:${packId}`)
    );

    const value: unknown = JSON.parse(raw ?? '{}');

    if (!value || typeof value !== 'object' || Array.isArray(value)) {
      return {};
    }

    return Object.fromEntries(
      Object.entries(value).filter(
        ([key, enabled]) =>
          /^[a-z0-9-]+$/.test(key) &&
          typeof enabled === 'boolean'
      )
    );
  } catch {
    return {};
  }
}

export function saveCollections(
  userId: string,
  packId: string,
  preferences: CollectionPreferences
): void {
  try {
    localStorage.setItem(
      preferenceKey(userId, `collections:${packId}`),
      JSON.stringify(preferences)
    );
  } catch {
    /* Preferences remain available in memory. */
  }
}

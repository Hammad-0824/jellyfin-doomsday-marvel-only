import { serverBase, type PreferenceSettings } from './api';
import {
  readCountdown,
  readExclusions,
  readCollections
} from './preferences';

const PACK_IDS = [
  'mcu',
  'spiderman',
  'xmen',
  'fantastic-four',
  'ssu',
  'animation'
];

const OPTIONAL_UNIVERSES: Record<string, string> = {
  'fantastic-four': 'doomsday_enable_f4',
  'ssu': 'doomsday_enable_ssu',
  'animation': 'doomsday_enable_animation'
};

function readLocal(key: string): string | null {
  try {
    return localStorage.getItem(key);
  } catch {
    return null;
  }
}

function canMigrateLegacy(userId: string): boolean {
  const key = [
    'doomsday_legacy_migration_owner',
    encodeURIComponent(serverBase.replace(/\/$/, ''))
  ].join(':');

  try {
    const owner = localStorage.getItem(key);

    if (owner !== null) return owner === userId;

    localStorage.setItem(key, userId);
    return true;
  } catch {
    return false;
  }
}

function validIdentifier(value: string): boolean {
  return /^[a-z0-9-]{1,100}$/.test(value);
}

export function collectLocalPreferences(
  userId: string
): PreferenceSettings {
  const migrateLegacy = canMigrateLegacy(userId);

  const selectedPack = migrateLegacy
    ? readLocal('doomsday_pack') ?? 'mcu'
    : 'mcu';

  const selectedRoute = migrateLegacy
    ? readLocal('doomsday_route') ?? 'release'
    : 'release';

  const settings: PreferenceSettings = {
    selectedPack: validIdentifier(selectedPack)
      ? selectedPack : 'mcu',

    selectedRoute: validIdentifier(selectedRoute)
      ? selectedRoute : 'release',

    includeLegacy: migrateLegacy
      && readLocal('doomsday_legacy') === 'true',

    countdown: readCountdown(userId)
  };

  for (const [id, key] of Object.entries(OPTIONAL_UNIVERSES)) {
    settings[`universe:${id}`] =
      migrateLegacy && readLocal(key) === 'true';
  }

  for (const id of PACK_IDS) {
    settings[`excluded:${id}`] =
      readExclusions(userId, id)
        .filter(validIdentifier)
        .slice(0, 1000);

    settings[`collections:${id}`] =
      Object.fromEntries(
        Object.entries(readCollections(userId, id))
          .filter(([key]) => validIdentifier(key))
          .slice(0, 100)
      );
  }

  return settings;
}

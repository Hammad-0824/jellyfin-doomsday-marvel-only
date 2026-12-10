import {
  preferenceApi,
  serverBase,
  type PreferenceSettings,
  type ServerPreferences
} from './api';

import { collectLocalPreferences } from './preferenceMigration';

export class PreferenceSync {
  private pending: PreferenceSettings = {};
  private queue: Promise<void> = Promise.resolve();
  private current: ServerPreferences | null = null;
  private disposed = false;
  private generation = 0;
  private initialized = false;
  private readonly storageKey: string;

  constructor(
    private readonly token: string,
    private readonly userId: string
  ) {
    this.storageKey = [
      'doomsday_pending_preferences_v1',
      encodeURIComponent(serverBase.replace(/\/$/, '')),
      encodeURIComponent(userId)
    ].join(':');

    try {
      const raw = localStorage.getItem(this.storageKey);
      const value = JSON.parse(raw ?? '{}');

      if (value && typeof value === 'object'
          && !Array.isArray(value)) {
        this.pending = value;
      }
    } catch {
      this.pending = {};
    }
  }

  private savePending(): void {
    try {
      if (this.hasPendingChanges) {
        localStorage.setItem(
          this.storageKey,
          JSON.stringify(this.pending)
        );
      } else {
        localStorage.removeItem(this.storageKey);
      }
    } catch {
      // Fall back to in-memory storage.
    }
  }

  get revision(): number {
    return this.current?.Revision ?? -1;
  }

  get hasPendingChanges(): boolean {
    return Object.keys(this.pending).length > 0;
  }

  private async ensureInitialized(): Promise<void> {
    if (this.initialized) return;

    const existing = await preferenceApi.get(this.token);

    const result = existing ??
      await preferenceApi.initialize(
        this.token,
        collectLocalPreferences(this.userId)
      );

    if (this.disposed) {
      throw new Error('Preference session is closed.');
    }

    this.current = result;
    this.initialized = true;
  }

  async initialize(): Promise<ServerPreferences> {
    await this.flush();

    if (!this.current || this.disposed) {
      throw new Error('Preference initialization failed.');
    }

    return this.current;
  }

  update(settings: PreferenceSettings): Promise<void> {
    if (this.disposed) {
      return Promise.reject(
        new Error('Preference session is closed.')
      );
    }

    this.generation++;

    this.pending = {
      ...this.pending,
      ...JSON.parse(JSON.stringify(settings))
    };

    this.savePending();

    return this.flush();
  }

  flush(): Promise<void> {
    const operation = this.queue.then(async () => {
      if (this.disposed) return;

      await this.ensureInitialized();

      if (this.disposed || !this.hasPendingChanges) return;

      const changes = { ...this.pending };

      const result = await preferenceApi.update(
        this.token,
        changes
      );

      if (this.disposed) return;

      this.current = result;

      for (const [key, value] of Object.entries(changes)) {
        if (
          JSON.stringify(this.pending[key]) ===
          JSON.stringify(value)
        ) {
          delete this.pending[key];
        }
      }

      this.savePending();
    });

    this.queue = operation.catch(() => {});
    return operation;
  }

  async refresh(): Promise<ServerPreferences | null> {
    await this.flush();

    if (this.disposed) return null;

    const generation = this.generation;
    const result = await preferenceApi.get(this.token);

    if (
      this.disposed ||
      generation !== this.generation ||
      this.hasPendingChanges
    ) {
      return null;
    }

    if (!result) {
      this.initialized = false;
      this.current = null;
      throw new Error('Server preferences are unavailable.');
    }

    if (result.Revision < this.revision) {
      return null;
    }

    this.current = result;
    return result;
  }

  dispose(): void {
    this.disposed = true;
    this.savePending();
    this.current = null;
  }
}

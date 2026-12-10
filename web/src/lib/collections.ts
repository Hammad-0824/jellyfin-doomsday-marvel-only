import type { NodeState, PackCollection } from './types';
import type { CollectionPreferences } from './preferences';

export function collectionEnabled(
  collection: PackCollection,
  preferences: CollectionPreferences
): boolean {
  return preferences[collection.Id] ?? collection.DefaultEnabled;
}

export function effectiveExclusions(
  nodes: readonly NodeState[],
  excludedKeys: readonly string[],
  collections: readonly PackCollection[],
  preferences: CollectionPreferences
): string[] {
  const excluded = new Set(excludedKeys);

  const disabled = new Set(
    collections
      .filter(collection => !collectionEnabled(collection, preferences))
      .map(collection => collection.Id)
  );

  return nodes
    .filter(node =>
      excluded.has(node.Key) ||
      node.Collections?.some(id => disabled.has(id))
    )
    .map(node => node.Key);
}

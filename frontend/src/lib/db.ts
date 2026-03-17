import Dexie, { type EntityTable } from 'dexie';

export interface GRNDraft {
    localId: string;
    projectId: string;
    supplierId: string;
    createdAt: string;
    syncStatus: 'pending' | 'synced' | 'conflict' | 'error';
    payload: Record<string, unknown>;
}

export interface IssueDraft {
    localId: string;
    projectId: string;
    materialId: string;
    createdAt: string;
    syncStatus: 'pending' | 'synced' | 'conflict' | 'error';
    payload: Record<string, unknown>;
}

export interface DailyLogDraft {
    localId: string;
    projectId: string;
    logDate: string;
    createdAt: string;
    syncStatus: 'pending' | 'synced' | 'conflict' | 'error';
    payload: Record<string, unknown>;
}

export interface SyncQueueItem {
    localId: string;
    entityType: 'GRN' | 'MaterialIssue' | 'DailyLog';
    projectId: string;
    createdAt: string;
    syncStatus: 'pending' | 'synced' | 'conflict' | 'error';
    payload: Record<string, unknown>;
}

export interface LookupCacheItem {
    key: string;
    data: unknown;
    cachedAt: string;
    expiresAt: string;
}

class AppDB extends Dexie {
    grnDrafts!: EntityTable<GRNDraft, 'localId'>;
    issueDrafts!: EntityTable<IssueDraft, 'localId'>;
    dailyLogDrafts!: EntityTable<DailyLogDraft, 'localId'>;
    syncQueue!: EntityTable<SyncQueueItem, 'localId'>;
    lookupCache!: EntityTable<LookupCacheItem, 'key'>;

    constructor() {
        super('ConstructionMRPDB');
        this.version(1).stores({
            grnDrafts: 'localId, projectId, syncStatus, createdAt',
            issueDrafts: 'localId, projectId, materialId, syncStatus, createdAt',
            dailyLogDrafts: 'localId, projectId, logDate, syncStatus, createdAt',
            syncQueue: 'localId, entityType, syncStatus, createdAt',
            lookupCache: 'key, expiresAt',
        });
    }
}

export const db = new AppDB();

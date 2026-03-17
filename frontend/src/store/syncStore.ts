import { create } from 'zustand';
import { db } from '@/lib/db';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

interface SyncStore {
    pendingCount: number;
    isSyncing: boolean;
    lastSyncAt: Date | null;
    isOnline: boolean;
    syncAll: () => Promise<void>;
    updatePendingCount: () => Promise<void>;
    setOnlineStatus: (online: boolean) => void;
}

export const useSyncStore = create<SyncStore>((set, get) => ({
    pendingCount: 0,
    isSyncing: false,
    lastSyncAt: null,
    isOnline: navigator.onLine,

    setOnlineStatus: (online: boolean) => {
        set({ isOnline: online });
        if (online) void get().syncAll();
    },

    updatePendingCount: async () => {
        const grn = await db.grnDrafts.where('syncStatus').equals('pending').count();
        const issues = await db.issueDrafts.where('syncStatus').equals('pending').count();
        const logs = await db.dailyLogDrafts.where('syncStatus').equals('pending').count();
        set({ pendingCount: grn + issues + logs });
    },

    syncAll: async () => {
        if (get().isSyncing || !get().isOnline) return;
        set({ isSyncing: true });

        try {
            const [grnDrafts, issueDrafts, logDrafts] = await Promise.all([
                db.grnDrafts.where('syncStatus').equals('pending').toArray(),
                db.issueDrafts.where('syncStatus').equals('pending').toArray(),
                db.dailyLogDrafts.where('syncStatus').equals('pending').toArray(),
            ]);

            const records = [
                ...grnDrafts.map((d) => ({ ...d, entityType: 'GRN' as const })),
                ...issueDrafts.map((d) => ({ ...d, entityType: 'MaterialIssue' as const })),
                ...logDrafts.map((d) => ({ ...d, entityType: 'DailyLog' as const })),
            ].sort((a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime());

            if (records.length === 0) {
                set({ isSyncing: false, lastSyncAt: new Date() });
                return;
            }

            const response = await apiClient.post('/api/v1/sync/push', { records });
            const { processed, conflicts, errors } = response.data.data;

            // Mark processed as synced
            for (const { localId } of processed) {
                await db.grnDrafts.update(localId, { syncStatus: 'synced' });
                await db.issueDrafts.update(localId, { syncStatus: 'synced' });
                await db.dailyLogDrafts.update(localId, { syncStatus: 'synced' });
            }

            // Mark conflicts
            for (const { localId } of conflicts) {
                await db.grnDrafts.update(localId, { syncStatus: 'conflict' });
                await db.issueDrafts.update(localId, { syncStatus: 'conflict' });
                await db.dailyLogDrafts.update(localId, { syncStatus: 'conflict' });
            }

            if (processed.length > 0) toast.success(`Synced ${processed.length} record(s)`);
            if (conflicts.length > 0) toast.warning(`${conflicts.length} conflict(s) need review`);
            if (errors.length > 0) toast.error(`${errors.length} sync error(s)`);

            set({ lastSyncAt: new Date() });
        } catch (err) {
            console.error('Sync failed:', err);
        } finally {
            set({ isSyncing: false });
            await get().updatePendingCount();
        }
    },
}));

// Online/offline listeners
if (typeof window !== 'undefined') {
    window.addEventListener('online', () => useSyncStore.getState().setOnlineStatus(true));
    window.addEventListener('offline', () => useSyncStore.getState().setOnlineStatus(false));
}

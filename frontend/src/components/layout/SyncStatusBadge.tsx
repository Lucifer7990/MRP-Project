import { useSyncStore } from '@/store/syncStore';
import { useEffect } from 'react';

export function SyncStatusBadge() {
    const { pendingCount, isSyncing, isOnline, updatePendingCount } = useSyncStore();

    useEffect(() => {
        void updatePendingCount();
    }, [updatePendingCount]);

    if (!isOnline) {
        return (
            <div className="flex items-center gap-2 px-3 py-1.5 bg-amber-900/50 border border-amber-700 rounded-full text-xs text-amber-300">
                <span className="w-2 h-2 bg-amber-400 rounded-full animate-pulse" />
                Offline {pendingCount > 0 ? `· ${pendingCount} pending` : ''}
            </div>
        );
    }

    if (isSyncing) {
        return (
            <div className="flex items-center gap-2 px-3 py-1.5 bg-blue-900/50 border border-blue-700 rounded-full text-xs text-blue-300">
                <svg className="w-3 h-3 animate-spin" fill="none" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
                Syncing...
            </div>
        );
    }

    if (pendingCount > 0) {
        return (
            <div className="flex items-center gap-2 px-3 py-1.5 bg-orange-900/50 border border-orange-700 rounded-full text-xs text-orange-300">
                <span className="w-2 h-2 bg-orange-400 rounded-full" />
                {pendingCount} pending
            </div>
        );
    }

    return (
        <div className="flex items-center gap-2 px-3 py-1.5 bg-green-900/50 border border-green-700 rounded-full text-xs text-green-300">
            <span className="w-2 h-2 bg-green-400 rounded-full" />
            Online
        </div>
    );
}

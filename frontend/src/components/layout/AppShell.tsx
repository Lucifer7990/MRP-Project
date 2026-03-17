import { Outlet } from 'react-router-dom';
import { Sidebar } from './Sidebar';
import { SyncStatusBadge } from './SyncStatusBadge';
import { useAuthStore } from '@/store/authStore';

export function AppShell() {
    const { user } = useAuthStore();

    return (
        <div className="flex min-h-screen bg-slate-950">
            <Sidebar />

            {/* Main content area */}
            <div className="flex-1 flex flex-col" style={{ marginLeft: 'var(--sidebar-width)' }}>
                {/* Topbar */}
                <header className="h-16 bg-slate-900/80 backdrop-blur-sm border-b border-slate-800 flex items-center justify-between px-6 sticky top-0 z-20">
                    <div className="flex items-center gap-2 text-sm text-slate-400">
                        <span>Welcome,</span>
                        <span className="text-white font-medium">{user?.fullName}</span>
                    </div>
                    <div className="flex items-center gap-4">
                        <SyncStatusBadge />
                        {/* Notifications placeholder */}
                        <button className="text-slate-400 hover:text-white transition-colors p-1 rounded-lg hover:bg-slate-800">
                            <svg className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2}
                                    d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
                            </svg>
                        </button>
                    </div>
                </header>

                {/* Page content */}
                <main className="flex-1 p-6 overflow-auto">
                    <Outlet />
                </main>
            </div>
        </div>
    );
}

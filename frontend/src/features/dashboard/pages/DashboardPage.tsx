export function DashboardPage() {
    return (
        <div className="space-y-6 fade-in">
            {/* Header */}
            <div>
                <h1 className="text-2xl font-bold text-white">Executive Dashboard</h1>
                <p className="text-slate-400 text-sm mt-1">Overview of all your construction projects</p>
            </div>

            {/* KPI Strip */}
            <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
                {[
                    { label: 'Active Projects', value: '0', color: 'from-blue-600 to-blue-700', icon: '🏗️' },
                    { label: 'Total Contract Value', value: '₹0', color: 'from-emerald-600 to-emerald-700', icon: '💰' },
                    { label: 'Pending Bills', value: '0', color: 'from-amber-600 to-amber-700', icon: '📄' },
                    { label: 'Low Stock Alerts', value: '0', color: 'from-red-600 to-red-700', icon: '⚠️' },
                ].map((kpi) => (
                    <div key={kpi.label} className="glass-card p-5">
                        <div className="flex items-start justify-between mb-3">
                            <div className={`w-10 h-10 rounded-xl bg-gradient-to-br ${kpi.color} flex items-center justify-center text-lg`}>
                                {kpi.icon}
                            </div>
                        </div>
                        <div className="text-2xl font-bold text-white">{kpi.value}</div>
                        <div className="text-xs text-slate-400 mt-1">{kpi.label}</div>
                    </div>
                ))}
            </div>

            {/* Projects placeholder */}
            <div className="glass-card p-6">
                <h2 className="text-lg font-semibold text-white mb-4">Projects Overview</h2>
                <div className="flex items-center justify-center h-32 border-2 border-dashed border-slate-700 rounded-xl text-slate-500 text-sm">
                    No projects yet. Create your first project to get started.
                </div>
            </div>

            {/* Quick actions */}
            <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                {[
                    { label: 'New Project', icon: '➕', path: '/projects' },
                    { label: 'Create GRN', icon: '📦', path: '/grn' },
                    { label: 'RA Bill', icon: '🧾', path: '/ra-bills' },
                    { label: 'Daily Log', icon: '📝', path: '/grn' },
                ].map((action) => (
                    <button
                        key={action.label}
                        onClick={() => window.location.href = action.path}
                        className="glass-card p-4 text-left hover:border-blue-700 transition-all duration-200 hover:shadow-lg group"
                    >
                        <div className="text-2xl mb-2">{action.icon}</div>
                        <div className="text-sm font-medium text-slate-300 group-hover:text-white transition-colors">
                            {action.label}
                        </div>
                    </button>
                ))}
            </div>
        </div>
    );
}

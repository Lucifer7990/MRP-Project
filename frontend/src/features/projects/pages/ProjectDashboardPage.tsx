import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ArrowLeft, Building2, MapPin, Calendar, FileText } from 'lucide-react';
import { useProject } from '../api';
import { ProjectStatus } from '../types';
import { BOQDataGrid } from '../components/BOQDataGrid';

export function ProjectDashboardPage() {
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const { data: project, isLoading, error } = useProject(id);
    const [activeTab, setActiveTab] = useState<'overview' | 'boq'>('overview');

    if (isLoading) {
        return (
            <div className="p-6 max-w-7xl mx-auto space-y-6 animate-pulse">
                <div className="h-20 bg-slate-800/50 rounded-xl mb-6"></div>
                <div className="grid grid-cols-3 gap-6">
                    <div className="h-32 bg-slate-800/50 rounded-xl col-span-2"></div>
                    <div className="h-32 bg-slate-800/50 rounded-xl"></div>
                </div>
            </div>
        );
    }

    if (error || !project) {
        return (
            <div className="p-6 max-w-7xl mx-auto text-center py-20">
                <h3 className="text-xl font-bold text-slate-100">Project Not Found</h3>
                <p className="text-slate-400 mt-2 mb-6">The project you are looking for does not exist or you lack permission.</p>
                <button
                    onClick={() => navigate('/projects')}
                    className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg font-medium inline-flex items-center gap-2"
                >
                    <ArrowLeft className="w-4 h-4" />
                    Back to Projects
                </button>
            </div>
        );
    }

    const StatusBadge = ({ status }: { status: ProjectStatus }) => {
        const config = {
            [ProjectStatus.Active]: { color: 'bg-emerald-500/10 text-emerald-400 border-emerald-500/20', label: 'Active' },
            [ProjectStatus.OnHold]: { color: 'bg-amber-500/10 text-amber-400 border-amber-500/20', label: 'On Hold' },
            [ProjectStatus.Completed]: { color: 'bg-blue-500/10 text-blue-400 border-blue-500/20', label: 'Completed' },
            [ProjectStatus.Cancelled]: { color: 'bg-red-500/10 text-red-400 border-red-500/20', label: 'Cancelled' },
        }[status] || { color: 'bg-slate-500/10 text-slate-400', label: 'Unknown' };

        return (
            <span className={`px-3 py-1 rounded-full text-xs font-medium border ${config.color}`}>
                {config.label}
            </span>
        );
    };

    return (
        <div className="p-6 max-w-7xl mx-auto space-y-6">
            {/* Header Area */}
            <div className="bg-slate-900 border border-slate-800 rounded-xl p-6 shadow-sm">
                <div className="flex items-start justify-between">
                    <div className="flex items-start gap-4">
                        <button
                            onClick={() => navigate('/projects')}
                            className="mt-1 p-1.5 hover:bg-slate-800 rounded-lg text-slate-400 transition-colors tooltip"
                            title="Back to Projects"
                        >
                            <ArrowLeft className="w-5 h-5 flex-shrink-0" />
                        </button>
                        <div>
                            <div className="flex items-center gap-3">
                                <h1 className="text-2xl font-bold text-slate-100">{project.name}</h1>
                                <StatusBadge status={project.status} />
                            </div>
                            <p className="text-slate-400 font-medium mt-1">{project.clientName}</p>
                            
                            <div className="flex flex-wrap items-center gap-x-6 gap-y-2 mt-4 text-sm text-slate-500">
                                {project.code && (
                                    <div className="flex items-center gap-1.5">
                                        <FileText className="w-4 h-4" />
                                        <span className="font-mono">{project.code}</span>
                                    </div>
                                )}
                                {project.location && (
                                    <div className="flex items-center gap-1.5">
                                        <MapPin className="w-4 h-4" />
                                        <span>{project.location}</span>
                                    </div>
                                )}
                                <div className="flex items-center gap-1.5">
                                    <Calendar className="w-4 h-4" />
                                    <span>
                                        {new Date(project.startDate).toLocaleDateString()} 
                                        {project.endDate ? ` - ${new Date(project.endDate).toLocaleDateString()}` : ' - Ongoing'}
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            {/* Navigation Tabs */}
            <div className="border-b border-slate-800">
                <nav className="flex gap-6 px-2">
                    <button
                        onClick={() => setActiveTab('overview')}
                        className={`pb-4 pt-2 px-1 border-b-2 font-medium text-sm transition-colors ${
                            activeTab === 'overview'
                                ? 'border-blue-500 text-blue-400'
                                : 'border-transparent text-slate-400 hover:text-slate-200 hover:border-slate-700'
                        }`}
                    >
                        Overview
                    </button>
                    <button
                        onClick={() => setActiveTab('boq')}
                        className={`pb-4 pt-2 px-1 border-b-2 font-medium text-sm transition-colors ${
                            activeTab === 'boq'
                                ? 'border-blue-500 text-blue-400'
                                : 'border-transparent text-slate-400 hover:text-slate-200 hover:border-slate-700'
                        }`}
                    >
                        Bill of Quantities (BOQ)
                    </button>
                </nav>
            </div>

            {/* Content Area */}
            {activeTab === 'overview' && (
                <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                    <div className="bg-slate-900 border border-slate-800 rounded-xl p-5 shadow-sm">
                        <h3 className="text-sm font-medium text-slate-400 mb-1">Contract Value</h3>
                        <p className="text-2xl font-bold text-slate-100">₹{project.contractValue.toLocaleString('en-IN')}</p>
                    </div>
                    <div className="bg-slate-900 border border-slate-800 rounded-xl p-5 shadow-sm">
                        <h3 className="text-sm font-medium text-slate-400 mb-1">Total BOQ Items</h3>
                        <p className="text-2xl font-bold text-slate-100">0</p>
                    </div>
                    <div className="bg-slate-900 border border-slate-800 rounded-xl p-5 shadow-sm">
                        <h3 className="text-sm font-medium text-slate-400 mb-1">BOQ Lock Status</h3>
                        {project.isBOQLocked ? (
                            <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium bg-emerald-500/10 text-emerald-400 border border-emerald-500/20">
                                <span className="w-1.5 h-1.5 rounded-full bg-emerald-500"></span>
                                Locked (Active)
                            </span>
                        ) : (
                            <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium bg-amber-500/10 text-amber-400 border border-amber-500/20">
                                <span className="w-1.5 h-1.5 rounded-full bg-amber-500"></span>
                                Unlocked (Draft)
                            </span>
                        )}
                    </div>

                    <div className="md:col-span-3 bg-slate-900 border border-slate-800 rounded-xl p-6">
                        <h3 className="font-semibold text-slate-100 mb-4 flex items-center gap-2">
                            <Building2 className="w-5 h-5 text-slate-500" />
                            Project Description
                        </h3>
                        <p className="text-slate-300 text-sm whitespace-pre-wrap leading-relaxed">
                            {project.description || 'No description provided.'}
                        </p>
                        {project.clientContact && (
                            <div className="mt-6 pt-6 border-t border-slate-800 flex flex-col gap-1">
                                <span className="text-xs font-medium text-slate-500 uppercase tracking-wider">Client Contact Info</span>
                                <span className="text-sm text-slate-300">{project.clientContact}</span>
                            </div>
                        )}
                    </div>
                </div>
            )}

            {activeTab === 'boq' && (
                <BOQDataGrid projectId={project.id} isLocked={project.isBOQLocked} />
            )}
        </div>
    );
}

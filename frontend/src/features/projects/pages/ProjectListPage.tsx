import React, { useState } from 'react';
import { Plus, Building2, MapPin, Calendar, ExternalLink } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { useProjects } from '../api';
import type { Project } from '../types';
import { ProjectStatus } from '../types';
import { ProjectFormModal } from '../components/ProjectFormModal';

export function ProjectListPage() {
    const { data: projects, isLoading } = useProjects();
    const navigate = useNavigate();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingProject, setEditingProject] = useState<Project | null>(null);

    const handleCreateNew = () => {
        setEditingProject(null);
        setIsModalOpen(true);
    };

    const handleEdit = (p: Project) => {
        setEditingProject(p);
        setIsModalOpen(true);
    };

    const StatusBadge = ({ status }: { status: ProjectStatus }) => {
        const config = {
            [ProjectStatus.Active]: { color: 'bg-emerald-500/10 text-emerald-400 border-emerald-500/20', label: 'Active' },
            [ProjectStatus.OnHold]: { color: 'bg-amber-500/10 text-amber-400 border-amber-500/20', label: 'On Hold' },
            [ProjectStatus.Completed]: { color: 'bg-blue-500/10 text-blue-400 border-blue-500/20', label: 'Completed' },
            [ProjectStatus.Cancelled]: { color: 'bg-red-500/10 text-red-400 border-red-500/20', label: 'Cancelled' },
        }[status] || { color: 'bg-slate-500/10 text-slate-400', label: 'Unknown' };

        return (
            <span className={`px-2.5 py-0.5 rounded-full text-xs font-medium border ${config.color}`}>
                {config.label}
            </span>
        );
    };

    return (
        <div className="p-6 max-w-7xl mx-auto space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-bold text-slate-100">Projects</h1>
                    <p className="text-sm text-slate-400 mt-1">Manage construction sites and master data</p>
                </div>
                <button
                    onClick={handleCreateNew}
                    className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg font-medium transition-colors shadow-sm"
                >
                    <Plus className="w-5 h-5" />
                    New Project
                </button>
            </div>

            {isLoading ? (
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 animate-pulse">
                    {[1, 2, 3].map(i => (
                        <div key={i} className="h-48 bg-slate-800/50 rounded-xl border border-slate-800"></div>
                    ))}
                </div>
            ) : projects?.length === 0 ? (
                <div className="text-center py-20 bg-slate-900 border border-slate-800 rounded-xl">
                    <Building2 className="w-12 h-12 text-slate-500 mx-auto mb-4" />
                    <h3 className="text-lg font-medium text-slate-200">No projects found</h3>
                    <p className="text-slate-400 mt-1">Create your first construction project to get started</p>
                    <button
                        onClick={handleCreateNew}
                        className="mt-6 text-blue-400 hover:text-blue-300 font-medium"
                    >
                        + Create Project
                    </button>
                </div>
            ) : (
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                    {projects?.map((project) => (
                        <div 
                            key={project.id} 
                            className="group bg-slate-900 border border-slate-800 rounded-xl p-5 hover:border-slate-700 transition-colors shadow-sm cursor-pointer relative"
                            onClick={() => navigate(`/projects/${project.id}`)}
                        >
                            <div className="flex justify-between items-start mb-4">
                                <div className="space-y-1">
                                    <h3 className="text-lg font-semibold text-slate-100 group-hover:text-blue-400 transition-colors leading-tight">
                                        {project.name}
                                    </h3>
                                    <p className="text-sm text-slate-400 font-medium">{project.clientName}</p>
                                </div>
                                <StatusBadge status={project.status} />
                            </div>

                            <div className="space-y-2 mt-4 text-sm text-slate-400">
                                {project.code && (
                                    <div className="flex justify-between">
                                        <span>Code</span>
                                        <span className="text-slate-300 font-mono">{project.code}</span>
                                    </div>
                                )}
                                <div className="flex justify-between">
                                    <span>Value</span>
                                    <span className="text-slate-300 font-medium">₹{project.contractValue.toLocaleString('en-IN')}</span>
                                </div>
                                
                                <div className="pt-3 mt-3 border-t border-slate-800 space-y-2">
                                    {project.location && (
                                        <div className="flex items-center gap-2">
                                            <MapPin className="w-4 h-4 text-slate-500 flex-shrink-0" />
                                            <span className="truncate">{project.location}</span>
                                        </div>
                                    )}
                                    <div className="flex items-center gap-2">
                                        <Calendar className="w-4 h-4 text-slate-500 flex-shrink-0" />
                                        <span>
                                            {new Date(project.startDate).toLocaleDateString()} 
                                            {project.endDate ? ` - ${new Date(project.endDate).toLocaleDateString()}` : ' - Ongoing'}
                                        </span>
                                    </div>
                                </div>
                            </div>
                            
                            <button 
                                className="absolute bottom-5 right-5 text-slate-500 hover:text-blue-400 opacity-0 group-hover:opacity-100 transition-opacity"
                                onClick={(e) => {
                                    e.stopPropagation();
                                    handleEdit(project);
                                }}
                            >
                                <ExternalLink className="w-5 h-5" />
                            </button>
                        </div>
                    ))}
                </div>
            )}

            <ProjectFormModal 
                isOpen={isModalOpen} 
                onClose={() => setIsModalOpen(false)} 
                project={editingProject} 
            />
        </div>
    );
}

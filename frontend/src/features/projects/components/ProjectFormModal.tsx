import React, { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import { X } from 'lucide-react';
import type { Project, CreateProjectRequest, UpdateProjectRequest } from '../types';
import { ProjectStatus } from '../types';
import { useCreateProject, useUpdateProject } from '../api';

const projectSchema = z.object({
    name: z.string().min(1, 'Project Name is required').max(200),
    clientName: z.string().min(1, 'Client Name is required').max(200),
    clientContact: z.string().optional(),
    location: z.string().optional(),
    startDate: z.string().min(1, 'Start Date is required'),
    endDate: z.string().optional(),
    contractValue: z.number().min(0, 'Contract Value must be non-negative'),
    description: z.string().optional(),
    code: z.string().optional(),
    status: z.nativeEnum(ProjectStatus).optional(),
});

type ProjectFormData = z.infer<typeof projectSchema>;

interface Props {
    isOpen: boolean;
    onClose: () => void;
    project?: Project | null;
}

export function ProjectFormModal({ isOpen, onClose, project }: Props) {
    const createMutation = useCreateProject();
    const updateMutation = useUpdateProject(project?.id ?? '');

    const {
        register,
        handleSubmit,
        reset,
        formState: { errors, isSubmitting },
    } = useForm<ProjectFormData>({
        resolver: zodResolver(projectSchema),
        defaultValues: {
            contractValue: 0,
            status: ProjectStatus.Active,
        },
    });

    useEffect(() => {
        if (project) {
            reset({
                name: project.name,
                clientName: project.clientName,
                clientContact: project.clientContact || '',
                location: project.location || '',
                startDate: project.startDate.split('T')[0],
                endDate: project.endDate ? project.endDate.split('T')[0] : '',
                contractValue: project.contractValue,
                description: project.description || '',
                code: project.code || '',
                status: project.status,
            });
        } else {
            reset({
                name: '',
                clientName: '',
                clientContact: '',
                location: '',
                startDate: new Date().toISOString().split('T')[0],
                endDate: '',
                contractValue: 0,
                description: '',
                code: '',
                status: ProjectStatus.Active,
            });
        }
    }, [project, reset, isOpen]);

    const onSubmit = async (data: ProjectFormData) => {
        try {
            if (project) {
                const request: UpdateProjectRequest = {
                    ...data,
                    status: data.status ?? ProjectStatus.Active,
                };
                await updateMutation.mutateAsync(request);
            } else {
                const request: CreateProjectRequest = {
                    ...data,
                    // If properties are empty strings, pass undefined to match DTOs realistically
                    clientContact: data.clientContact || undefined,
                    location: data.location || undefined,
                    endDate: data.endDate || undefined,
                    description: data.description || undefined,
                    code: data.code || undefined,
                };
                await createMutation.mutateAsync(request);
            }
            onClose();
        } catch (error) {
            // Error mapped in hook
        }
    };

    if (!isOpen) return null;

    const isLoading = createMutation.isPending || updateMutation.isPending || isSubmitting;

    return (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 backdrop-blur-sm">
            <div className="w-full max-w-2xl rounded-xl border border-slate-800 bg-slate-900 p-6 shadow-2xl">
                <div className="flex items-center justify-between border-b border-slate-800 pb-4">
                    <h2 className="text-xl font-semibold text-slate-100">
                        {project ? 'Edit Project' : 'New Project'}
                    </h2>
                    <button onClick={onClose} className="rounded-lg p-2 hover:bg-slate-800 text-slate-400">
                        <X className="h-5 w-5" />
                    </button>
                </div>

                <form onSubmit={handleSubmit(onSubmit)} className="mt-6 space-y-4">
                    <div className="grid grid-cols-2 gap-4">
                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Project Name *</label>
                            <input
                                {...register('name')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                                placeholder="E.g., Sky Tower"
                            />
                            {errors.name && <p className="text-sm text-red-500">{errors.name.message}</p>}
                        </div>

                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Project Code</label>
                            <input
                                {...register('code')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                                placeholder="E.g., PRJ-001"
                            />
                        </div>

                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Client Name *</label>
                            <input
                                {...register('clientName')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                                placeholder="Client organization"
                            />
                            {errors.clientName && <p className="text-sm text-red-500">{errors.clientName.message}</p>}
                        </div>

                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Client Contact</label>
                            <input
                                {...register('clientContact')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                                placeholder="Phone or Email"
                            />
                        </div>

                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Location</label>
                            <input
                                {...register('location')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                                placeholder="Site address"
                            />
                        </div>
                        
                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Contract Value (₹) *</label>
                            <input
                                type="number"
                                step="any"
                                {...register('contractValue', { valueAsNumber: true })}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                                placeholder="0.00"
                            />
                            {errors.contractValue && <p className="text-sm text-red-500">{errors.contractValue.message}</p>}
                        </div>

                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Start Date *</label>
                            <input
                                type="date"
                                {...register('startDate')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100"
                            />
                            {errors.startDate && <p className="text-sm text-red-500">{errors.startDate.message}</p>}
                        </div>

                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">End Date (Expected)</label>
                            <input
                                type="date"
                                {...register('endDate')}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100"
                            />
                        </div>
                    </div>

                    <div className="space-y-1">
                        <label className="text-sm font-medium text-slate-300">Description</label>
                        <textarea
                            {...register('description')}
                            rows={3}
                            className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                            placeholder="Optional project details..."
                        />
                    </div>

                    {project && (
                        <div className="space-y-1">
                            <label className="text-sm font-medium text-slate-300">Status</label>
                            <select
                                {...register('status', { valueAsNumber: true })}
                                className="w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                            >
                                <option value={ProjectStatus.Active}>Active</option>
                                <option value={ProjectStatus.OnHold}>On Hold</option>
                                <option value={ProjectStatus.Completed}>Completed</option>
                                <option value={ProjectStatus.Cancelled}>Cancelled</option>
                            </select>
                        </div>
                    )}

                    <div className="flex justify-end gap-3 pt-4 border-t border-slate-800">
                        <button
                            type="button"
                            onClick={onClose}
                            className="rounded-lg px-4 py-2 text-sm font-medium text-slate-300 hover:bg-slate-800 transition-colors"
                        >
                            Cancel
                        </button>
                        <button
                            type="submit"
                            disabled={isLoading}
                            className="rounded-lg bg-blue-600 px-4 py-2 text-sm font-medium text-white shadow-sm hover:bg-blue-700 focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 focus:ring-offset-slate-900 disabled:opacity-50 transition-colors"
                        >
                            {isLoading ? 'Saving...' : 'Save Project'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}

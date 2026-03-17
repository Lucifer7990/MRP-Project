import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import type { Project, CreateProjectRequest, UpdateProjectRequest, ProjectStock } from './types';
import { toast } from '@/lib/toast';

const QUERY_KEY = 'projects';

export const useProjects = () => {
    return useQuery<Project[]>({
        queryKey: [QUERY_KEY],
        queryFn: async () => {
            const { data } = await apiClient.get('/api/v1/projects');
            return data.data;
        },
    });
};

export const useProject = (id?: string) => {
    return useQuery<Project>({
        queryKey: [QUERY_KEY, id],
        queryFn: async () => {
            const { data } = await apiClient.get(`/api/v1/projects/${id}`);
            return data.data;
        },
        enabled: !!id,
    });
};

export const useCreateProject = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (request: CreateProjectRequest) => {
            const { data } = await apiClient.post('/api/v1/projects', request);
            return data.data;
        },
        onSuccess: () => {
            toast.success('Project created successfully');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY] });
        },
    });
};

export const useUpdateProject = (id: string) => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (request: UpdateProjectRequest) => {
            const { data } = await apiClient.put(`/api/v1/projects/${id}`, request);
            return data.data;
        },
        onSuccess: () => {
            toast.success('Project updated successfully');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY] });
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY, id] });
        },
    });
};

export const useProjectStock = (projectId: string) => {
    return useQuery<ProjectStock[]>({
        queryKey: [QUERY_KEY, projectId, 'stock'],
        queryFn: async () => {
            const { data } = await apiClient.get(`/api/v1/projects/${projectId}/stock`);
            return data.data;
        },
        enabled: !!projectId,
    });
};

export const useUpsertProjectStock = (projectId: string) => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (arg: { materialId: string; openingStock: number }) => {
            const { data } = await apiClient.post(`/api/v1/projects/${projectId}/stock`, {
                projectId,
                materialId: arg.materialId,
                openingStock: arg.openingStock,
            });
            return data.data;
        },
        onSuccess: () => {
            toast.success('Stock updated successfully');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY, projectId, 'stock'] });
        },
    });
};

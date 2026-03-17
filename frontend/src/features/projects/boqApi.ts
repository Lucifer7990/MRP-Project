import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

export interface BOQItem {
    id: string;
    projectId: string;
    itemCode: string;
    description: string;
    unit: string;
    quantityBOQ: number;
    rate: number;
    amount: number;
    remarks?: string;
    displayOrder: number;
    createdAt: string;
    updatedAt: string;
}

const BOQ_QUERY_KEY = 'project_boq';

export const useProjectBOQ = (projectId: string) => {
    return useQuery<BOQItem[]>({
        queryKey: [BOQ_QUERY_KEY, projectId],
        queryFn: async () => {
            const { data } = await apiClient.get(`/api/v1/projects/${projectId}/boq`);
            return data.data;
        },
        enabled: !!projectId,
    });
};

export const useImportBOQ = (projectId: string) => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (file: File) => {
            const formData = new FormData();
            formData.append('file', file);
            const { data } = await apiClient.post(`/api/v1/projects/${projectId}/boq/import`, formData, {
                headers: {
                    'Content-Type': 'multipart/form-data',
                },
            });
            return data;
        },
        onSuccess: () => {
            toast.success('BOQ imported successfully');
            queryClient.invalidateQueries({ queryKey: [BOQ_QUERY_KEY, projectId] });
            queryClient.invalidateQueries({ queryKey: ['projects', projectId] }); // Update project lock/values
        },
        onError: (error: any) => {
            toast.error(error.response?.data?.message || 'Failed to import BOQ');
        }
    });
};

export const useLockBOQ = (projectId: string) => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async () => {
            const { data } = await apiClient.post(`/api/v1/projects/${projectId}/boq/lock`);
            return data;
        },
        onSuccess: () => {
            toast.success('BOQ locked successfully');
            queryClient.invalidateQueries({ queryKey: ['projects', projectId] });
        },
        onError: (error: any) => {
            toast.error(error.response?.data?.message || 'Failed to lock BOQ');
        }
    });
};

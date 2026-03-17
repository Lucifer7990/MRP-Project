import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import type { Material, PagedResult, CreateMaterialRequest, UpdateMaterialRequest } from './types';
import { toast } from '@/lib/toast';

const QUERY_KEY = 'materials';

export const useMaterials = (searchTerm?: string, page = 1, pageSize = 20) => {
    return useQuery<PagedResult<Material>>({
        queryKey: [QUERY_KEY, { searchTerm, page, pageSize }],
        queryFn: async () => {
            const params = new URLSearchParams({
                page: page.toString(),
                pageSize: pageSize.toString(),
            });
            if (searchTerm) params.append('searchTerm', searchTerm);

            const { data } = await apiClient.get(`/api/v1/materials?${params.toString()}`);
            return data.data;
        },
    });
};

export const useCreateMaterial = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (request: CreateMaterialRequest) => {
            const { data } = await apiClient.post('/api/v1/materials', request);
            return data.data;
        },
        onSuccess: () => {
            toast.success('Material created successfully');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY] });
        },
    });
};

export const useUpdateMaterial = (id: string) => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (request: UpdateMaterialRequest) => {
            const { data } = await apiClient.put(`/api/v1/materials/${id}`, request);
            return data.data;
        },
        onSuccess: () => {
            toast.success('Material updated successfully');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY] });
        },
    });
};

export const useDeleteMaterial = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (id: string) => {
            await apiClient.delete(`/api/v1/materials/${id}`);
        },
        onSuccess: () => {
            toast.success('Material deleted');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY] });
        },
    });
};

export const useImportMaterials = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (file: File) => {
            const formData = new FormData();
            formData.append('file', file);
            const { data } = await apiClient.post('/api/v1/materials/import', formData, {
                headers: { 'Content-Type': 'multipart/form-data' },
            });
            return data;
        },
        onSuccess: () => {
            toast.success('Materials imported successfully');
            queryClient.invalidateQueries({ queryKey: [QUERY_KEY] });
        },
    });
};

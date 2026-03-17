import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

export interface MaterialIssue {
  id: string;
  projectId: string;
  materialId: string;
  materialName: string;
  unit: string;
  issueDate: string;
  quantityIssued: number;
  issuedTo: string;
  issuedToType: 'Subcontractor' | 'DirectLabor';
  remarks?: string;
}

export interface CreateMaterialIssueRequest {
  projectId: string;
  materialId: string;
  issueDate: string;
  quantityIssued: number;
  issuedTo: string;
  issuedToType: 'Subcontractor' | 'DirectLabor';
  subcontractorId?: string;
  boqItemId?: string;
  remarks?: string;
}

export const useMaterialIssues = (projectId?: string) =>
  useQuery<MaterialIssue[]>({
    queryKey: ['material-issues', projectId],
    queryFn: async () => {
      const params = projectId ? `?projectId=${projectId}` : '';
      const { data } = await apiClient.get(`/api/v1/material-issues${params}`);
      return data.data;
    },
  });

export const useCreateMaterialIssue = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: CreateMaterialIssueRequest) => {
      const { data } = await apiClient.post('/api/v1/material-issues', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('Material issued successfully');
      qc.invalidateQueries({ queryKey: ['material-issues'] });
    },
    onError: (err: any) => {
      toast.error(err?.response?.data?.errors?.[0] || 'Insufficient stock');
    },
  });
};

import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

export interface Subcontractor {
  id: string;
  name: string;
  code: string;
  trade: string;
  gstin?: string;
  pan?: string;
  phone?: string;
  email?: string;
  isGSTRegistered: boolean;
  tdsSection: string;
  tdsRate: number;
  isPANAvailable: boolean;
  defaultRetentionPct: number;
  dlpMonths: number;
  isActive: boolean;
}

export interface CreateSubcontractorRequest {
  name: string;
  code: string;
  trade: string;
  gstin?: string;
  pan?: string;
  address?: string;
  state?: string;
  bankName?: string;
  accountNumber?: string;
  ifscCode?: string;
  contactName?: string;
  phone?: string;
  email?: string;
  isGSTRegistered: boolean;
  defaultRetentionPct: number;
  dlpMonths: number;
}

export const useSubcontractors = () =>
  useQuery<Subcontractor[]>({
    queryKey: ['subcontractors'],
    queryFn: async () => {
      const { data } = await apiClient.get('/api/v1/subcontractors');
      return data.data;
    },
  });

export const useCreateSubcontractor = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: CreateSubcontractorRequest) => {
      const { data } = await apiClient.post('/api/v1/subcontractors', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('Subcontractor created');
      qc.invalidateQueries({ queryKey: ['subcontractors'] });
    },
  });
};

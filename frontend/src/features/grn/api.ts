import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

// ── Types ───────────────────────────────────────────────────────────────────
export interface Supplier {
  id: string;
  name: string;
  gstin?: string;
  phone?: string;
  email?: string;
  isActive: boolean;
}

export interface GRNLineItem {
  id: string;
  materialId: string;
  materialName: string;
  unit: string;
  quantityOrdered: number;
  quantityReceived: number;
  rate: number;
  gstRate: number;
  gstAmount: number;
  totalAmount: number;
}

export interface GRN {
  id: string;
  grnNumber: string;
  projectId: string;
  projectName: string;
  supplierId: string;
  supplierName: string;
  receivedDate: string;
  challanNumber?: string;
  vehicleNumber?: string;
  status: 'Draft' | 'Submitted' | 'Approved';
  remarks?: string;
  lineItems: GRNLineItem[];
}

export interface CreateGRNLineItemRequest {
  materialId: string;
  quantityOrdered: number;
  quantityReceived: number;
  unit: string;
  rate: number;
  gstRate: number;
}

export interface CreateGRNRequest {
  projectId: string;
  supplierId: string;
  receivedDate: string;
  challanNumber?: string;
  vehicleNumber?: string;
  remarks?: string;
  lineItems: CreateGRNLineItemRequest[];
}

// ── API Hooks ───────────────────────────────────────────────────────────────
export const useSuppliers = () =>
  useQuery<Supplier[]>({
    queryKey: ['suppliers'],
    queryFn: async () => {
      const { data } = await apiClient.get('/api/v1/suppliers');
      return data.data;
    },
  });

export const useCreateSupplier = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: Partial<Supplier>) => {
      const { data } = await apiClient.post('/api/v1/suppliers', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('Supplier created');
      qc.invalidateQueries({ queryKey: ['suppliers'] });
    },
  });
};

export const useGRNs = (projectId?: string) =>
  useQuery<GRN[]>({
    queryKey: ['grns', projectId],
    queryFn: async () => {
      const params = projectId ? `?projectId=${projectId}` : '';
      const { data } = await apiClient.get(`/api/v1/grn${params}`);
      return data.data;
    },
  });

export const useCreateGRN = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: CreateGRNRequest) => {
      const { data } = await apiClient.post('/api/v1/grn', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('GRN created');
      qc.invalidateQueries({ queryKey: ['grns'] });
    },
  });
};

export const useApproveGRN = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (id: string) => {
      const { data } = await apiClient.post(`/api/v1/grn/${id}/approve`);
      return data;
    },
    onSuccess: () => {
      toast.success('GRN approved & stock updated');
      qc.invalidateQueries({ queryKey: ['grns'] });
    },
  });
};

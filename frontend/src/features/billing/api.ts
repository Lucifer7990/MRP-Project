import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

export interface RABillLineItem {
  id: string; boqItemId: string; boqItemName: string; unit: string;
  previousCumulativeQty: number; currentBillQty: number; cumulativeQty: number;
  rate: number; currentAmount: number; cumulativeAmount: number;
}
export interface RABillPayment {
  id: string; paymentDate: string; amountPaid: number; utrReference?: string; paymentMode: string;
}
export interface RABill {
  id: string; billNumber: string; projectId: string; projectName: string;
  subcontractorId: string; subcontractorName: string; billDate: string;
  periodFrom: string; periodTo: string;
  grossBillValue: number; previousBillGross: number; netCurrentBill: number;
  retentionPct: number; retentionAmount: number; tdsRate: number; tdsAmount: number;
  materialRecoveryAmount: number; otherDeductionsAmount: number; netPayable: number;
  status: string; remarks?: string;
  lineItems: RABillLineItem[]; payments: RABillPayment[];
}

export const useRABills = (projectId?: string) =>
  useQuery<RABill[]>({
    queryKey: ['ra-bills', projectId],
    queryFn: async () => {
      const params = projectId ? `?projectId=${projectId}` : '';
      const { data } = await apiClient.get(`/api/v1/ra-bills${params}`);
      return data.data;
    },
  });

export const useCreateRABill = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: any) => {
      const { data } = await apiClient.post('/api/v1/ra-bills', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('RA Bill created');
      qc.invalidateQueries({ queryKey: ['ra-bills'] });
    },
  });
};

export const useUpdateRABillStatus = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ id, newStatus }: { id: string; newStatus: string }) => {
      await apiClient.post(`/api/v1/ra-bills/${id}/status`, { id, newStatus });
    },
    onSuccess: () => {
      toast.success('Status updated');
      qc.invalidateQueries({ queryKey: ['ra-bills'] });
    },
  });
};

export const useRecordPayment = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: { raBillId: string; paymentDate: string; amountPaid: number; utrReference?: string; paymentMode: string; remarks?: string }) => {
      await apiClient.post(`/api/v1/ra-bills/${req.raBillId}/payment`, req);
    },
    onSuccess: () => {
      toast.success('Payment recorded');
      qc.invalidateQueries({ queryKey: ['ra-bills'] });
    },
  });
};

// Reports
export interface GSTSummaryItem { gstRate: number; taxableAmount: number; gstAmount: number; transactionCount: number }
export interface TDSRegisterItem { billNumber: string; billDate: string; subcontractorName: string; pan?: string; grossAmount: number; tdsRate: number; tdsAmount: number; status: string }
export interface RetentionSummaryItem { subcontractorName: string; projectName: string; totalDeducted: number; totalReleased: number; balance: number }

export const useGSTSummary = () => useQuery<GSTSummaryItem[]>({ queryKey: ['gst-summary'], queryFn: async () => { const { data } = await apiClient.get('/api/v1/reports/gst-summary'); return data.data; } });
export const useTDSRegister = () => useQuery<TDSRegisterItem[]>({ queryKey: ['tds-register'], queryFn: async () => { const { data } = await apiClient.get('/api/v1/reports/tds-register'); return data.data; } });
export const useRetentionSummary = () => useQuery<RetentionSummaryItem[]>({ queryKey: ['retention-summary'], queryFn: async () => { const { data } = await apiClient.get('/api/v1/reports/retention-summary'); return data.data; } });

// Dashboard
export interface ExecutiveDashboard {
  totalProjects: number; activeProjects: number; completedProjects: number; totalContractValue: number;
  totalMaterials: number; lowStockAlerts: number;
  pendingGRNs: number; approvedGRNs: number;
  totalRABills: number; outstandingBillsAmount: number;
  totalRetentionBalance: number; totalSubcontractors: number;
}

export const useExecutiveDashboard = () =>
  useQuery<ExecutiveDashboard>({
    queryKey: ['executive-dashboard'],
    queryFn: async () => {
      const { data } = await apiClient.get('/api/v1/dashboard/executive');
      return data.data;
    },
  });

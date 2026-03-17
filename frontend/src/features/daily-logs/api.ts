import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

export interface DailyLog {
  id: string;
  projectId: string;
  logDate: string;
  weather: string;
  generalRemarks?: string;
  safetyObservations?: string;
  laborAttendances: { id: string; laborCategory: string; headCount: number; contractorName?: string; remarks?: string }[];
  workProgressEntries: { id: string; boqItemId: string; boqItemName: string; quantityExecutedToday: number; cumulativeQuantity: number; remarks?: string }[];
}

export interface CreateDailyLogRequest {
  projectId: string;
  logDate: string;
  weather: string;
  generalRemarks?: string;
  safetyObservations?: string;
  laborAttendances: { laborCategory: string; headCount: number; contractorName?: string; remarks?: string }[];
  workProgressEntries: { boqItemId: string; quantityExecutedToday: number; remarks?: string }[];
}

export const useDailyLogs = (projectId: string) =>
  useQuery<DailyLog[]>({
    queryKey: ['daily-logs', projectId],
    queryFn: async () => {
      const { data } = await apiClient.get(`/api/v1/daily-logs?projectId=${projectId}`);
      return data.data;
    },
    enabled: !!projectId,
  });

export const useCreateDailyLog = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (req: CreateDailyLogRequest) => {
      const { data } = await apiClient.post('/api/v1/daily-logs', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('Daily log created');
      qc.invalidateQueries({ queryKey: ['daily-logs'] });
    },
    onError: (err: any) => {
      toast.error(err?.response?.data?.errors?.[0] || 'Failed to create daily log');
    },
  });
};

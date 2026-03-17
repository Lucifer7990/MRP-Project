import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';
import { Plus, Truck, Search, MapPin, Phone, Mail } from 'lucide-react';

export interface Supplier {
  id: string;
  name: string;
  code: string;
  gstin?: string;
  phone?: string;
  email?: string;
  address?: string;
}

export default function SupplierListPage() {
  const qc = useQueryClient();
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<any>({});

  const { data: suppliers, isLoading } = useQuery<Supplier[]>({
    queryKey: ['suppliers'],
    queryFn: async () => {
      const { data } = await apiClient.get('/api/v1/suppliers');
      return data.data;
    }
  });

  const createMut = useMutation({
    mutationFn: async (req: any) => {
      const { data } = await apiClient.post('/api/v1/suppliers', req);
      return data.data;
    },
    onSuccess: () => {
      toast.success('Supplier added');
      qc.invalidateQueries({ queryKey: ['suppliers'] });
      setShowForm(false);
      setForm({});
    }
  });

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-white">Suppliers</h1>
          <p className="text-gray-400 text-sm">Material vendors for project procurement</p>
        </div>
        <button onClick={() => setShowForm(true)} className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg">
          <Plus size={16} /> Add Supplier
        </button>
      </div>

      {showForm && (
        <div className="fixed inset-0 bg-black/60 z-50 flex items-center justify-center p-4">
          <div className="bg-gray-900 border border-gray-700 rounded-xl w-full max-w-lg p-6">
            <h2 className="text-xl font-bold text-white mb-4">Add Supplier</h2>
            <div className="space-y-3">
              <div><label className="text-xs text-gray-400 block mb-1">Name</label>
                <input value={form.name || ''} onChange={e => setForm({ ...form, name: e.target.value })} className="w-full bg-gray-800 border border-gray-700 text-white rounded px-3 py-2 text-sm" /></div>
              <div><label className="text-xs text-gray-400 block mb-1">Code</label>
                <input value={form.code || ''} onChange={e => setForm({ ...form, code: e.target.value })} className="w-full bg-gray-800 border border-gray-700 text-white rounded px-3 py-2 text-sm" /></div>
              <div><label className="text-xs text-gray-400 block mb-1">GSTIN</label>
                <input value={form.gstin || ''} onChange={e => setForm({ ...form, gstin: e.target.value })} className="w-full bg-gray-800 border border-gray-700 text-white rounded px-3 py-2 text-sm" /></div>
              <div className="grid grid-cols-2 gap-3">
                <div><label className="text-xs text-gray-400 block mb-1">Phone</label>
                  <input value={form.phone || ''} onChange={e => setForm({ ...form, phone: e.target.value })} className="w-full bg-gray-800 border border-gray-700 text-white rounded px-3 py-2 text-sm" /></div>
                <div><label className="text-xs text-gray-400 block mb-1">Email</label>
                  <input value={form.email || ''} onChange={e => setForm({ ...form, email: e.target.value })} className="w-full bg-gray-800 border border-gray-700 text-white rounded px-3 py-2 text-sm" /></div>
              </div>
            </div>
            <div className="flex justify-end gap-3 mt-6">
              <button onClick={() => setShowForm(false)} className="px-4 py-2 text-gray-400 hover:text-white">Cancel</button>
              <button onClick={() => createMut.mutate(form)} disabled={createMut.isPending} className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg">
                Create Supplier
              </button>
            </div>
          </div>
        </div>
      )}

      {isLoading ? <p className="text-gray-400 text-sm">Loading...</p> : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {(suppliers || []).map(s => (
            <div key={s.id} className="bg-gray-900 border border-gray-800 rounded-xl p-4 hover:border-slate-700 transition-all">
              <div className="flex items-center gap-3 mb-3">
                <div className="w-10 h-10 bg-slate-800 rounded-lg flex items-center justify-center">
                  <Truck className="text-slate-400" size={20} />
                </div>
                <div>
                  <h3 className="text-white font-semibold">{s.name}</h3>
                  <p className="text-xs text-slate-500 font-mono">{s.code}</p>
                </div>
              </div>
              <div className="space-y-2">
                {s.gstin && <div className="text-xs text-slate-400 flex items-center gap-2"><span className="text-[10px] bg-slate-800 px-1 rounded text-slate-500 font-bold">GSTIN</span> {s.gstin}</div>}
                {s.phone && <div className="text-xs text-slate-400 flex items-center gap-2"><Phone size={12} /> {s.phone}</div>}
                {s.email && <div className="text-xs text-slate-400 flex items-center gap-2"><Mail size={12} /> {s.email}</div>}
              </div>
            </div>
          ))}
          {(suppliers || []).length === 0 && <div className="col-span-full py-12 text-center text-slate-500 border border-dashed border-slate-800 rounded-xl"><Truck className="mx-auto mb-2 opacity-20" size={40} />No suppliers found</div>}
        </div>
      )}
    </div>
  );
}

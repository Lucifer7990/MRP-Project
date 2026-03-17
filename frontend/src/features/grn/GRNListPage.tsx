import { useState } from 'react';
import { useGRNs, useApproveGRN, useSuppliers, useCreateGRN, type GRN, type CreateGRNRequest, type CreateGRNLineItemRequest } from './api';
import { useMaterials } from '@/features/materials/api';
import { useProjects } from '@/features/projects/api';
import { Package, CheckCircle, Plus, Truck } from 'lucide-react';

const statusColors: Record<string, string> = {
  Draft: 'bg-yellow-500/20 text-yellow-400',
  Submitted: 'bg-blue-500/20 text-blue-400',
  Approved: 'bg-green-500/20 text-green-400',
};

export default function GRNListPage() {
  const [projectFilter, setProjectFilter] = useState('');
  const { data: grns, isLoading } = useGRNs(projectFilter || undefined);
  const { data: projects } = useProjects();
  const { data: suppliers } = useSuppliers();
  const { data: materialsData } = useMaterials('', 1, 100);
  const approveMut = useApproveGRN();
  const createMut = useCreateGRN();
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<Partial<CreateGRNRequest>>({ lineItems: [{ materialId: '', quantityOrdered: 0, quantityReceived: 0, unit: '', rate: 0, gstRate: 18 }] });
  const materials = materialsData?.items || [];

  const addLine = () => setForm(f => ({ ...f, lineItems: [...(f.lineItems || []), { materialId: '', quantityOrdered: 0, quantityReceived: 0, unit: '', rate: 0, gstRate: 18 }] }));

  const handleSubmit = () => {
    if (!form.projectId || !form.supplierId) return;
    createMut.mutate({
      projectId: form.projectId,
      supplierId: form.supplierId,
      receivedDate: form.receivedDate || new Date().toISOString(),
      challanNumber: form.challanNumber,
      vehicleNumber: form.vehicleNumber,
      remarks: form.remarks,
      lineItems: form.lineItems as CreateGRNLineItemRequest[],
    }, { onSuccess: () => setShowForm(false) });
  };

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-white">Goods Receipt Notes</h1>
          <p className="text-gray-400 text-sm">Track material receipts and update stock on approval</p>
        </div>
        <button onClick={() => setShowForm(true)} className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg">
          <Plus size={16} /> New GRN
        </button>
      </div>

      <div className="mb-4">
        <select value={projectFilter} onChange={e => setProjectFilter(e.target.value)}
          className="bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm">
          <option value="">All Projects</option>
          {projects?.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
        </select>
      </div>

      {showForm && (
        <div className="fixed inset-0 bg-black/60 z-50 flex items-center justify-center p-4">
          <div className="bg-gray-900 border border-gray-700 rounded-xl w-full max-w-3xl max-h-[80vh] overflow-y-auto p-6">
            <h2 className="text-xl font-bold text-white mb-4">Create GRN</h2>
            <div className="grid grid-cols-2 gap-4 mb-4">
              <div><label className="block text-sm text-gray-300 mb-1">Project</label>
                <select value={form.projectId || ''} onChange={e => setForm(f => ({ ...f, projectId: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm">
                  <option value="">Select</option>{projects?.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
                </select></div>
              <div><label className="block text-sm text-gray-300 mb-1">Supplier</label>
                <select value={form.supplierId || ''} onChange={e => setForm(f => ({ ...f, supplierId: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm">
                  <option value="">Select</option>{suppliers?.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
                </select></div>
              <div><label className="block text-sm text-gray-300 mb-1">Received Date</label>
                <input type="date" value={form.receivedDate?.split('T')[0] || ''} onChange={e => setForm(f => ({ ...f, receivedDate: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Challan No.</label>
                <input value={form.challanNumber || ''} onChange={e => setForm(f => ({ ...f, challanNumber: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
            </div>
            <h3 className="text-sm font-semibold text-gray-300 mb-2">Line Items</h3>
            {form.lineItems?.map((li, i) => (
              <div key={i} className="grid grid-cols-5 gap-2 mb-2">
                <select value={li.materialId} onChange={e => { const items = [...(form.lineItems || [])]; items[i] = { ...items[i], materialId: e.target.value, unit: materials.find(m => m.id === e.target.value)?.unit || '' }; setForm(f => ({ ...f, lineItems: items })); }}
                  className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs">
                  <option value="">Material</option>{materials.map(m => <option key={m.id} value={m.id}>{m.name}</option>)}
                </select>
                <input type="number" placeholder="Qty Ordered" value={li.quantityOrdered || ''} onChange={e => { const items = [...(form.lineItems || [])]; items[i] = { ...items[i], quantityOrdered: +e.target.value }; setForm(f => ({ ...f, lineItems: items })); }} className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs" />
                <input type="number" placeholder="Qty Received" value={li.quantityReceived || ''} onChange={e => { const items = [...(form.lineItems || [])]; items[i] = { ...items[i], quantityReceived: +e.target.value }; setForm(f => ({ ...f, lineItems: items })); }} className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs" />
                <input type="number" placeholder="Rate" value={li.rate || ''} onChange={e => { const items = [...(form.lineItems || [])]; items[i] = { ...items[i], rate: +e.target.value }; setForm(f => ({ ...f, lineItems: items })); }} className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs" />
                <input type="number" placeholder="GST %" value={li.gstRate || ''} onChange={e => { const items = [...(form.lineItems || [])]; items[i] = { ...items[i], gstRate: +e.target.value }; setForm(f => ({ ...f, lineItems: items })); }} className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs" />
              </div>
            ))}
            <button onClick={addLine} className="text-blue-400 text-xs hover:underline mb-4">+ Add Line Item</button>
            <div className="flex justify-end gap-3 mt-4">
              <button onClick={() => setShowForm(false)} className="px-4 py-2 text-gray-400 hover:text-white">Cancel</button>
              <button onClick={handleSubmit} disabled={createMut.isPending} className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg disabled:opacity-50">
                {createMut.isPending ? 'Creating...' : 'Create GRN'}
              </button>
            </div>
          </div>
        </div>
      )}

      {isLoading ? <p className="text-gray-400">Loading...</p> : (
        <div className="bg-gray-900/50 border border-gray-800 rounded-xl overflow-hidden">
          <table className="w-full text-sm text-left">
            <thead className="bg-gray-800/50 text-gray-400 uppercase text-xs">
              <tr><th className="px-4 py-3">GRN #</th><th>Project</th><th>Supplier</th><th>Date</th><th>Items</th><th>Status</th><th>Actions</th></tr>
            </thead>
            <tbody className="divide-y divide-gray-800">
              {(grns || []).map(g => (
                <tr key={g.id} className="hover:bg-gray-800/30">
                  <td className="px-4 py-3 text-white font-mono text-xs">{g.grnNumber}</td>
                  <td className="text-gray-300">{g.projectName}</td>
                  <td className="text-gray-300">{g.supplierName}</td>
                  <td className="text-gray-400 text-xs">{new Date(g.receivedDate).toLocaleDateString()}</td>
                  <td className="text-gray-400">{g.lineItems.length}</td>
                  <td><span className={`px-2 py-0.5 rounded-full text-xs ${statusColors[g.status]}`}>{g.status}</span></td>
                  <td>
                    {g.status !== 'Approved' && (
                      <button onClick={() => approveMut.mutate(g.id)} disabled={approveMut.isPending}
                        className="text-green-400 hover:text-green-300 text-xs flex items-center gap-1">
                        <CheckCircle size={14} /> Approve
                      </button>
                    )}
                  </td>
                </tr>
              ))}
              {(grns || []).length === 0 && <tr><td colSpan={7} className="text-center py-8 text-gray-500"><Truck className="mx-auto mb-2 opacity-40" size={32} />No GRNs found</td></tr>}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

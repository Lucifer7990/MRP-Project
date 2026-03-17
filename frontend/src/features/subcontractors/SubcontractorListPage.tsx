import { useState } from 'react';
import { useSubcontractors, useCreateSubcontractor, type CreateSubcontractorRequest } from './api';
import { Plus, Users } from 'lucide-react';

const trades = ['Civil', 'Electrical', 'Plumbing', 'Finishing', 'Structural', 'Misc'];

export default function SubcontractorListPage() {
  const { data: subcontractors, isLoading } = useSubcontractors();
  const createMut = useCreateSubcontractor();
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<Partial<CreateSubcontractorRequest>>({ trade: 'Civil', isGSTRegistered: false, defaultRetentionPct: 5, dlpMonths: 12 });

  const handleSubmit = () => {
    if (!form.name || !form.code) return;
    createMut.mutate(form as CreateSubcontractorRequest, { onSuccess: () => { setShowForm(false); setForm({ trade: 'Civil', isGSTRegistered: false, defaultRetentionPct: 5, dlpMonths: 12 }); } });
  };

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-white">Subcontractors</h1>
          <p className="text-gray-400 text-sm">Manage subcontractor details, GSTIN, PAN, and TDS rates</p>
        </div>
        <button onClick={() => setShowForm(true)} className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg"><Plus size={16} /> Add Subcontractor</button>
      </div>

      {showForm && (
        <div className="fixed inset-0 bg-black/60 z-50 flex items-center justify-center p-4">
          <div className="bg-gray-900 border border-gray-700 rounded-xl w-full max-w-2xl max-h-[80vh] overflow-y-auto p-6">
            <h2 className="text-xl font-bold text-white mb-4">Add Subcontractor</h2>
            <div className="grid grid-cols-2 gap-4">
              <div><label className="block text-sm text-gray-300 mb-1">Name *</label>
                <input value={form.name || ''} onChange={e => setForm(f => ({ ...f, name: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Code *</label>
                <input value={form.code || ''} onChange={e => setForm(f => ({ ...f, code: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Trade</label>
                <select value={form.trade} onChange={e => setForm(f => ({ ...f, trade: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm">
                  {trades.map(t => <option key={t} value={t}>{t}</option>)}</select></div>
              <div><label className="block text-sm text-gray-300 mb-1">GSTIN</label>
                <input value={form.gstin || ''} onChange={e => setForm(f => ({ ...f, gstin: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" placeholder="22AAAAA0000A1Z5" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">PAN</label>
                <input value={form.pan || ''} onChange={e => setForm(f => ({ ...f, pan: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" placeholder="AAAAA0000A" />
                <p className="text-xs text-yellow-400 mt-1">TDS rate will be 20% if PAN is not provided</p></div>
              <div><label className="block text-sm text-gray-300 mb-1">Phone</label>
                <input value={form.phone || ''} onChange={e => setForm(f => ({ ...f, phone: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Email</label>
                <input value={form.email || ''} onChange={e => setForm(f => ({ ...f, email: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Retention %</label>
                <input type="number" value={form.defaultRetentionPct} onChange={e => setForm(f => ({ ...f, defaultRetentionPct: +e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">DLP Months</label>
                <input type="number" value={form.dlpMonths} onChange={e => setForm(f => ({ ...f, dlpMonths: +e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div className="flex items-center gap-2 col-span-2">
                <input type="checkbox" checked={form.isGSTRegistered} onChange={e => setForm(f => ({ ...f, isGSTRegistered: e.target.checked }))} className="rounded border-gray-700" />
                <label className="text-sm text-gray-300">GST Registered</label>
              </div>
            </div>
            <div className="flex justify-end gap-3 mt-6">
              <button onClick={() => setShowForm(false)} className="px-4 py-2 text-gray-400 hover:text-white">Cancel</button>
              <button onClick={handleSubmit} disabled={createMut.isPending} className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg disabled:opacity-50">
                {createMut.isPending ? 'Creating...' : 'Create Subcontractor'}</button>
            </div>
          </div>
        </div>
      )}

      {isLoading ? <p className="text-gray-400">Loading...</p> : (
        <div className="bg-gray-900/50 border border-gray-800 rounded-xl overflow-hidden">
          <table className="w-full text-sm text-left">
            <thead className="bg-gray-800/50 text-gray-400 uppercase text-xs">
              <tr><th className="px-4 py-3">Code</th><th>Name</th><th>Trade</th><th>GSTIN</th><th>PAN</th><th>TDS %</th><th>Retention %</th></tr>
            </thead>
            <tbody className="divide-y divide-gray-800">
              {(subcontractors || []).map(sc => (
                <tr key={sc.id} className="hover:bg-gray-800/30">
                  <td className="px-4 py-3 text-white font-mono text-xs">{sc.code}</td>
                  <td className="text-white">{sc.name}</td>
                  <td><span className="px-2 py-0.5 rounded-full text-xs bg-purple-500/20 text-purple-400">{sc.trade}</span></td>
                  <td className="text-gray-400 text-xs font-mono">{sc.gstin || '—'}</td>
                  <td className="text-gray-400 text-xs font-mono">{sc.pan || <span className="text-yellow-400">Missing</span>}</td>
                  <td className={`text-xs ${sc.tdsRate >= 20 ? 'text-red-400' : 'text-gray-300'}`}>{sc.tdsRate}%</td>
                  <td className="text-gray-300">{sc.defaultRetentionPct}%</td>
                </tr>
              ))}
              {(subcontractors || []).length === 0 && <tr><td colSpan={7} className="text-center py-8 text-gray-500"><Users className="mx-auto mb-2 opacity-40" size={32} />No subcontractors found</td></tr>}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

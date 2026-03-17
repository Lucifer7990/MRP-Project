import { useRABills, useUpdateRABillStatus, useCreateRABill, type RABill, type RABillLineItem } from './api';
import { useState, useMemo } from 'react';
import { useGSTSummary, useTDSRegister, useRetentionSummary, useExecutiveDashboard } from './api';
import { useProjects } from '@/features/projects/api';
import { useSubcontractors } from '@/features/subcontractors/api';
import { apiClient } from '@/lib/axiosClient';
import { useQuery } from '@tanstack/react-query';
import { FileText, DollarSign, TrendingUp, AlertTriangle, Building2, Package, Truck, Users, Plus, CheckCircle } from 'lucide-react';

const statusColors: Record<string, string> = {
  Draft: 'bg-yellow-500/20 text-yellow-400',
  Submitted: 'bg-blue-500/20 text-blue-400',
  Approved: 'bg-green-500/20 text-green-400',
  PaymentProcessed: 'bg-emerald-500/20 text-emerald-400',
};

const nextStatus: Record<string, string> = {
  Draft: 'Submitted',
  Submitted: 'Approved',
  Approved: 'PaymentProcessed',
};

export function RABillListPage() {
  const { data: bills, isLoading } = useRABills();
  const { data: projects } = useProjects();
  const { data: subcontractors } = useSubcontractors();
  const statusMut = useUpdateRABillStatus();
  const createMut = useCreateRABill();
  
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<any>({ lineItems: [] });

  // Fetch BOQ Items for selected project
  const { data: boqItems } = useQuery<any[]>({
    queryKey: ['boq-items', form.projectId],
    queryFn: async () => {
      if (!form.projectId) return [];
      const { data } = await apiClient.get(`/api/v1/projects/${form.projectId}/boq`);
      return data.data;
    },
    enabled: !!form.projectId
  });

  const fmt = (n: number) => new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(n);

  const handleAddLine = () => {
    setForm((f: any) => ({ ...f, lineItems: [...f.lineItems, { boqItemId: '', currentBillQty: 0 }] }));
  };

  const handleSubmit = () => {
    if (!form.projectId || !form.subcontractorId) return;
    createMut.mutate({
      ...form,
      billDate: new Date().toISOString(),
      periodFrom: form.periodFrom || new Date().toISOString(),
      periodTo: form.periodTo || new Date().toISOString(),
      materialRecoveryAmount: Number(form.materialRecoveryAmount || 0),
      otherDeductionsAmount: Number(form.otherDeductionsAmount || 0),
    }, { onSuccess: () => setShowForm(false) });
  };

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold text-white">RA Bills</h1>
          <p className="text-gray-400 text-sm">Running Account bills with Indian construction billing calculations</p>
        </div>
        <button onClick={() => setShowForm(true)} className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg">
          <Plus size={16} /> New RA Bill
        </button>
      </div>

      {showForm && (
        <div className="fixed inset-0 bg-black/60 z-50 flex items-center justify-center p-4">
          <div className="bg-gray-900 border border-gray-700 rounded-xl w-full max-w-4xl max-h-[90vh] overflow-y-auto p-6">
            <h2 className="text-xl font-bold text-white mb-4">Create RA Bill</h2>
            <div className="grid grid-cols-2 gap-4 mb-4">
              <div><label className="block text-sm text-gray-300 mb-1">Project</label>
                <select value={form.projectId || ''} onChange={e => setForm((f: any) => ({ ...f, projectId: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm">
                  <option value="">Select Project</option>{projects?.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
                </select></div>
              <div><label className="block text-sm text-gray-300 mb-1">Subcontractor</label>
                <select value={form.subcontractorId || ''} onChange={e => setForm((f: any) => ({ ...f, subcontractorId: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm">
                  <option value="">Select Subcontractor</option>{subcontractors?.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
                </select></div>
              <div><label className="block text-sm text-gray-300 mb-1">Period From</label>
                <input type="date" onChange={e => setForm((f: any) => ({ ...f, periodFrom: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Period To</label>
                <input type="date" onChange={e => setForm((f: any) => ({ ...f, periodTo: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
            </div>

            <h3 className="text-sm font-semibold text-gray-300 mb-2">Work Executed (Current Bill)</h3>
            {form.lineItems.map((li: any, i: number) => (
              <div key={i} className="grid grid-cols-2 gap-4 mb-2 bg-gray-800/50 p-2 rounded">
                <select value={li.boqItemId} onChange={e => {
                  const items = [...form.lineItems];
                  items[i] = { ...items[i], boqItemId: e.target.value };
                  setForm((f: any) => ({ ...f, lineItems: items }));
                }} className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs">
                  <option value="">Select BOQ Item</option>
                  {boqItems?.map(item => <option key={item.id} value={item.id}>{item.description} ({item.unit})</option>)}
                </select>
                <input type="number" placeholder="Current Qty" value={li.currentBillQty || ''} onChange={e => {
                  const items = [...form.lineItems];
                  items[i] = { ...items[i], currentBillQty: Number(e.target.value) };
                  setForm((f: any) => ({ ...f, lineItems: items }));
                }} className="bg-gray-800 border border-gray-700 text-white rounded px-2 py-1 text-xs" />
              </div>
            ))}
            <button onClick={handleAddLine} className="text-blue-400 text-xs hover:underline mb-4">+ Add Work Item</button>

            <div className="grid grid-cols-2 gap-4 mt-4">
              <div><label className="block text-sm text-gray-300 mb-1">Material Recovery (₹)</label>
                <input type="number" value={form.materialRecoveryAmount || ''} onChange={e => setForm((f: any) => ({ ...f, materialRecoveryAmount: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
              <div><label className="block text-sm text-gray-300 mb-1">Other Deductions (₹)</label>
                <input type="number" value={form.otherDeductionsAmount || ''} onChange={e => setForm((f: any) => ({ ...f, otherDeductionsAmount: e.target.value }))} className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-3 py-2 text-sm" /></div>
            </div>

            <div className="flex justify-end gap-3 mt-6 border-t border-gray-800 pt-4">
              <button onClick={() => setShowForm(false)} className="px-4 py-2 text-gray-400 hover:text-white">Cancel</button>
              <button onClick={handleSubmit} disabled={createMut.isPending} className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg disabled:opacity-50 font-semibold">
                {createMut.isPending ? 'Calculating & Saving...' : 'Generate RA Bill'}
              </button>
            </div>
          </div>
        </div>
      )}

      {isLoading ? <p className="text-gray-400">Loading...</p> : (
        <div className="bg-gray-900/50 border border-gray-800 rounded-xl overflow-x-auto">
          <table className="w-full text-sm text-left min-w-[900px]">
            <thead className="bg-gray-800/50 text-gray-400 uppercase text-xs">
              <tr>
                <th className="px-4 py-3">Bill #</th><th>Subcontractor</th><th>Project</th><th>Date</th>
                <th className="text-right">Gross (Cum.)</th><th className="text-right">Net (Curr.)</th>
                <th className="text-right">Retention</th><th className="text-right">TDS</th>
                <th className="text-right">Payable</th><th>Status</th><th>Action</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-800">
              {(bills || []).map(b => (
                <tr key={b.id} className="hover:bg-gray-800/30">
                  <td className="px-4 py-3 text-white font-mono text-xs">{b.billNumber}</td>
                  <td className="text-gray-300">{b.subcontractorName}</td>
                  <td className="text-gray-300 text-xs">{b.projectName}</td>
                  <td className="text-gray-400 text-xs">{new Date(b.billDate).toLocaleDateString()}</td>
                  <td className="text-right text-gray-300 font-mono text-xs">{fmt(b.grossBillValue)}</td>
                  <td className="text-right text-white font-mono text-xs">{fmt(b.netCurrentBill)}</td>
                  <td className="text-right text-orange-400 font-mono text-xs">{fmt(b.retentionAmount)}</td>
                  <td className="text-right text-red-400 font-mono text-xs">{fmt(b.tdsAmount)}</td>
                  <td className="text-right text-green-400 font-bold font-mono text-xs">{fmt(b.netPayable)}</td>
                  <td><span className={`px-2 py-0.5 rounded-full text-xs ${statusColors[b.status]}`}>{b.status}</span></td>
                  <td>
                    {nextStatus[b.status] && (
                      <button onClick={() => statusMut.mutate({ id: b.id, newStatus: nextStatus[b.status] })}
                        className="text-blue-400 hover:text-blue-300 text-xs flex items-center gap-1">
                        <TrendingUp size={12} /> → {nextStatus[b.status]}
                      </button>
                    )}
                    {b.status === 'Approved' && (
                       <span className="text-xs text-slate-500 block">Ready for Payment</span>
                    )}
                  </td>
                </tr>
              ))}
              {(bills || []).length === 0 && <tr><td colSpan={11} className="text-center py-8 text-gray-500"><FileText className="mx-auto mb-2 opacity-40" size={32} />No RA Bills found</td></tr>}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

// ── Reports Page ────────────────────────────────────────────────────────────
export function ReportsPage() {
  const [tab, setTab] = useState<'gst' | 'tds' | 'retention'>('gst');
  const { data: gst } = useGSTSummary();
  const { data: tds } = useTDSRegister();
  const { data: retention } = useRetentionSummary();
  const fmt = (n: number) => new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(n);

  return (
    <div className="p-6">
      <h1 className="text-2xl font-bold text-white mb-6">Compliance Reports</h1>
      <div className="flex gap-2 mb-6">
        {(['gst', 'tds', 'retention'] as const).map(t => (
          <button key={t} onClick={() => setTab(t)}
            className={`px-4 py-2 rounded-lg text-sm ${tab === t ? 'bg-blue-600 text-white' : 'bg-gray-800 text-gray-400 hover:text-white'}`}>
            {t === 'gst' ? 'GST Summary' : t === 'tds' ? 'TDS Register' : 'Retention Summary'}
          </button>
        ))}
      </div>

      {tab === 'gst' && (
        <div className="bg-gray-900/50 border border-gray-800 rounded-xl overflow-hidden">
          <table className="w-full text-sm text-left">
            <thead className="bg-gray-800/50 text-gray-400 uppercase text-xs">
              <tr><th className="px-4 py-3">GST Rate</th><th className="text-right">Taxable Amount</th><th className="text-right">GST Amount</th><th className="text-right">Transactions</th></tr>
            </thead>
            <tbody className="divide-y divide-gray-800">
              {(gst || []).map((g, i) => (
                <tr key={i} className="hover:bg-gray-800/30">
                  <td className="px-4 py-3 text-white">{g.gstRate}%</td>
                  <td className="text-right text-gray-300 font-mono">{fmt(g.taxableAmount)}</td>
                  <td className="text-right text-green-400 font-mono">{fmt(g.gstAmount)}</td>
                  <td className="text-right text-gray-400">{g.transactionCount}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {tab === 'tds' && (
        <div className="bg-gray-900/50 border border-gray-800 rounded-xl overflow-hidden">
          <table className="w-full text-sm text-left">
            <thead className="bg-gray-800/50 text-gray-400 uppercase text-xs">
              <tr><th className="px-4 py-3">Bill #</th><th>Subcontractor</th><th>PAN</th><th className="text-right">Gross Amount</th><th className="text-right">TDS Rate</th><th className="text-right">TDS Amount</th><th>Status</th></tr>
            </thead>
            <tbody className="divide-y divide-gray-800">
              {(tds || []).map((t, i) => (
                <tr key={i} className="hover:bg-gray-800/30">
                  <td className="px-4 py-3 text-white font-mono text-xs">{t.billNumber}</td>
                  <td className="text-gray-300">{t.subcontractorName}</td>
                  <td className="text-gray-400 font-mono text-xs">{t.pan || <span className="text-red-400 text-[10px]">No PAN - 20% Applied</span>}</td>
                  <td className="text-right text-gray-300 font-mono">{fmt(t.grossAmount)}</td>
                  <td className="text-right text-orange-400">{t.tdsRate}%</td>
                  <td className="text-right text-red-400 font-mono">{fmt(t.tdsAmount)}</td>
                  <td><span className={`px-2 py-0.5 rounded-full text-[10px] ${statusColors[t.status]}`}>{t.status}</span></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {tab === 'retention' && (
        <div className="bg-gray-900/50 border border-gray-800 rounded-xl overflow-hidden">
          <table className="w-full text-sm text-left">
            <thead className="bg-gray-800/50 text-gray-400 uppercase text-xs">
              <tr><th className="px-4 py-3">Subcontractor</th><th>Project</th><th className="text-right">Total Deducted</th><th className="text-right">Total Released</th><th className="text-right">Retention Balance</th></tr>
            </thead>
            <tbody className="divide-y divide-gray-800">
              {(retention || []).map((r, i) => (
                <tr key={i} className="hover:bg-gray-800/30">
                  <td className="px-4 py-3 text-white">{r.subcontractorName}</td>
                  <td className="text-gray-300">{r.projectName}</td>
                  <td className="text-right text-orange-400 font-mono">{fmt(r.totalDeducted)}</td>
                  <td className="text-right text-green-400 font-mono">{fmt(r.totalReleased)}</td>
                  <td className="text-right text-white font-bold font-mono">{fmt(r.balance)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

// ── Executive Dashboard ─────────────────────────────────────────────────────
export function ExecutiveDashboardPage() {
  const { data: dashboard, isLoading } = useExecutiveDashboard();
  const fmt = (n: number) => new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(n);

  if (isLoading || !dashboard) return <div className="p-6 text-gray-400 text-center animate-pulse mt-20">Loading executive dashboard...</div>;

  const cards = [
    { label: 'Total Projects', value: dashboard.totalProjects, icon: Building2, color: 'blue', sub: `${dashboard.activeProjects} active` },
    { label: 'Contract Value', value: fmt(dashboard.totalContractValue), icon: DollarSign, color: 'green' },
    { label: 'Stock Issues', value: dashboard.totalMaterials, icon: Package, color: 'purple', sub: `${dashboard.lowStockAlerts} low stock alerts` },
    { label: 'Pending GRNs', value: dashboard.pendingGRNs, icon: Truck, color: 'yellow', sub: `${dashboard.approvedGRNs} approved` },
    { label: 'RA Bills', value: dashboard.totalRABills, icon: FileText, color: 'cyan', sub: `Outstanding: ${fmt(dashboard.outstandingBillsAmount)}` },
    { label: 'Retention Fund', value: fmt(dashboard.totalRetentionBalance), icon: AlertTriangle, color: 'orange' },
    { label: 'Subcontractors', value: dashboard.totalSubcontractors, icon: Users, color: 'pink' },
  ];

  const colorMap: Record<string, string> = {
    blue: 'from-blue-500/10 to-blue-600/5 border-blue-500/20',
    green: 'from-green-500/10 to-green-600/5 border-green-500/20',
    purple: 'from-purple-500/10 to-purple-600/5 border-purple-500/20',
    yellow: 'from-yellow-500/10 to-yellow-600/5 border-yellow-500/20',
    cyan: 'from-cyan-500/10 to-cyan-600/5 border-cyan-500/20',
    orange: 'from-orange-500/10 to-orange-600/5 border-orange-500/20',
    pink: 'from-pink-500/10 to-pink-600/5 border-pink-500/20',
  };

  return (
    <div className="p-6">
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-white mb-2">Executive Overview</h1>
        <p className="text-slate-400">Project monitoring, compliance, and financial health</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        {cards.map((c, i) => (
          <div key={i} className={`bg-gradient-to-br ${colorMap[c.color]} border rounded-xl p-5 shadow-sm`}>
            <div className="flex items-center justify-between mb-3">
              <span className="text-slate-400 text-sm font-medium">{c.label}</span>
              <c.icon size={18} className="text-slate-500" />
            </div>
            <p className="text-2xl font-bold text-white tracking-tight">{c.value}</p>
            {c.sub && <p className="text-xs text-slate-500 mt-2 font-medium">{c.sub}</p>}
          </div>
        ))}
      </div>
    </div>
  );
}

import { useState } from 'react';
import { useMaterials, useDeleteMaterial, useImportMaterials } from '../api';
import type { Material } from '../types';
import { MaterialFormModal } from './MaterialFormModal';
import { Plus, Download, Upload, Pencil, Trash2, Search, Package } from 'lucide-react';
import { apiClient } from '@/lib/axiosClient';
import { toast } from '@/lib/toast';

export function MaterialListPage() {
  const [searchTerm, setSearchTerm] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');
  const [page] = useState(1);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingMaterial, setEditingMaterial] = useState<Material | null>(null);

  const { data, isLoading } = useMaterials(debouncedSearch, page, 50);
  const deleteMutation = useDeleteMaterial();
  const importMutation = useImportMaterials();

  const handleSearch = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearchTerm(e.target.value);
    setTimeout(() => {
      setDebouncedSearch(e.target.value);
    }, 500);
  };

  const handleDelete = (id: string, name: string) => {
    if (window.confirm(`Are you sure you want to delete material "${name}"?`)) {
      deleteMutation.mutate(id);
    }
  };

  const handleExport = async () => {
    try {
      const response = await apiClient.get('/api/v1/materials/export', { responseType: 'blob' });
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', 'MaterialMaster.xlsx');
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch {
      toast.error('Failed to export materials');
    }
  };

  const handleImport = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      importMutation.mutate(e.target.files[0], {
        onSuccess: () => { e.target.value = ''; },
      });
    }
  };

  return (
    <div className="p-6 max-w-7xl mx-auto space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-100">Material Master</h1>
          <p className="text-sm text-slate-400 mt-1">Manage global materials catalog across all projects</p>
        </div>
        <div className="flex gap-3">
          <button
            onClick={handleExport}
            className="flex items-center gap-2 border border-slate-700 text-slate-300 hover:bg-slate-800 px-4 py-2 rounded-lg font-medium transition-colors"
          >
            <Download className="w-4 h-4" /> Export
          </button>
          <div>
            <input type="file" id="excel-upload" className="hidden" accept=".xlsx,.xls" onChange={handleImport} disabled={importMutation.isPending} />
            <button
              onClick={() => document.getElementById('excel-upload')?.click()}
              disabled={importMutation.isPending}
              className="flex items-center gap-2 border border-slate-700 text-slate-300 hover:bg-slate-800 px-4 py-2 rounded-lg font-medium transition-colors disabled:opacity-50"
            >
              <Upload className="w-4 h-4" /> {importMutation.isPending ? 'Importing...' : 'Import'}
            </button>
          </div>
          <button
            onClick={() => { setEditingMaterial(null); setIsModalOpen(true); }}
            className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg font-medium transition-colors shadow-sm"
          >
            <Plus className="w-5 h-5" /> Add Material
          </button>
        </div>
      </div>

      <div className="flex items-center gap-2">
        <Search className="h-5 w-5 text-slate-500" />
        <input
          placeholder="Search by code, name, or description..."
          value={searchTerm}
          onChange={handleSearch}
          className="w-full max-w-sm rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
        />
      </div>

      {isLoading ? (
        <div className="grid gap-4 animate-pulse">
          {[1, 2, 3, 4].map(i => (
            <div key={i} className="h-14 bg-slate-800/50 rounded-lg border border-slate-800" />
          ))}
        </div>
      ) : data?.items.length === 0 ? (
        <div className="text-center py-20 bg-slate-900 border border-slate-800 rounded-xl">
          <Package className="w-12 h-12 text-slate-500 mx-auto mb-4" />
          <h3 className="text-lg font-medium text-slate-200">No materials found</h3>
          <p className="text-slate-400 mt-1">Add your first material or import from Excel</p>
          <button
            onClick={() => { setEditingMaterial(null); setIsModalOpen(true); }}
            className="mt-6 text-blue-400 hover:text-blue-300 font-medium"
          >
            + Add Material
          </button>
        </div>
      ) : (
        <div className="rounded-xl border border-slate-800 bg-slate-900 overflow-hidden">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-left">
              <thead className="text-xs text-slate-400 uppercase bg-slate-800/50 border-b border-slate-800">
                <tr>
                  <th className="px-4 py-3 font-medium">Code</th>
                  <th className="px-4 py-3 font-medium">Name</th>
                  <th className="px-4 py-3 font-medium">Category</th>
                  <th className="px-4 py-3 font-medium">Unit</th>
                  <th className="px-4 py-3 font-medium text-right">Reorder Lvl</th>
                  <th className="px-4 py-3 font-medium text-right">Actions</th>
                </tr>
              </thead>
              <tbody>
                {data?.items.map((m) => (
                  <tr key={m.id} className="border-b border-slate-800 last:border-0 hover:bg-slate-800/50 transition-colors">
                    <td className="px-4 py-3 font-mono text-xs text-slate-300">{m.code}</td>
                    <td className="px-4 py-3 font-medium text-slate-100">{m.name}</td>
                    <td className="px-4 py-3 text-slate-400">
                      <span className="px-2 py-0.5 rounded-full text-xs bg-slate-800 border border-slate-700">{m.category}</span>
                    </td>
                    <td className="px-4 py-3 text-slate-400">{m.unit}</td>
                    <td className="px-4 py-3 text-right text-slate-300">{m.reorderLevel}</td>
                    <td className="px-4 py-3 text-right">
                      <button
                        onClick={() => { setEditingMaterial(m); setIsModalOpen(true); }}
                        className="p-1.5 rounded-lg hover:bg-slate-700 text-slate-400 hover:text-slate-200 transition-colors mr-1"
                      >
                        <Pencil className="h-4 w-4" />
                      </button>
                      <button
                        onClick={() => handleDelete(m.id, m.name)}
                        className="p-1.5 rounded-lg hover:bg-red-900/30 text-slate-400 hover:text-red-400 transition-colors"
                      >
                        <Trash2 className="h-4 w-4" />
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <MaterialFormModal
        material={editingMaterial}
        isOpen={isModalOpen}
        onClose={() => { setIsModalOpen(false); setEditingMaterial(null); }}
      />
    </div>
  );
}

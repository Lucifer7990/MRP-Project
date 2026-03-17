import { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { X } from 'lucide-react';
import type { Material, CreateMaterialRequest } from '../types';
import { useCreateMaterial, useUpdateMaterial } from '../api';

interface Props {
  material?: Material | null;
  isOpen: boolean;
  onClose: () => void;
}

export function MaterialFormModal({ material, isOpen, onClose }: Props) {
  const isEditing = !!material;
  const createMutation = useCreateMaterial();
  const updateMutation = useUpdateMaterial(material?.id ?? '');

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<CreateMaterialRequest>({
    defaultValues: {
      code: '',
      name: '',
      category: 'Misc',
      unit: 'Nos',
      hsnCode: '',
      reorderLevel: 0,
      description: '',
    },
  });

  useEffect(() => {
    if (material) {
      reset({
        code: material.code,
        name: material.name,
        category: material.category,
        unit: material.unit,
        hsnCode: material.hsnCode || '',
        reorderLevel: material.reorderLevel,
        description: material.description || '',
      });
    } else {
      reset({
        code: '',
        name: '',
        category: 'Misc',
        unit: 'Nos',
        hsnCode: '',
        reorderLevel: 0,
        description: '',
      });
    }
  }, [material, reset, isOpen]);

  const onSubmit = (data: CreateMaterialRequest) => {
    const payload = { ...data, reorderLevel: Number(data.reorderLevel) };
    if (isEditing) {
      updateMutation.mutate({ ...payload, id: material!.id }, {
        onSuccess: () => { reset(); onClose(); },
      });
    } else {
      createMutation.mutate(payload, {
        onSuccess: () => { reset(); onClose(); },
      });
    }
  };

  if (!isOpen) return null;
  const isLoading = createMutation.isPending || updateMutation.isPending;
  const inputClass = "w-full rounded-lg border border-slate-700 bg-slate-800 p-2.5 text-slate-100 placeholder-slate-500 focus:border-blue-500 focus:ring-1 focus:ring-blue-500";

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 backdrop-blur-sm">
      <div className="w-full max-w-lg rounded-xl border border-slate-800 bg-slate-900 p-6 shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-800 pb-4">
          <h2 className="text-xl font-semibold text-slate-100">
            {isEditing ? 'Edit Material' : 'Add New Material'}
          </h2>
          <button onClick={onClose} className="rounded-lg p-2 hover:bg-slate-800 text-slate-400">
            <X className="h-5 w-5" />
          </button>
        </div>

        <form onSubmit={handleSubmit(onSubmit)} className="mt-6 space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div className="space-y-1">
              <label className="text-sm font-medium text-slate-300">Material Code *</label>
              <input
                {...register('code', { required: 'Code is required' })}
                className={inputClass}
                placeholder="E.g., MAT-001"
              />
              {errors.code && <p className="text-sm text-red-500">{errors.code.message}</p>}
            </div>
            <div className="space-y-1">
              <label className="text-sm font-medium text-slate-300">Name *</label>
              <input
                {...register('name', { required: 'Name is required' })}
                className={inputClass}
                placeholder="E.g., OPC Cement 53 Grade"
              />
              {errors.name && <p className="text-sm text-red-500">{errors.name.message}</p>}
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div className="space-y-1">
              <label className="text-sm font-medium text-slate-300">Category</label>
              <select {...register('category')} className={inputClass}>
                <option value="Cement">Cement</option>
                <option value="Steel">Steel</option>
                <option value="Aggregate">Aggregate</option>
                <option value="Electrical">Electrical</option>
                <option value="Plumbing">Plumbing</option>
                <option value="Finishing">Finishing</option>
                <option value="Misc">Misc</option>
              </select>
            </div>
            <div className="space-y-1">
              <label className="text-sm font-medium text-slate-300">Unit *</label>
              <input
                {...register('unit', { required: 'Unit is required' })}
                className={inputClass}
                placeholder="E.g., Bags, MT, Nos"
              />
              {errors.unit && <p className="text-sm text-red-500">{errors.unit.message}</p>}
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div className="space-y-1">
              <label className="text-sm font-medium text-slate-300">HSN Code</label>
              <input {...register('hsnCode')} className={inputClass} placeholder="E.g., 2523" />
            </div>
            <div className="space-y-1">
              <label className="text-sm font-medium text-slate-300">Reorder Level</label>
              <input
                type="number"
                step="0.01"
                {...register('reorderLevel', { valueAsNumber: true })}
                className={inputClass}
                placeholder="0"
              />
            </div>
          </div>

          <div className="space-y-1">
            <label className="text-sm font-medium text-slate-300">Description</label>
            <textarea
              {...register('description')}
              rows={3}
              className={inputClass}
              placeholder="Optional material details..."
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-800">
            <button
              type="button"
              onClick={onClose}
              className="rounded-lg px-4 py-2 text-sm font-medium text-slate-300 hover:bg-slate-800 transition-colors"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isLoading}
              className="rounded-lg bg-blue-600 px-4 py-2 text-sm font-medium text-white shadow-sm hover:bg-blue-700 focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 focus:ring-offset-slate-900 disabled:opacity-50 transition-colors"
            >
              {isLoading ? 'Saving...' : isEditing ? 'Save Changes' : 'Create Material'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

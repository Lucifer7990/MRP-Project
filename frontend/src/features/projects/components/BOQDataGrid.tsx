import React, { useRef } from 'react';
import { UploadCloud, Lock, FileText, CheckCircle2 } from 'lucide-react';
import { useProjectBOQ, useImportBOQ, useLockBOQ } from '../boqApi';

interface Props {
    projectId: string;
    isLocked: boolean;
}

export function BOQDataGrid({ projectId, isLocked }: Props) {
    const { data: boqItems, isLoading } = useProjectBOQ(projectId);
    const importMutation = useImportBOQ(projectId);
    const lockMutation = useLockBOQ(projectId);
    const fileInputRef = useRef<HTMLInputElement>(null);

    const handleFileUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
        const file = e.target.files?.[0];
        if (!file) return;

        await importMutation.mutateAsync(file);
        
        if (fileInputRef.current) {
            fileInputRef.current.value = ''; // Reset input
        }
    };

    const handleLock = async () => {
        if (window.confirm("Are you sure you want to lock this BOQ? No further direct imports or modifications will be allowed without formal revisions.")) {
            await lockMutation.mutateAsync();
        }
    };

    if (isLoading) {
        return (
            <div className="bg-slate-900 border border-slate-800 rounded-xl p-6 shadow-sm min-h-[400px] flex items-center justify-center">
                <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-500"></div>
            </div>
        );
    }

    const hasData = boqItems && boqItems.length > 0;
    const totalAmount = boqItems?.reduce((sum, item) => sum + item.amount, 0) || 0;

    return (
        <div className="bg-slate-900 border border-slate-800 rounded-xl shadow-sm overflow-hidden flex flex-col h-[600px]">
            {/* Header Actions */}
            <div className="p-4 border-b border-slate-800 flex items-center justify-between bg-slate-900/50">
                <div className="flex items-center gap-3 text-sm text-slate-300">
                    <span className="font-semibold text-slate-100">Total Value:</span>
                    <span className="text-emerald-400 font-bold">₹{totalAmount.toLocaleString('en-IN')}</span>
                    <span className="text-slate-600 px-2">•</span>
                    <span className="font-semibold text-slate-100">{boqItems?.length || 0} Items</span>
                </div>
                
                <div className="flex items-center gap-3">
                    {!isLocked && (
                        <>
                            <input
                                type="file"
                                accept=".xlsx, .xls"
                                className="hidden"
                                ref={fileInputRef}
                                onChange={handleFileUpload}
                                disabled={importMutation.isPending}
                            />
                            <button
                                onClick={() => fileInputRef.current?.click()}
                                disabled={importMutation.isPending}
                                className="bg-slate-800 hover:bg-slate-700 text-slate-200 px-3 py-1.5 rounded-lg text-sm font-medium flex items-center gap-2 transition-colors disabled:opacity-50"
                            >
                                <UploadCloud className="w-4 h-4" />
                                {importMutation.isPending ? 'Importing...' : 'Import Excel'}
                            </button>
                            
                            {hasData && (
                                <button
                                    onClick={handleLock}
                                    disabled={lockMutation.isPending}
                                    className="bg-emerald-600/10 hover:bg-emerald-600/20 text-emerald-500 border border-emerald-500/20 px-3 py-1.5 rounded-lg text-sm font-medium flex items-center gap-2 transition-colors"
                                >
                                    <CheckCircle2 className="w-4 h-4" />
                                    Lock BOQ
                                </button>
                            )}
                        </>
                    )}
                    
                    {isLocked && (
                        <div className="flex items-center gap-2 text-amber-500 text-sm font-medium px-3 py-1.5 bg-amber-500/10 rounded-lg border border-amber-500/20">
                            <Lock className="w-4 h-4" />
                            Read Only
                        </div>
                    )}
                </div>
            </div>

            {/* Data Grid */}
            <div className="flex-1 overflow-auto">
                {!hasData ? (
                    <div className="h-full flex items-center justify-center text-center p-6">
                        <div>
                            <div className="w-16 h-16 bg-slate-800/50 text-slate-500 rounded-2xl flex items-center justify-center mx-auto mb-4 border border-slate-700/50">
                                <FileText className="w-8 h-8" />
                            </div>
                            <h3 className="text-lg font-medium text-slate-200">No BOQ Data</h3>
                            <p className="text-slate-400 mt-1 max-w-sm mx-auto text-sm">
                                Import an Excel file containing Item Code, Description, Unit, Quantity, and Rate columns.
                            </p>
                        </div>
                    </div>
                ) : (
                    <table className="w-full text-left text-sm whitespace-nowrap">
                        <thead className="bg-slate-800/50 text-slate-400 sticky top-0 z-10 backdrop-blur-sm shadow-sm">
                            <tr>
                                <th className="px-4 py-3 font-medium border-b border-slate-800">#</th>
                                <th className="px-4 py-3 font-medium border-b border-slate-800">Item Code</th>
                                <th className="px-4 py-3 font-medium border-b border-slate-800 w-full">Description</th>
                                <th className="px-4 py-3 font-medium border-b border-slate-800">Unit</th>
                                <th className="px-4 py-3 font-medium border-b border-slate-800 text-right">Qty</th>
                                <th className="px-4 py-3 font-medium border-b border-slate-800 text-right">Rate (₹)</th>
                                <th className="px-4 py-3 font-medium border-b border-slate-800 text-right">Amount (₹)</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-slate-800/50">
                            {boqItems.map((item, idx) => (
                                <tr key={item.id} className="hover:bg-slate-800/30 transition-colors">
                                    <td className="px-4 py-3 text-slate-500">{idx + 1}</td>
                                    <td className="px-4 py-3 text-slate-300 font-mono text-xs">{item.itemCode}</td>
                                    <td className="px-4 py-3 text-slate-200 whitespace-normal min-w-[300px]">{item.description}</td>
                                    <td className="px-4 py-3 text-slate-400">{item.unit}</td>
                                    <td className="px-4 py-3 text-slate-200 text-right font-medium">{item.quantityBOQ.toLocaleString('en-IN', { maximumFractionDigits: 2 })}</td>
                                    <td className="px-4 py-3 text-slate-400 text-right">{item.rate.toLocaleString('en-IN', { maximumFractionDigits: 2 })}</td>
                                    <td className="px-4 py-3 text-emerald-400 text-right font-medium">{item.amount.toLocaleString('en-IN', { maximumFractionDigits: 2 })}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>
        </div>
    );
}

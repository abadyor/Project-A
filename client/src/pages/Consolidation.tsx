import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import consolidationService from '../services/consolidationService';
import type { CreateConsolidationRun } from '../services/consolidationService';
import companyService from '../services/companyService';
import { TrendingUp, Play, Plus } from 'lucide-react';
import { Modal } from '../components/Modal';

export default function Consolidation() {
    const [showCreateModal, setShowCreateModal] = useState(false);
    const queryClient = useQueryClient();

    const { data: runs, isLoading } = useQuery({
        queryKey: ['consolidationRuns'],
        queryFn: () => consolidationService.getAllRuns(),
    });

    const executeMutation = useMutation({
        mutationFn: (id: number) => consolidationService.executeConsolidation(id),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['consolidationRuns'] });
            alert('تم تنفيذ الدمج بنجاح');
        },
        onError: (error: any) => {
            alert(error.response?.data?.message || 'فشل تنفيذ الدمج');
        },
    });

    const getStatusColor = (status: string) => {
        switch (status) {
            case 'Completed': return 'bg-green-100 text-green-700';
            case 'InProgress': return 'bg-blue-100 text-blue-700';
            case 'Draft': return 'bg-gray-100 text-gray-700';
            default: return 'bg-gray-100 text-gray-700';
        }
    };

    const getStatusLabel = (status: string) => {
        switch (status) {
            case 'Completed': return 'مكتمل';
            case 'InProgress': return 'قيد التنفيذ';
            case 'Draft': return 'مسودة';
            default: return status;
        }
    };

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <div className="flex items-center gap-3">
                    <div className="p-3 bg-indigo-100 rounded-xl">
                        <TrendingUp className="w-6 h-6 text-indigo-600" />
                    </div>
                    <div>
                        <h1 className="text-2xl font-bold text-gray-900">الدمج المالي</h1>
                        <p className="text-gray-500 text-sm">دمج القوائم المالية من جميع الشركات التابعة</p>
                    </div>
                </div>
                <button
                    onClick={() => setShowCreateModal(true)}
                    className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl hover:bg-blue-700 transition-colors"
                >
                    <Plus className="w-4 h-4" />
                    <span>عملية دمج جديدة</span>
                </button>
            </div>

            <div className="grid grid-cols-1 gap-4">
                {isLoading ? (
                    <div className="p-8 text-center">
                        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mx-auto"></div>
                    </div>
                ) : runs && runs.length > 0 ? (
                    runs.map((run) => (
                        <div key={run.id} className="bg-white rounded-xl border border-gray-200 p-6 hover:shadow-lg transition-shadow">
                            <div className="flex items-start justify-between mb-4">
                                <div>
                                    <h3 className="text-lg font-semibold text-gray-900">{run.runName}</h3>
                                    <p className="text-sm text-gray-500 mt-1">{run.runNumber}</p>
                                </div>
                                <span className={`px-3 py-1 rounded-full text-sm font-medium ${getStatusColor(run.status)}`}>
                                    {getStatusLabel(run.status)}
                                </span>
                            </div>

                            <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-4">
                                <div>
                                    <p className="text-xs text-gray-500 mb-1">من تاريخ</p>
                                    <p className="text-sm font-medium">{new Date(run.periodStartDate).toLocaleDateString('ar-SA')}</p>
                                </div>
                                <div>
                                    <p className="text-xs text-gray-500 mb-1">إلى تاريخ</p>
                                    <p className="text-sm font-medium">{new Date(run.periodEndDate).toLocaleDateString('ar-SA')}</p>
                                </div>
                                <div>
                                    <p className="text-xs text-gray-500 mb-1">الشركة القابضة</p>
                                    <p className="text-sm font-medium">{run.holdingCompanyName}</p>
                                </div>
                                <div>
                                    <p className="text-xs text-gray-500 mb-1">عدد الشركات</p>
                                    <p className="text-sm font-medium">{run.companies.length}</p>
                                </div>
                            </div>

                            <div className="flex items-center gap-2">
                                {run.status === 'Draft' && (
                                    <button
                                        onClick={() => executeMutation.mutate(run.id)}
                                        disabled={executeMutation.isPending}
                                        className="flex items-center gap-2 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors disabled:opacity-50"
                                    >
                                        <Play className="w-4 h-4" />
                                        <span>تنفيذ الدمج</span>
                                    </button>
                                )}
                            </div>
                        </div>
                    ))
                ) : (
                    <div className="text-center py-12 bg-white rounded-xl border border-gray-200">
                        <p className="text-gray-500">لا توجد عمليات دمج</p>
                    </div>
                )}
            </div>

            {showCreateModal && (
                <CreateConsolidationModal
                    onClose={() => setShowCreateModal(false)}
                    onSuccess={() => {
                        setShowCreateModal(false);
                        queryClient.invalidateQueries({ queryKey: ['consolidationRuns'] });
                    }}
                />
            )}
        </div>
    );
}

function CreateConsolidationModal({ onClose, onSuccess }: { onClose: () => void; onSuccess: () => void }) {
    const { data: companies } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll,
    });

    const [formData, setFormData] = useState<CreateConsolidationRun>({
        runName: '',
        consolidationType: 0, // Monthly enum value
        periodStartDate: '',
        periodEndDate: '',
        holdingCompanyId: 0,
        companyIds: [],
    });

    const [selectedCompanyIds, setSelectedCompanyIds] = useState<number[]>([]);

    const createMutation = useMutation({
        mutationFn: (data: CreateConsolidationRun) => consolidationService.createRun(data),
        onSuccess: () => {
            onSuccess();
        },
        onError: (error: any) => {
            alert(error.response?.data?.message || 'فشل إنشاء عملية الدمج');
        },
    });

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        
        if (formData.holdingCompanyId === 0) {
            alert('يرجى اختيار الشركة القابضة');
            return;
        }

        if (selectedCompanyIds.length === 0) {
            alert('يرجى اختيار شركة تابعة واحدة على الأقل');
            return;
        }

        const dataToSend: CreateConsolidationRun = {
            ...formData,
            consolidationType: typeof formData.consolidationType === 'string' 
                ? parseInt(formData.consolidationType) 
                : formData.consolidationType,
            companyIds: selectedCompanyIds,
        };

        createMutation.mutate(dataToSend);
    };

    return (
        <Modal isOpen={true} onClose={onClose} title="عملية دمج جديدة">
            <form onSubmit={handleSubmit} className="space-y-4">
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">اسم العملية</label>
                    <input
                        type="text"
                        value={formData.runName}
                        onChange={(e) => setFormData({ ...formData, runName: e.target.value })}
                        required
                        className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                    />
                </div>
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">الشركة القابضة</label>
                    <select
                        value={formData.holdingCompanyId}
                        onChange={(e) => {
                            const companyId = parseInt(e.target.value);
                            setFormData({ ...formData, holdingCompanyId: companyId });
                            // Reset selected companies when holding company changes
                            setSelectedCompanyIds([]);
                        }}
                        required
                        className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                    >
                        <option value="0">اختر الشركة القابضة</option>
                        {companies?.filter(c => c.type === 0).map(company => (
                            <option key={company.id} value={company.id}>{company.companyName}</option>
                        ))}
                    </select>
                </div>
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">الشركات التابعة</label>
                    <select
                        multiple
                        value={selectedCompanyIds.map(String)}
                        onChange={(e) => {
                            const selected = Array.from(e.target.selectedOptions, option => parseInt(option.value));
                            setSelectedCompanyIds(selected);
                        }}
                        className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none min-h-[100px]"
                    >
                        {companies?.filter(c => c.type !== 0 && c.isActive).map(company => (
                            <option key={company.id} value={company.id.toString()}>{company.companyName}</option>
                        ))}
                    </select>
                    <p className="text-xs text-gray-500 mt-1">اضغط Ctrl (أو Cmd على Mac) لاختيار عدة شركات</p>
                </div>
                <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">نوع الدمج</label>
                    <select
                        value={formData.consolidationType}
                        onChange={(e) => setFormData({ ...formData, consolidationType: parseInt(e.target.value) })}
                        className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                    >
                        <option value="0">شهري</option>
                        <option value="1">ربع سنوي</option>
                        <option value="2">سنوي</option>
                        <option value="3">مخصص</option>
                    </select>
                </div>
                <div className="grid grid-cols-2 gap-4">
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-2">من تاريخ</label>
                        <input
                            type="date"
                            value={formData.periodStartDate}
                            onChange={(e) => setFormData({ ...formData, periodStartDate: e.target.value })}
                            required
                            className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                        />
                    </div>
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-2">إلى تاريخ</label>
                        <input
                            type="date"
                            value={formData.periodEndDate}
                            onChange={(e) => setFormData({ ...formData, periodEndDate: e.target.value })}
                            required
                            className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                        />
                    </div>
                </div>
                <div className="flex justify-end gap-2 pt-4">
                    <button
                        type="button"
                        onClick={onClose}
                        className="px-4 py-2 text-gray-600 border border-gray-200 rounded-lg hover:bg-gray-50"
                    >
                        إلغاء
                    </button>
                    <button
                        type="submit"
                        disabled={createMutation.isPending}
                        className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50"
                    >
                        {createMutation.isPending ? 'جاري الإنشاء...' : 'إنشاء'}
                    </button>
                </div>
            </form>
        </Modal>
    );
}


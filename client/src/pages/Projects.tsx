import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import projectService from '../services/projectService';
import companyService from '../services/companyService';
import customerService from '../services/customerService';
import { Plus, Trash2, Edit2, FolderKanban, Calendar, Wallet, CheckCircle2, Clock } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

const Projects = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: projects, isLoading } = useQuery({ queryKey: ['projects'], queryFn: projectService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });
    const { data: customers } = useQuery({ queryKey: ['customers'], queryFn: customerService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? projectService.update(editingItem.id, data)
            : projectService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['projects'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'projectName', label: 'اسم المشروع', type: 'text', required: true },
        { name: 'projectCode', label: 'كود المشروع', type: 'text', required: true },
        { name: 'projectDescription', label: 'الوصف والملخص', type: 'textarea' },
        { name: 'contractNumber', label: 'رقم العقد', type: 'text', required: true },
        { name: 'contractValue', label: 'قيمة العقد', type: 'number', required: true },
        { name: 'contractDate', label: 'تاريخ العقد', type: 'date', required: true },
        { name: 'startDate', label: 'تاريخ البدء', type: 'date', required: true },
        { name: 'endDate', label: 'تاريخ الانتهاء المتوقع', type: 'date' },
        { name: 'totalBudget', label: 'الميزانية التقديرية', type: 'number', required: true },
        {
            name: 'companyId',
            label: 'الجهة المنفذة (الشركة)',
            type: 'select',
            required: true,
            options: companies?.map(c => ({ value: c.id, label: c.companyName })) || []
        },
        {
            name: 'customerId',
            label: 'العميل',
            type: 'select',
            required: true,
            options: customers?.map(c => ({ value: c.id, label: c.customerName })) || []
        },
        {
            name: 'status',
            label: 'الحالة',
            type: 'select',
            options: [
                { value: 0, label: 'نشط' },
                { value: 1, label: 'مكتمل' },
                { value: 2, label: 'متوقف' },
                { value: 3, label: 'ملغي' }
            ]
        },
    ];

    const stats = [
        { label: 'إجمالي المشاريع', value: projects?.length || 0, icon: <FolderKanban className="text-blue-600" />, color: 'bg-blue-50' },
        { label: 'مشاريع نشطة', value: projects?.filter(p => p.status === 0).length || 0, icon: <Clock className="text-amber-600" />, color: 'bg-amber-50' },
        { label: 'مكتملة', value: projects?.filter(p => p.status === 1).length || 0, icon: <CheckCircle2 className="text-emerald-600" />, color: 'bg-emerald-50' },
        { label: 'إجمالي الميزانيات', value: `${((projects || []).reduce((acc, p) => acc + (p.totalBudget || 0), 0) / 1000000 || 0).toFixed(1)}M`, icon: <Wallet className="text-purple-600" />, color: 'bg-purple-50' },
    ];

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">إدارة المشاريع</h1>
                    <p className="text-gray-500 mt-1">تخطيط ومتابعة وتقييم أداء المشاريع القائمة.</p>
                </div>
                <button
                    onClick={() => { setEditingItem(null); setIsModalOpen(true); }}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> مشروع جديد
                </button>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
                {stats.map((s, i) => (
                    <GlassCard key={i} className="py-4 px-6 flex items-center gap-4">
                        <div className={`p-3 rounded-2xl ${s.color}`}>{s.icon}</div>
                        <div>
                            <p className="text-xs font-bold text-gray-400 uppercase tracking-wider">{s.label}</p>
                            <p className="text-2xl font-black text-gray-900 leading-tight">{s.value}</p>
                        </div>
                    </GlassCard>
                ))}
            </div>

            <GlassCard title="جدول المشاريع">
                <DataGrid
                    isLoading={isLoading}
                    data={projects || []}
                    columns={[
                        {
                            header: 'المشروع',
                            accessor: (item) => (
                                <div className="flex flex-col">
                                    <span className="font-bold text-gray-900">{item.projectName}</span>
                                    <span className="text-[10px] font-mono text-gray-400 uppercase tracking-tighter">{item.projectCode}</span>
                                </div>
                            )
                        },
                        {
                            header: 'العميل',
                            accessor: (item) => item.customerName || item.customerId,
                            className: 'text-xs text-gray-500 max-w-[150px] truncate'
                        },
                        {
                            header: 'الحالة',
                            accessor: (item) => (
                                <span className={`px-2 py-1 rounded-lg text-xs font-bold ${item.status === 0 ? 'bg-emerald-50 text-emerald-600' :
                                    item.status === 2 ? 'bg-amber-50 text-amber-600' : 'bg-gray-50 text-gray-500'
                                    }`}>
                                    {['نشط', 'مكتمل', 'متوقف', 'ملغي'][item.status] || item.status}
                                </span>
                            )
                        },
                        {
                            header: 'الميزانية',
                            accessor: (item) => (
                                <div className="flex flex-col gap-0.5">
                                    <span className="text-xs font-bold text-gray-900">{item.totalBudget.toLocaleString()}</span>
                                    <span className="text-[9px] text-gray-400">التكلفة: {item.actualCost.toLocaleString()}</span>
                                </div>
                            )
                        },
                        {
                            header: 'تاريخ البدء',
                            accessor: (item) => (
                                <div className="flex items-center gap-1.5 text-xs text-gray-400">
                                    <Calendar size={12} />
                                    {new Date(item.startDate).toLocaleDateString('ar-EG')}
                                </div>
                            )
                        }
                    ]}
                    actions={(item) => (
                        <div className="flex items-center gap-2">
                            <button
                                onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }}
                                className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg transition-colors"
                            >
                                <Edit2 size={16} />
                            </button>
                            <button
                                onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) projectService.delete(item.id).then(() => queryClient.invalidateQueries({ queryKey: ['projects'] })); }}
                                className="p-2 hover:bg-red-50 text-red-600 rounded-lg transition-colors"
                            >
                                <Trash2 size={16} />
                            </button>
                        </div>
                    )}
                />
            </GlassCard>

            <Modal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                title={editingItem ? 'تعديل بيانات المشروع' : 'إضافة مشروع جديد'}
                maxWidth="2xl"
            >
                <EntityForm
                    fields={fields}
                    initialData={editingItem ? {
                        ...editingItem,
                        startDate: editingItem.startDate?.split('T')[0],
                        endDate: editingItem.endDate?.split('T')[0]
                    } : { status: 0, percentageCompleted: 0 }}
                    onSubmit={(data) => {
                        const { customer, company, entryDetails, projectBudgets, provisions, actualCost, percentageCompleted, ...rest } = data;
                        const sanitizedData = {
                            ...rest,
                            companyId: Number(data.companyId || (companies && companies[0]?.id) || 0),
                            customerId: Number(data.customerId || (customers && customers[0]?.id) || 0),
                            status: Number(data.status || 0),
                            contractValue: Number(data.contractValue || 0),
                            totalBudget: Number(data.totalBudget || 0)
                        };
                        mutation.mutate(sanitizedData);
                    }}
                    onCancel={() => setIsModalOpen(false)}
                    isLoading={mutation.isPending}
                />
            </Modal>
        </div>
    );
};

export default Projects;

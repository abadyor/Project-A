import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { employeeService } from '../services/hrService';
import companyService from '../services/companyService';
import { Users, Plus, Edit2, Trash2, Briefcase, Calendar } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

const Employees = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: employees, isLoading } = useQuery({ queryKey: ['employees'], queryFn: employeeService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? employeeService.update(editingItem.id, data)
            : employeeService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['employees'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'employeeCode', label: 'كود الموظف', type: 'text', required: true },
        { name: 'employeeNameAR', label: 'الاسم (عربي)', type: 'text', required: true },
        { name: 'employeeNameEN', label: 'الاسم (إنجليزي)', type: 'text' },
        { name: 'nationalId', label: 'الرقم الوطني', type: 'text', required: true },
        { name: 'position', label: 'المسمى الوظيفي', type: 'text' },
        { name: 'department', label: 'القسم', type: 'text' },
        { name: 'basicSalary', label: 'الراتب الأساسي', type: 'number', required: true },
        { name: 'bankAccountNumber', label: 'رقم حساب المصرف', type: 'text' },
        {
            name: 'companyId',
            label: 'الشركة',
            type: 'select',
            required: true,
            options: companies?.map(c => ({ value: c.id, label: c.companyName })) || []
        },
        { name: 'isActive', label: 'نشط', type: 'checkbox' }
    ];

    const stats = [
        { label: 'إجمالي الموظفين', value: employees?.length || 0, icon: <Users className="text-blue-600" />, color: 'bg-blue-50' },
        { label: 'نشط', value: employees?.filter(e => e.isActive).length || 0, icon: <Briefcase className="text-emerald-600" />, color: 'bg-emerald-50' },
        { label: 'الرواتب (شهري)', value: (employees?.reduce((acc, e) => acc + (e.basicSalary || 0), 0) || 0).toLocaleString(), icon: <Calendar className="text-purple-600" />, color: 'bg-purple-50' },
    ];

    return (
        <div className="space-y-8 duration-700 animate-in fade-in slide-in-from-bottom-4">
            <div className="flex flex-col justify-between gap-4 md:flex-row md:items-center">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">الموارد البشرية</h1>
                    <p className="mt-1 text-gray-500">إدارة الموظفين والرواتب والهيكل التنظيمي.</p>
                </div>
                <button
                    onClick={() => { setEditingItem(null); setIsModalOpen(true); }}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> موظف جديد
                </button>
            </div>

            <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                {stats.map((s, i) => (
                    <GlassCard key={i} className="flex items-center gap-4 px-6 py-4">
                        <div className={`p-3 rounded-2xl ${s.color}`}>{s.icon}</div>
                        <div>
                            <p className="text-xs font-bold tracking-wider text-gray-400 uppercase">{s.label}</p>
                            <p className="text-2xl font-black leading-tight text-gray-900">{s.value}</p>
                        </div>
                    </GlassCard>
                ))}
            </div>

            <GlassCard title="دليل الموظفين">
                <DataGrid
                    isLoading={isLoading}
                    data={employees || []}
                    columns={[
                        {
                            header: 'الموظف',
                            accessor: (item: any) => (
                                <div className="flex items-center gap-3">
                                    <div className="flex items-center justify-center w-10 h-10 font-bold text-blue-600 bg-blue-100 rounded-full">
                                        {item.employeeNameAR?.[0] || 'E'}
                                    </div>
                                    <div className="flex flex-col">
                                        <span className="font-bold text-gray-900">{item.employeeNameAR || item.employeeNameEN || item.employeeCode}</span>
                                        <span className="text-xs text-gray-500">{item.employeeCode}</span>
                                    </div>
                                </div>
                            )
                        },
                        {
                            header: 'المسمى والمركز',
                            accessor: (item: any) => (
                                <div className="flex flex-col">
                                    <span className="text-sm font-medium text-gray-900">{item.position || '-'}</span>
                                    <span className="text-[10px] text-gray-400 uppercase tracking-tighter">{item.department || '-'}</span>
                                </div>
                            )
                        },
                        {
                            header: 'الراتب الأساسي',
                            accessor: (item: any) => <span className="font-mono font-bold text-gray-900">{(item.basicSalary || 0).toLocaleString()}</span>
                        },
                        {
                            header: 'الرقم الوطني',
                            accessor: (item: any) => <span className="font-mono text-xs text-gray-500">{item.nationalId}</span>
                        }
                    ]}
                    actions={(item) => (
                        <div className="flex items-center gap-2">
                            <button
                                onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }}
                                className="p-2 text-blue-600 transition-colors rounded-lg hover:bg-blue-50"
                            >
                                <Edit2 size={16} />
                            </button>
                            <button
                                onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) employeeService.delete(item.id).then(() => queryClient.invalidateQueries({ queryKey: ['employees'] })); }}
                                className="p-2 text-red-600 transition-colors rounded-lg hover:bg-red-50"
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
                title={editingItem ? 'تعديل بيانات موظف' : 'إضافة موظف جديد'}
                maxWidth="2xl"
            >
                <EntityForm
                    fields={fields}
                    initialData={editingItem ? {
                        ...editingItem,
                        hireDate: editingItem.hireDate?.split('T')[0]
                    } : {}}
                    onSubmit={(data) => {
                        const { company, payrolls, ...rest } = data;
                        const sanitizedData = {
                            ...rest,
                            basicSalary: Number(data.basicSalary || 0),
                            companyId: Number(data.companyId || (companies && companies[0]?.id) || 0)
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

export default Employees;

import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { chartOfAccountsService } from '../services/chart-of-accounts-api';
import companyService from '../services/companyService';
import { Plus, Edit2, Trash2, ChevronLeft, Scale } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';
import { PermissionGuard } from '../components/PermissionGuard';

const ChartOfAccounts = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: accounts, isLoading } = useQuery({ queryKey: ['accounts'], queryFn: chartOfAccountsService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? chartOfAccountsService.update(editingItem.id, data)
            : chartOfAccountsService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['accounts'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'accountCode', label: 'كود الحساب', type: 'text', required: true, placeholder: 'مثال: 101' },
        { name: 'accountNameAR', label: 'اسم الحساب (عربي)', type: 'text', required: true },
        { name: 'accountNameEN', label: 'اسم الحساب (EN)', type: 'text' },
        {
            name: 'parentAccountId',
            label: 'الحساب الأب',
            type: 'select',
            options: accounts?.filter(a => a.level < 4).map(a => ({ value: a.id, label: `${a.accountCode} - ${a.accountNameAR}` })) || []
        },
        {
            name: 'type',
            label: 'نوع الحساب',
            type: 'select',
            options: [
                { value: 0, label: 'أصول' },
                { value: 1, label: 'خصوم' },
                { value: 2, label: 'حقوق ملكية' },
                { value: 3, label: 'إيرادات' },
                { value: 4, label: 'مصاريف' }
            ]
        },
        {
            name: 'accountNature',
            label: 'طبيعة الحساب',
            type: 'select',
            options: [
                { value: 0, label: 'مدين (Debit)' },
                { value: 1, label: 'دائن (Credit)' }
            ]
        },
        {
            name: 'companyId',
            label: 'الشركة',
            type: 'select',
            required: true,
            options: companies?.map((c: any) => ({ value: c.id, label: c.companyName })) || []
        },
        { name: 'taxable', label: 'خاضع للضريبة؟', type: 'checkbox' },
        { name: 'isActive', label: 'نشط', type: 'checkbox' },
    ];

    const sortedAccounts = accounts?.sort((a, b) => a.accountCode.localeCompare(b.accountCode));

    return (
        <div className="space-y-8 duration-700 animate-in fade-in slide-in-from-bottom-4">
            <div className="flex flex-col justify-between gap-4 md:flex-row md:items-center">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">دليل الحسابات</h1>
                    <p className="mt-1 text-gray-500">تنظيم وهيكلة الشجرة المحاسبية للنظام.</p>
                </div>
                <PermissionGuard
                    module="ChartOfAccounts"
                    permissionType="Create"
                    fallback={
                        <div className="px-4 py-2 text-sm text-gray-500 bg-gray-100 rounded-lg">
                            ليس لديك صلاحية إضافة حسابات
                        </div>
                    }
                >
                    <button
                        onClick={() => { setEditingItem(null); setIsModalOpen(true); }}
                        className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                    >
                        <Plus size={20} /> إضافة حساب
                    </button>
                </PermissionGuard>
            </div>

            <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
                <GlassCard className="lg:col-span-2" title="شجرة الحسابات">
                    <DataGrid
                        isLoading={isLoading}
                        data={sortedAccounts || []}
                        columns={[
                            {
                                header: 'الكود والاسم',
                                accessor: (item) => (
                                    <div className="flex items-center gap-3">
                                        <span
                                            style={{ paddingRight: `${item.level * 1.5}rem` }}
                                            className={`font-mono text-sm ${item.level < 4 ? 'text-blue-600 font-black' : 'text-gray-400'}`}
                                        >
                                            {item.accountCode}
                                        </span>
                                        <span className={`${item.level < 4 ? 'font-black text-gray-900' : 'text-gray-600 font-medium'}`}>
                                            {item.accountNameAR}
                                        </span>
                                    </div>
                                )
                            },
                            {
                                header: 'النوع / الطبيعة',
                                accessor: (item) => (
                                    <div className="flex flex-wrap gap-1">
                                        <span className="px-2 py-0.5 bg-gray-100 text-gray-600 rounded-md text-[10px] font-bold">
                                            {['أصول', 'خصوم', 'حقوق ملكية', 'إيرادات', 'مصاريف'][item.type]}
                                        </span>
                                        <span className={`px-2 py-0.5 rounded-md text-[10px] font-bold ${item.accountNature === 0 ? 'bg-blue-50 text-blue-600' : 'bg-amber-50 text-amber-600'}`}>
                                            {item.accountNature === 0 ? 'مدين' : 'دائن'}
                                        </span>
                                    </div>
                                )
                            }
                        ]}
                        actions={(item) => (
                            <div className="flex items-center gap-2">
                                <PermissionGuard module="ChartOfAccounts" permissionType="Update">
                                    <button
                                        onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }}
                                        className="p-2 text-blue-600 transition-colors rounded-lg hover:bg-blue-50"
                                        title="تعديل"
                                    >
                                        <Edit2 size={16} />
                                    </button>
                                </PermissionGuard>
                                <PermissionGuard module="ChartOfAccounts" permissionType="Delete">
                                    <button
                                        onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) chartOfAccountsService.delete(item.id).then(() => queryClient.invalidateQueries({ queryKey: ['accounts'] })); }}
                                        className="p-2 text-red-600 transition-colors rounded-lg hover:bg-red-50"
                                        title="حذف"
                                    >
                                        <Trash2 size={16} />
                                    </button>
                                </PermissionGuard>
                            </div>
                        )}
                    />
                </GlassCard>

                <div className="space-y-6">
                    <GlassCard title="إحصائيات الملف" className="text-white bg-blue-600 border-none shadow-blue-200">
                        <div className="flex items-center justify-between mb-4">
                            <Scale size={32} className="opacity-50" />
                            <div className="text-right">
                                <p className="text-xs font-bold tracking-widest text-blue-100 uppercase">إجمالي الحسابات</p>
                                <p className="text-4xl font-black">{accounts?.length || 0}</p>
                            </div>
                        </div>
                        <div className="pt-4 space-y-3 text-sm border-t border-blue-500/30">
                            <div className="flex justify-between">
                                <span className="text-blue-100">حسابات رئيسية</span>
                                <span className="font-bold">{accounts?.filter(a => a.level < 4).length || 0}</span>
                            </div>
                            <div className="flex justify-between">
                                <span className="text-blue-100">حسابات فرعية</span>
                                <span className="font-bold">{accounts?.filter(a => a.level === 4).length || 0}</span>
                            </div>
                        </div>
                    </GlassCard>

                    <GlassCard title="روابط سريعة">
                        <div className="space-y-2">
                            <button className="flex items-center justify-between w-full p-3 text-sm font-medium text-right text-gray-600 transition-colors hover:bg-gray-50 rounded-xl group">
                                طباعة الدليل كامل
                                <ChevronLeft size={16} className="text-gray-300 transition-colors group-hover:text-blue-600" />
                            </button>
                            <button className="flex items-center justify-between w-full p-3 text-sm font-medium text-right text-gray-600 transition-colors hover:bg-gray-50 rounded-xl group">
                                تصدير إلى Excel
                                <ChevronLeft size={16} className="text-gray-300 transition-colors group-hover:text-blue-600" />
                            </button>
                        </div>
                    </GlassCard>
                </div>
            </div>

            <Modal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                title={editingItem ? 'تعديل بيانات الحساب' : 'إضافة حساب جديد'}
                maxWidth="2xl"
            >
                <EntityForm
                    fields={fields}
                    initialData={editingItem ? editingItem : { type: 0, accountNature: 0, companyId: 0, taxable: false }}
                    onSubmit={(data) => {
                        const { ...rest } = data;
                        const sanitizedData = {
                            ...rest,
                            parentAccountId: data.parentAccountId && data.parentAccountId !== '' ? Number(data.parentAccountId) : null,
                            type: Number(data.type ?? 0),
                            accountNature: Number(data.accountNature ?? 0),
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

export default ChartOfAccounts;

import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import bankService from '../services/bankingService';
import companyService from '../services/companyService';
import { Landmark, Plus, Edit2, Trash2 } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

const Banking = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: accounts, isLoading } = useQuery({ queryKey: ['bankAccounts'], queryFn: bankService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? bankService.update(editingItem.id, data)
            : bankService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['bankAccounts'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const deleteMutation = useMutation({
        mutationFn: bankService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['bankAccounts'] })
    });

    const fields: FieldConfig[] = [
        { name: 'bankName', label: 'اسم البنك', type: 'text', required: true },
        { name: 'branchName', label: 'الفرع', type: 'text' },
        { name: 'accountNumber', label: 'رقم الحساب', type: 'text', required: true },
        {
            name: 'accountType',
            label: 'نوع الحساب',
            type: 'select',
            required: true,
            options: [
                { value: 0, label: 'جاري (Checking)' },
                { value: 1, label: 'توفير (Savings)' },
                { value: 2, label: 'وديعة (Fixed Deposit)' },
                { value: 3, label: 'بطاقة ائتمان (Credit Card)' }
            ]
        },
        { name: 'currencyCode', label: 'العملة', type: 'text', required: true, placeholder: 'USD, LYD...' },
        { name: 'openingBalance', label: 'الرصيد الافتتاحي', type: 'number', required: true },
        {
            name: 'companyId',
            label: 'الشركة',
            type: 'select',
            required: true,
            options: companies?.map(c => ({ value: c.id, label: c.companyName })) || []
        },
        { name: 'isActive', label: 'نشط', type: 'checkbox' }
    ];

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">إدارة البنوك</h1>
                    <p className="text-gray-500 mt-1">الحسابات البنكية وكشوف الحساب.</p>
                </div>
                <button
                    onClick={() => { setEditingItem(null); setIsModalOpen(true); }}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> حساب جديد
                </button>
            </div>

            <GlassCard title="الحسابات البنكية">
                <DataGrid
                    isLoading={isLoading}
                    data={accounts || []}
                    columns={[
                        {
                            header: 'البنك',
                            accessor: (item: any) => (
                                <div className="flex items-center gap-3">
                                    <div className="p-2 bg-blue-50 text-blue-600 rounded-lg"><Landmark size={20} /></div>
                                    <div>
                                        <div className="font-bold text-gray-900">{item.bankName}</div>
                                        <div className="text-xs text-gray-500">{item.branchName}</div>
                                    </div>
                                </div>
                            )
                        },
                        {
                            header: 'رقم الحساب',
                            accessor: (item: any) => <span className="font-mono text-sm text-gray-600">{item.accountNumber}</span>
                        },
                        { header: 'العملة', accessor: (item: any) => item.currencyCode, className: 'font-bold text-gray-600' },
                        {
                            header: 'الرصيد الحالي',
                            accessor: (item: any) => (
                                <span className="font-bold text-blue-600">
                                    {item.currentBalance?.toLocaleString()} {item.currencyCode}
                                </span>
                            )
                        },
                    ]}
                    actions={(item) => (
                        <div className="flex items-center gap-2">
                            <button onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={16} /></button>
                            <button onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) deleteMutation.mutate(item.id); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={16} /></button>
                            {/* Future: Add Statement Button */}
                        </div>
                    )}
                />

                <Modal
                    isOpen={isModalOpen}
                    onClose={() => setIsModalOpen(false)}
                    title={editingItem ? 'تعديل حساب بنكي' : 'إضافة حساب بنكي جديد'}
                    maxWidth="2xl"
                >
                    <EntityForm
                        fields={fields}
                        initialData={editingItem || { companyId: companies?.[0]?.id }}
                        onSubmit={(data) => {
                            const sanitizedData = {
                                ...data,
                                // Ensure numeric fields are numbers if still strings
                                accountType: Number(data.accountType ?? 0),
                                companyId: Number(data.companyId ?? 0),
                                openingBalance: Number(data.openingBalance ?? 0),
                                // Navigation properties should not be sent
                                company: undefined,
                                statements: undefined
                            };
                            mutation.mutate(sanitizedData);
                        }}
                        onCancel={() => setIsModalOpen(false)}
                        isLoading={mutation.isPending}
                    />
                </Modal>
            </GlassCard>
        </div>
    );
};

export default Banking;

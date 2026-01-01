import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
    currencyService, costCenterService
} from '../services/masterDataService';
import customerService from '../services/customerService';
import supplierService from '../services/supplierService';
import companyService from '../services/companyService';
import { Plus, Trash2, Edit2, Users, Coins, Building } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

type TabType = 'customers' | 'suppliers' | 'costCenters' | 'currencies';

const MasterData = () => {
    const [activeTab, setActiveTab] = useState<TabType>('customers');

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            {/* Page Header */}
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">إدارة البيانات الأساسية</h1>
                    <p className="text-gray-500 mt-1">إعداد وإدارة المعلومات الجوهرية للنظام.</p>
                </div>
            </div>

            {/* Tabs Layout */}
            <div className="flex flex-wrap gap-2 bg-gray-100/50 p-1.5 rounded-2xl w-fit">
                <TabButton
                    active={activeTab === 'customers'}
                    onClick={() => setActiveTab('customers')}
                    icon={<Users size={18} />}
                    label="العملاء"
                />
                <TabButton
                    active={activeTab === 'suppliers'}
                    onClick={() => setActiveTab('suppliers')}
                    icon={<Users size={18} />}
                    label="الموردين"
                />
                <TabButton
                    active={activeTab === 'costCenters'}
                    onClick={() => setActiveTab('costCenters')}
                    icon={<Building size={18} />}
                    label="مراكز التكلفة"
                />
                <TabButton
                    active={activeTab === 'currencies'}
                    onClick={() => setActiveTab('currencies')}
                    icon={<Coins size={18} />}
                    label="العملات"
                />
            </div>

            <div className="grid grid-cols-1 gap-8">
                {activeTab === 'customers' && <CustomersTab />}
                {activeTab === 'suppliers' && <SuppliersTab />}
                {activeTab === 'costCenters' && <CostCentersTab />}
                {activeTab === 'currencies' && <CurrenciesTab />}
            </div>
        </div>
    );
};

const TabButton = ({ active, onClick, icon, label }: any) => (
    <button
        onClick={onClick}
        className={`
      flex items-center gap-2 px-6 py-2.5 rounded-xl font-bold text-sm transition-all duration-300
      ${active
                ? 'bg-white text-blue-600 shadow-sm premium-shadow'
                : 'text-gray-500 hover:text-gray-700 hover:bg-white/50'}
    `}
    >
        {icon}
        {label}
    </button>
);

// --- Customers ---
const CustomersTab = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: customers, isLoading } = useQuery({ queryKey: ['customers'], queryFn: customerService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? customerService.update(editingItem.id, data)
            : customerService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['customers'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'customerName', label: 'اسم العميل', type: 'text', required: true },
        { name: 'customerCode', label: 'كود العميل', type: 'text', required: true },
        {
            name: 'customerType',
            label: 'النوع',
            type: 'select',
            required: true,
            options: [{ value: 0, label: 'شركة' }, { value: 1, label: 'فرد' }]
        },
        { name: 'taxNumber', label: 'الرقم الضريبي', type: 'text' },
        { name: 'city', label: 'المدينة', type: 'text' },
        { name: 'phone', label: 'الهاتف', type: 'text' },
        { name: 'creditLimit', label: 'سقف الائتمان', type: 'number' },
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
        <GlassCard
            title="قائمة العملاء"
            extra={
                <button onClick={() => { setEditingItem(null); setIsModalOpen(true); }} className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-bold">
                    <Plus size={18} /> إضافة عميل
                </button>
            }
        >
            <DataGrid
                isLoading={isLoading}
                data={customers || []}
                columns={[
                    { header: 'الاسم', accessor: (item: any) => item.customerName },
                    { header: 'الكود', accessor: (item: any) => item.customerCode, className: 'font-mono text-blue-600' },
                    {
                        header: 'النوع',
                        accessor: (item: any) => (
                            <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${item.customerType === 0 ? 'bg-blue-50 text-blue-600' : 'bg-gray-100 text-gray-600'}`}>
                                {item.customerType === 0 ? 'شركة' : 'فرد'}
                            </span>
                        )
                    },
                    { header: 'الهاتف', accessor: (item: any) => item.phone || '-' },
                ]}
                actions={(item) => (
                    <div className="flex items-center gap-2">
                        <button onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={16} /></button>
                        <button onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) customerService.delete(item.id).then(() => queryClient.invalidateQueries({ queryKey: ['customers'] })); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={16} /></button>
                    </div>
                )}
            />
            <Modal isOpen={isModalOpen} onClose={() => setIsModalOpen(false)} title={editingItem ? 'تعديل عميل' : 'إضافة عميل جديد'}>
                <EntityForm
                    key={editingItem?.id || 'new-customer'}
                    fields={fields}
                    initialData={editingItem}
                    onSubmit={(data) => {
                        const sanitizedData = {
                            ...data,
                            customerType: Number(data.customerType ?? 0),
                            companyId: Number(data.companyId || (companies && companies.length > 0 ? companies[0].id : 0)),
                            creditLimit: Number(data.creditLimit ?? 0),
                            isActive: data.isActive ?? true,
                            // Strip complex objects
                            company: undefined,
                            projects: undefined,
                            invoices: undefined,
                            statements: undefined
                        };
                        mutation.mutate(sanitizedData);
                    }}
                    onCancel={() => setIsModalOpen(false)}
                    isLoading={mutation.isPending}
                />
            </Modal>
        </GlassCard>
    );
};

// --- Suppliers ---
const SuppliersTab = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: suppliers, isLoading } = useQuery({ queryKey: ['suppliers'], queryFn: supplierService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? supplierService.update(editingItem.id, data)
            : supplierService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['suppliers'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'supplierName', label: 'اسم المورد', type: 'text', required: true },
        { name: 'supplierCode', label: 'كود المورد', type: 'text', required: true },
        {
            name: 'supplierType',
            label: 'النوع',
            type: 'select',
            required: true,
            options: [{ value: 0, label: 'شركة' }, { value: 1, label: 'فرد' }]
        },
        { name: 'taxNumber', label: 'الرقم الضريبي', type: 'text' },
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
        <GlassCard
            title="قائمة الموردين"
            extra={
                <button onClick={() => { setEditingItem(null); setIsModalOpen(true); }} className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-bold">
                    <Plus size={18} /> إضافة مورد
                </button>
            }
        >
            <DataGrid
                isLoading={isLoading}
                data={suppliers || []}
                columns={[
                    { header: 'الاسم', accessor: (item: any) => item.supplierName },
                    { header: 'الكود', accessor: (item: any) => item.supplierCode, className: 'font-mono text-blue-600' },
                    {
                        header: 'النوع',
                        accessor: (item: any) => (
                            <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${item.supplierType === 0 ? 'bg-amber-50 text-amber-600' : 'bg-gray-100 text-gray-600'}`}>
                                {item.supplierType === 0 ? 'شركة' : 'فرد'}
                            </span>
                        )
                    },
                    { header: 'الرقم الضريبي', accessor: (item: any) => item.taxNumber || '-' },
                ]}
                actions={(item) => (
                    <div className="flex items-center gap-2">
                        <button onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={16} /></button>
                        <button onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) supplierService.delete(item.id).then(() => queryClient.invalidateQueries({ queryKey: ['suppliers'] })); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={16} /></button>
                    </div>
                )}
            />
            <Modal isOpen={isModalOpen} onClose={() => setIsModalOpen(false)} title={editingItem ? 'تعديل مورد' : 'إضافة مورد جديد'}>
                <EntityForm
                    key={editingItem?.id || 'new-supplier'}
                    fields={fields}
                    initialData={editingItem}
                    onSubmit={(data) => {
                        const sanitizedData = {
                            ...data,
                            supplierType: Number(data.supplierType ?? 0),
                            companyId: Number(data.companyId || (companies && companies.length > 0 ? companies[0].id : 0)),
                            isActive: data.isActive ?? true,
                            // Strip
                            company: undefined,
                            invoices: undefined,
                            paymentOrders: undefined
                        };
                        mutation.mutate(sanitizedData);
                    }}
                    onCancel={() => setIsModalOpen(false)}
                    isLoading={mutation.isPending}
                />
            </Modal>
        </GlassCard>
    );
};

// --- Cost Centers ---
const CostCentersTab = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: costCenters, isLoading } = useQuery({ queryKey: ['costCenters'], queryFn: costCenterService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? costCenterService.update(editingItem.id, data)
            : costCenterService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['costCenters'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'costCenterCode', label: 'كود المركز', type: 'text', required: true, placeholder: 'مثال: CC-001' },
        { name: 'costCenterName', label: 'اسم المركز', type: 'text', required: true, placeholder: 'الاسم باللغة العربية' },
        {
            name: 'type',
            label: 'النوع',
            type: 'select',
            required: true,
            options: [
                { value: 0, label: 'قسم' },
                { value: 1, label: 'مشروع' },
                { value: 2, label: 'خدمة' }
            ]
        },
        {
            name: 'companyId',
            label: 'الشركة التابعة',
            type: 'select',
            required: true,
            options: companies?.map(c => ({ value: c.id, label: c.companyName })) || []
        },
        { name: 'budget', label: 'الميزانية', type: 'number' },
    ];

    return (
        <GlassCard
            title="مراكز التكلفة"
            subtitle="إدارة وتبويب مراكز التكلفة لكل شركة."
            extra={
                <button onClick={() => { setEditingItem(null); setIsModalOpen(true); }} className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-bold premium-shadow">
                    <Plus size={18} /> إضافة مركز
                </button>
            }
        >
            <DataGrid
                isLoading={isLoading}
                data={costCenters || []}
                columns={[
                    { header: 'الكود', accessor: (item: any) => item.costCenterCode, className: 'font-mono text-blue-600' },
                    { header: 'الاسم', accessor: (item: any) => item.costCenterName },
                    {
                        header: 'الشركة',
                        accessor: (item: any) => companies?.find(c => c.id === item.companyId)?.companyName || 'غير محدد'
                    },
                ]}
                actions={(item) => (
                    <div className="flex items-center gap-2">
                        <button onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={16} /></button>
                        <button onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) costCenterService.delete(item.id).then(() => queryClient.invalidateQueries({ queryKey: ['costCenters'] })); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={16} /></button>
                    </div>
                )}
            />

            <Modal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                title={editingItem ? 'تعديل مركز تكلفة' : 'إضافة مركز تكلفة جديد'}
            >
                <EntityForm
                    key={editingItem?.id || 'new-costcenter'}
                    fields={fields}
                    initialData={editingItem}
                    onSubmit={(data) => {
                        const sanitizedData = {
                            ...data,
                            type: Number(data.type ?? 0),
                            companyId: Number(data.companyId || (companies && companies.length > 0 ? companies[0].id : 0)),
                            budget: Number(data.budget ?? 0),
                            // Strip
                            company: undefined,
                            parentCostCenter: undefined,
                            subCostCenters: undefined,
                            entryDetails: undefined,
                            project: undefined
                        };
                        mutation.mutate(sanitizedData);
                    }}
                    onCancel={() => setIsModalOpen(false)}
                    isLoading={mutation.isPending}
                />
            </Modal>
        </GlassCard>
    );
};

// --- Currencies ---
const CurrenciesTab = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);
    const { data: currencies, isLoading } = useQuery({ queryKey: ['currencies'], queryFn: currencyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? currencyService.update(editingItem.id, data)
            : currencyService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['currencies'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const fields: FieldConfig[] = [
        { name: 'code', label: 'كود العملة', type: 'text', required: true, placeholder: 'USD, LYD, ...' },
        { name: 'name', label: 'اسم العملة', type: 'text', required: true },
        { name: 'symbol', label: 'الرمز', type: 'text', required: true },
        { name: 'exchangeRate', label: 'سعر الصرف', type: 'number', required: true },
        { name: 'isBaseCurrency', label: 'عملة أساسية؟', type: 'checkbox' },
    ];

    return (
        <GlassCard
            title="إدارة العملات"
            subtitle="تعريف العملات وأسعار الصرف الرسمية."
            extra={
                <button onClick={() => { setEditingItem(null); setIsModalOpen(true); }} className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-bold premium-shadow">
                    <Plus size={18} /> إضافة عملة
                </button>
            }
        >
            <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-4 gap-6">
                {isLoading ? (
                    [...Array(4)].map((_, i) => <div key={i} className="h-40 bg-gray-50 rounded-3xl animate-pulse" />)
                ) : currencies?.map(c => (
                    <div key={c.id} className="glass-card rounded-3xl p-6 relative group border-none premium-shadow bg-white/50">
                        <div className="flex justify-between items-start mb-4">
                            <div className="p-3 bg-blue-50 text-blue-600 rounded-2xl font-black">{c.code}</div>
                            <div className="flex gap-1 opacity-0 group-hover:opacity-100 transition-opacity">
                                <button onClick={() => { setEditingItem(c); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={14} /></button>
                                <button onClick={() => { if (confirm('حذف؟')) currencyService.delete(c.id).then(() => queryClient.invalidateQueries({ queryKey: ['currencies'] })); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={14} /></button>
                            </div>
                        </div>
                        <h4 className="font-bold text-gray-800">{c.name}</h4>
                        <div className="mt-4 pt-4 border-t border-gray-100 flex justify-between items-center">
                            <span className="text-xl font-black text-gray-400">{c.symbol}</span>
                            <span className="text-sm font-mono font-bold text-gray-600">{c.exchangeRate}</span>
                        </div>
                        {c.isBaseCurrency && (
                            <div className="mt-4">
                                <span className="text-[10px] uppercase tracking-widest bg-emerald-100 text-emerald-700 px-3 py-1 rounded-full font-black">BASE</span>
                            </div>
                        )}
                    </div>
                ))}
            </div>

            <Modal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                title={editingItem ? 'تعديل العملة' : 'إضافة عملة جديدة'}
            >
                <EntityForm
                    fields={fields}
                    initialData={editingItem}
                    onSubmit={(data) => mutation.mutate(data)}
                    onCancel={() => setIsModalOpen(false)}
                    isLoading={mutation.isPending}
                />
            </Modal>
        </GlassCard>
    );
};

export default MasterData;

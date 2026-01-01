import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import inventoryService from '../services/inventoryService';
import fixedAssetService from '../services/fixedAssetService';
import companyService from '../services/companyService';
import { Package, Truck, Plus, Edit2, Trash2 } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

type TabType = 'inventory' | 'fixedAssets';

const AssetsInventory = () => {
    const [activeTab, setActiveTab] = useState<TabType>('inventory');

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">الأصول والمخزون</h1>
                    <p className="text-gray-500 mt-1">إدارة الأصول الثابتة وحركة المخزون.</p>
                </div>
            </div>

            <div className="flex gap-2 bg-gray-100/50 p-1.5 rounded-2xl w-fit">
                <TabButton
                    active={activeTab === 'inventory'}
                    onClick={() => setActiveTab('inventory')}
                    icon={<Package size={18} />}
                    label="المخزون"
                />
                <TabButton
                    active={activeTab === 'fixedAssets'}
                    onClick={() => setActiveTab('fixedAssets')}
                    icon={<Truck size={18} />}
                    label="الأصول الثابتة"
                />
            </div>

            <div className="grid grid-cols-1 gap-8">
                {activeTab === 'inventory' && <InventoryTab />}
                {activeTab === 'fixedAssets' && <FixedAssetsTab />}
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

// --- Inventory Tab ---
const InventoryTab = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: items, isLoading } = useQuery({ queryKey: ['inventoryItems'], queryFn: inventoryService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? inventoryService.update(editingItem.id, data)
            : inventoryService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['inventoryItems'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const deleteMutation = useMutation({
        mutationFn: inventoryService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['inventoryItems'] })
    });

    const fields: FieldConfig[] = [
        { name: 'itemCode', label: 'كود الصنف', type: 'text', required: true },
        { name: 'itemNameAR', label: 'الاسم (عربي)', type: 'text', required: true },
        { name: 'itemNameEN', label: 'الاسم (إنجليزي)', type: 'text' },
        {
            name: 'itemType',
            label: 'النوع',
            type: 'select',
            required: true,
            options: [
                { value: 0, label: 'بضاعة (Good)' },
                { value: 1, label: 'خدمة (Service)' }
            ]
        },
        { name: 'unitOfMeasure', label: 'وحدة القياس', type: 'text', required: true, placeholder: 'قطعة, كجم, ...' },
        { name: 'unitCost', label: 'سعر التكلفة', type: 'number', required: true },
        { name: 'sellingPrice', label: 'سعر البيع', type: 'number', required: true },
        { name: 'minStockLevel', label: 'الحد الأدنى', type: 'number', required: true },
        { name: 'maxStockLevel', label: 'الحد الأقصى', type: 'number', required: true },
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
            title="إدارة المخزون"
            extra={
                <button
                    onClick={() => { setEditingItem(null); setIsModalOpen(true); }}
                    className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-bold premium-shadow"
                >
                    <Plus size={18} /> صنف جديد
                </button>
            }
        >
            <DataGrid
                isLoading={isLoading}
                data={items || []}
                columns={[
                    { header: 'الكود', accessor: (item) => item.itemCode, className: 'font-mono text-blue-600' },
                    { header: 'اسم الصنف', accessor: (item) => item.itemNameAR },
                    { header: 'الوحدة', accessor: (item) => item.unitOfMeasure },
                    { header: 'التكلفة', accessor: (item) => item.unitCost.toLocaleString() },
                    { header: 'سعر البيع', accessor: (item) => item.sellingPrice.toLocaleString() },
                    {
                        header: 'الرصيد',
                        accessor: (item) => (
                            <span className={`font-bold ${item.currentStock <= item.minStockLevel ? 'text-red-500' : 'text-gray-900'}`}>
                                {item.currentStock}
                            </span>
                        )
                    },
                ]}
                actions={(item) => (
                    <div className="flex items-center gap-2">
                        <button onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={16} /></button>
                        <button onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) deleteMutation.mutate(item.id); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={16} /></button>
                    </div>
                )}
            />

            <Modal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                title={editingItem ? 'تعديل صنف' : 'إضافة صنف جديد'}
                maxWidth="4xl"
            >
                <EntityForm
                    fields={fields}
                    initialData={editingItem || { companyId: companies?.[0]?.id }}
                    onSubmit={(data) => {
                        const { company, transactions, ...rest } = data;
                        const sanitizedData = {
                            ...rest,
                            itemType: Number(data.itemType ?? 0),
                            companyId: Number(data.companyId || (companies && companies[0]?.id) || 0),
                            unitCost: Number(data.unitCost ?? 0),
                            sellingPrice: Number(data.sellingPrice ?? 0),
                            minStockLevel: Number(data.minStockLevel ?? 0),
                            maxStockLevel: Number(data.maxStockLevel ?? 0)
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

// --- Fixed Assets Tab ---
const FixedAssetsTab = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingItem, setEditingItem] = useState<any>(null);

    const { data: assets, isLoading } = useQuery({ queryKey: ['fixedAssets'], queryFn: fixedAssetService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const mutation = useMutation({
        mutationFn: (data: any) => (editingItem
            ? fixedAssetService.update(editingItem.id, data)
            : fixedAssetService.create(data)) as any,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['fixedAssets'] });
            setIsModalOpen(false);
            setEditingItem(null);
        }
    });

    const deleteMutation = useMutation({
        mutationFn: fixedAssetService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['fixedAssets'] })
    });

    const fields: FieldConfig[] = [
        { name: 'assetCode', label: 'كود الأصل', type: 'text', required: true },
        { name: 'assetNameAR', label: 'اسم الأصل (عربي)', type: 'text', required: true },
        { name: 'assetNameEN', label: 'اسم الأصل (إنجليزي)', type: 'text' },
        {
            name: 'assetType',
            label: 'النوع',
            type: 'select',
            required: true,
            options: [
                { value: 0, label: 'ملموس (Tangible)' },
                { value: 1, label: 'غير ملموس (Intangible)' }
            ]
        },
        { name: 'purchaseDate', label: 'تاريخ الشراء', type: 'date', required: true },
        { name: 'purchaseCost', label: 'تكلفة الشراء', type: 'number', required: true },
        { name: 'salvageValue', label: 'القيمة النفاية', type: 'number', required: true },
        { name: 'usefulLife', label: 'العمر الإنتاجي (سنوات)', type: 'number', required: true },
        {
            name: 'depreciationMethod',
            label: 'طريقة الإهلاك',
            type: 'select',
            required: true,
            options: [
                { value: 0, label: 'القسط الثابت' },
                { value: 1, label: 'الرصيد المتناقص' },
                { value: 2, label: 'الرصيد المتناقص المزدوج' },
                { value: 3, label: 'مجموع أرقام السنين' }
            ]
        },
        { name: 'currentBookValue', label: 'القيمة الحالية', type: 'number', required: true },
        { name: 'location', label: 'الموقع', type: 'text' },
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
            title="الأصول الثابتة"
            extra={
                <button
                    onClick={() => { setEditingItem(null); setIsModalOpen(true); }}
                    className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-bold premium-shadow"
                >
                    <Plus size={18} /> أصل جديد
                </button>
            }
        >
            <DataGrid
                isLoading={isLoading}
                data={assets || []}
                columns={[
                    { header: 'الاسم', accessor: (item: any) => item.assetNameAR },
                    { header: 'الكود', accessor: (item: any) => item.assetCode, className: 'font-mono text-gray-500' },
                    { header: 'تاريخ الشراء', accessor: (item: any) => new Date(item.purchaseDate).toLocaleDateString('ar-EG') },
                    { header: 'التكلفة', accessor: (item: any) => item.purchaseCost.toLocaleString() },
                    { header: 'صافي القيمة', accessor: (item: any) => <span className="font-bold text-gray-900">{item.currentBookValue.toLocaleString()}</span> },
                ]}
                actions={(item) => (
                    <div className="flex items-center gap-2">
                        <button onClick={(e) => { e.stopPropagation(); setEditingItem(item); setIsModalOpen(true); }} className="p-2 hover:bg-blue-50 text-blue-600 rounded-lg"><Edit2 size={16} /></button>
                        <button onClick={(e) => { e.stopPropagation(); if (confirm('حذف؟')) deleteMutation.mutate(item.id); }} className="p-2 hover:bg-red-50 text-red-600 rounded-lg"><Trash2 size={16} /></button>
                    </div>
                )}
            />

            <Modal
                isOpen={isModalOpen}
                onClose={() => setIsModalOpen(false)}
                title={editingItem ? 'تعديل أصل' : 'إضافة أصل جديد'}
                maxWidth="2xl"
            >
                <EntityForm
                    fields={fields}
                    initialData={editingItem ? {
                        ...editingItem,
                        purchaseDate: editingItem.purchaseDate?.split('T')[0]
                    } : { companyId: companies?.[0]?.id }}
                    onSubmit={(data) => {
                        const { company, depreciations, ...rest } = data;
                        const sanitizedData = {
                            ...rest,
                            assetType: Number(data.assetType ?? 0),
                            depreciationMethod: Number(data.depreciationMethod ?? 0),
                            companyId: Number(data.companyId || (companies && companies[0]?.id) || 0),
                            purchaseCost: Number(data.purchaseCost ?? 0),
                            salvageValue: Number(data.salvageValue ?? 0),
                            usefulLife: Number(data.usefulLife ?? 0),
                            currentBookValue: Number(data.currentBookValue ?? 0)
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

export default AssetsInventory;

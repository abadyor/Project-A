import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import permissionService, { type Permission, type CreatePermissionDto, type UpdatePermissionDto } from '../services/permissionService';
import { Plus } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

const Permissions = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingId, setEditingId] = useState<number | null>(null);

    const { data: permissions, isLoading } = useQuery({
        queryKey: ['permissions'],
        queryFn: permissionService.getAll,
    });

    const createMutation = useMutation({
        mutationFn: permissionService.create,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['permissions'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const updateMutation = useMutation({
        mutationFn: (data: { id: number } & UpdatePermissionDto) => permissionService.update(data.id, data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['permissions'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const deleteMutation = useMutation({
        mutationFn: permissionService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['permissions'] })
    });

    const handleEdit = (permission: Permission) => {
        setEditingId(permission.id);
        setIsModalOpen(true);
    };

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذه الصلاحية؟')) {
            deleteMutation.mutate(id);
        }
    };

    const handleFormSubmit = (data: CreatePermissionDto) => {
        // Ensure data types match backend expectations
        const dto = {
            permissionName: data.permissionName,
            description: data.description,
            module: data.module, // Already a string
            permissionType: data.permissionType, // Already a string
            resource: data.resource
        };

        if (editingId) {
            updateMutation.mutate({ id: editingId, ...dto });
        } else {
            createMutation.mutate(dto as CreatePermissionDto);
        }
    };

    const moduleOptions = [
        { value: 'Companies', label: 'الشركات' },
        { value: 'Projects', label: 'المشاريع' },
        { value: 'ChartOfAccounts', label: 'دليل الحسابات' },
        { value: 'GeneralJournals', label: 'قيود اليومية' },
        { value: 'Customers', label: 'العملاء' },
        { value: 'Suppliers', label: 'الموردين' },
        { value: 'Invoices', label: 'الفواتير' },
        { value: 'Payments', label: 'المدفوعات' },
        { value: 'Inventory', label: 'المخزون' },
        { value: 'FixedAssets', label: 'الأصول الثابتة' },
        { value: 'Payroll', label: 'كشوف المرتبات' },
        { value: 'Banks', label: 'البنوك' },
        { value: 'Budgets', label: 'الموازنات' },
        { value: 'Reports', label: 'التقارير' },
        { value: 'Finance', label: 'المالية' },
        { value: 'Consolidation', label: 'الدمج المالي' },
        { value: 'Users', label: 'المستخدمين' },
        { value: 'Roles', label: 'الأدوار' },
        { value: 'Settings', label: 'الإعدادات' },
    ];

    const permissionTypeOptions = [
        { value: 'View', label: 'عرض' },
        { value: 'Create', label: 'إنشاء' },
        { value: 'Update', label: 'تعديل' },
        { value: 'Delete', label: 'حذف' },
        { value: 'Approve', label: 'موافقة' },
        { value: 'Post', label: 'ترحيل' },
        { value: 'Close', label: 'إغلاق' },
        { value: 'Export', label: 'تصدير' },
        { value: 'Import', label: 'استيراد' },
    ];

    const formFields: FieldConfig[] = [
        { name: 'permissionName', label: 'اسم الصلاحية', type: 'text', required: true, placeholder: 'أدخل اسم الصلاحية' },
        { name: 'description', label: 'الوصف', type: 'textarea', placeholder: 'وصف الصلاحية' },
        {
            name: 'module',
            label: 'الوحدة',
            type: 'select',
            required: true,
            options: moduleOptions
        },
        {
            name: 'permissionType',
            label: 'نوع الصلاحية',
            type: 'select',
            required: true,
            options: permissionTypeOptions
        },
        { name: 'resource', label: 'المورد (اختياري)', type: 'text', placeholder: 'معرف المورد المحدد' },
    ];

    const getModuleLabel = (module: string) => {
        const option = moduleOptions.find(opt => opt.value === module);
        return option ? option.label : module;
    };

    const getPermissionTypeLabel = (permissionType: string) => {
        const option = permissionTypeOptions.find(opt => opt.value === permissionType);
        return option ? option.label : permissionType;
    };

    const columns = [
        {
            header: 'اسم الصلاحية',
            accessor: (permission: Permission) => permission.permissionName,
        },
        {
            header: 'الوصف',
            accessor: (permission: Permission) => permission.description || 'لا يوجد وصف',
        },
        {
            header: 'الوحدة',
            accessor: (permission: Permission) => getModuleLabel(permission.module),
        },
        {
            header: 'نوع الصلاحية',
            accessor: (permission: Permission) => getPermissionTypeLabel(permission.permissionType),
        },
        {
            header: 'المورد',
            accessor: (permission: Permission) => permission.resource || '-',
        },
    ];

    const editingPermission = editingId ? permissions?.find(p => p.id === editingId) : null;

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-3xl font-bold text-gray-900">إدارة الصلاحيات</h1>
                    <p className="mt-1 text-gray-500">إدارة صلاحيات النظام</p>
                </div>
                <button
                    onClick={() => {
                        setEditingId(null);
                        setIsModalOpen(true);
                    }}
                    className="flex items-center gap-2 px-4 py-2 text-white transition-colors bg-blue-600 rounded-xl hover:bg-blue-700"
                >
                    <Plus className="w-4 h-4" />
                    <span>صلاحية جديدة</span>
                </button>
            </div>

            <GlassCard>
                <DataGrid
                    data={permissions || []}
                    columns={columns}
                    isLoading={isLoading}
                    onEdit={handleEdit}
                    onDelete={handleDelete}
                />
            </GlassCard>

            {isModalOpen && (
                <Modal
                    isOpen={isModalOpen}
                    onClose={() => {
                        setIsModalOpen(false);
                        setEditingId(null);
                    }}
                    title={editingId ? 'تعديل صلاحية' : 'صلاحية جديدة'}
                >
                    <EntityForm
                        fields={formFields}
                        initialData={editingPermission}
                        onSubmit={handleFormSubmit}
                        onCancel={() => {
                            setIsModalOpen(false);
                            setEditingId(null);
                        }}
                        isLoading={createMutation.isPending || updateMutation.isPending}
                    />
                </Modal>
            )}
        </div>
    );
};

export default Permissions;



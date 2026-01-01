import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import roleService, { type Role, type CreateRoleDto, type UpdateRoleDto } from '../services/roleService';
import permissionService from '../services/permissionService';
import { Plus } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

const Roles = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingId, setEditingId] = useState<number | null>(null);

    const { data: roles, isLoading } = useQuery({
        queryKey: ['roles'],
        queryFn: roleService.getAll,
    });

    const { data: permissions } = useQuery({
        queryKey: ['permissions'],
        queryFn: permissionService.getAll,
    });

    const createMutation = useMutation({
        mutationFn: roleService.create,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['roles'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const updateMutation = useMutation({
        mutationFn: (data: { id: number } & UpdateRoleDto) => roleService.update(data.id, data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['roles'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const deleteMutation = useMutation({
        mutationFn: roleService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['roles'] })
    });

    const handleEdit = (role: Role) => {
        setEditingId(role.id);
        setIsModalOpen(true);
    };

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذا الدور؟')) {
            deleteMutation.mutate(id);
        }
    };

    const permissionOptions = permissions?.map(p => ({ 
        value: p.id, 
        label: `${p.permissionName} (${p.module})` 
    })) || [];

    const formFields: FieldConfig[] = [
        { name: 'roleName', label: 'اسم الدور', type: 'text', required: true, placeholder: 'أدخل اسم الدور' },
        { name: 'description', label: 'الوصف', type: 'textarea', placeholder: 'وصف الدور' },
        {
            name: 'permissionIds',
            label: 'الصلاحيات',
            type: 'checkboxgroup',
            options: permissionOptions,
        },
    ];

    const columns = [
        {
            header: 'اسم الدور',
            accessor: (role: Role) => role.roleName,
        },
        {
            header: 'الوصف',
            accessor: (role: Role) => role.description || 'لا يوجد وصف',
        },
        {
            header: 'نوع الدور',
            accessor: (role: Role) => (
                <span className={`px-2 py-1 rounded-full text-xs font-medium ${
                    role.isSystemRole ? 'bg-purple-100 text-purple-700' : 'bg-blue-100 text-blue-700'
                }`}>
                    {role.isSystemRole ? 'نظام' : 'مخصص'}
                </span>
            ),
        },
        {
            header: 'عدد الصلاحيات',
            accessor: (role: Role) => role.permissions?.length || 0,
        },
    ];

    const editingRole = editingId ? roles?.find(r => r.id === editingId) : null;

    // Map permissions to permissionIds for form submission
    const initialData = editingRole ? {
        ...editingRole,
        permissionIds: editingRole.permissions?.map(p => p.id) || []
    } : undefined;

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-3xl font-bold text-gray-900">إدارة الأدوار</h1>
                    <p className="mt-1 text-gray-500">إدارة أدوار المستخدمين والصلاحيات</p>
                </div>
                <button
                    onClick={() => {
                        setEditingId(null);
                        setIsModalOpen(true);
                    }}
                    className="flex items-center gap-2 px-4 py-2 text-white transition-colors bg-blue-600 rounded-xl hover:bg-blue-700"
                >
                    <Plus className="w-4 h-4" />
                    <span>دور جديد</span>
                </button>
            </div>

            <GlassCard>
                <DataGrid
                    data={roles || []}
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
                    title={editingId ? 'تعديل دور' : 'دور جديد'}
                >
                    <EntityForm
                        fields={formFields}
                        initialData={initialData}
                        onSubmit={(data) => {
                            if (editingId) {
                                updateMutation.mutate({ id: editingId, ...data });
                            } else {
                                createMutation.mutate(data as CreateRoleDto);
                            }
                        }}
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

export default Roles;



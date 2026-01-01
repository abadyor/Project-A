import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import userService, { type User, type CreateUserDto } from '../services/userService';
import roleService from '../services/roleService';
import companyService from '../services/companyService';
import { Plus, Users as UsersIcon, UserCheck, UserX } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';

const UsersPage = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingId, setEditingId] = useState<number | null>(null);

    const { data: users, isLoading } = useQuery({
        queryKey: ['users'],
        queryFn: userService.getAll,
    });

    const { data: roles } = useQuery({
        queryKey: ['roles'],
        queryFn: roleService.getAll,
    });

    const { data: companies } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll,
    });

    const createMutation = useMutation({
        mutationFn: userService.create,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['users'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const updateMutation = useMutation({
        mutationFn: (data: any) => userService.update(data.id, data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['users'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const deleteMutation = useMutation({
        mutationFn: userService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['users'] })
    });

    const handleEdit = (user: User) => {
        setEditingId(user.id);
        setIsModalOpen(true);
    };

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذا المستخدم؟')) {
            deleteMutation.mutate(id);
        }
    };

    const stats = [
        { label: 'إجمالي المستخدمين', value: users?.length || 0, icon: <UsersIcon size={24} className="text-blue-600" />, color: 'bg-blue-50' },
        { label: 'المستخدمين النشطين', value: users?.filter(u => u.isActive).length || 0, icon: <UserCheck className="text-emerald-600" />, color: 'bg-emerald-50' },
        { label: 'المستخدمين المعطلين', value: users?.filter(u => !u.isActive).length || 0, icon: <UserX className="text-red-600" />, color: 'bg-red-50' },
    ];

    const roleOptions = roles?.map(r => ({ value: r.id, label: r.roleName })) || [];
    const companyOptions = companies?.map(c => ({ value: c.id, label: c.companyName })) || [];

    const formFields: FieldConfig[] = [
        { name: 'username', label: 'اسم المستخدم', type: 'text', required: true, placeholder: 'أدخل اسم المستخدم', disabled: !!editingId },
        { name: 'email', label: 'البريد الإلكتروني', type: 'email', required: true, placeholder: 'user@example.com' },
        { name: 'password', label: 'كلمة المرور', type: 'password', required: !editingId, placeholder: 'أدخل كلمة المرور', hideWhenEditing: true },
        { name: 'firstName', label: 'الاسم الأول', type: 'text', required: true, placeholder: 'أدخل الاسم الأول' },
        { name: 'lastName', label: 'اسم العائلة', type: 'text', required: true, placeholder: 'أدخل اسم العائلة' },
        { name: 'phoneNumber', label: 'رقم الهاتف', type: 'text', placeholder: '00218...' },
        {
            name: 'isActive',
            label: 'نشط',
            type: 'checkbox',
            defaultValue: true
        },
        {
            name: 'roleIds',
            label: 'الأدوار',
            type: 'multiselect',
            options: roleOptions,
            placeholder: 'اختر الأدوار'
        },
        {
            name: 'companyIds',
            label: 'الشركات',
            type: 'multiselect',
            options: companyOptions,
            placeholder: 'اختر الشركات'
        },
    ];

    const columns = [
        {
            header: 'اسم المستخدم',
            accessor: (user: User) => user.username,
        },
        {
            header: 'الاسم الكامل',
            accessor: (user: User) => `${user.firstName} ${user.lastName}`,
        },
        {
            header: 'البريد الإلكتروني',
            accessor: (user: User) => user.email,
        },
        {
            header: 'الأدوار',
            accessor: (user: User) => user.roles?.map(r => r.roleName).join(', ') || 'لا يوجد',
        },
        {
            header: 'الحالة',
            accessor: (user: User) => (
                <span className={`px-2 py-1 rounded-full text-xs font-medium ${
                    user.isActive ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'
                }`}>
                    {user.isActive ? 'نشط' : 'معطل'}
                </span>
            ),
        },
        {
            header: 'آخر تسجيل دخول',
            accessor: (user: User) => user.lastLoginDate 
                ? new Date(user.lastLoginDate).toLocaleDateString('ar-SA')
                : 'لم يسجل دخول',
        },
    ];

    const editingUser = editingId ? users?.find(u => u.id === editingId) : null;

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-3xl font-bold text-gray-900">إدارة المستخدمين</h1>
                    <p className="text-gray-500 mt-1">إدارة المستخدمين والأدوار والصلاحيات</p>
                </div>
                <button
                    onClick={() => {
                        setEditingId(null);
                        setIsModalOpen(true);
                    }}
                    className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-xl hover:bg-blue-700 transition-colors"
                >
                    <Plus className="w-4 h-4" />
                    <span>مستخدم جديد</span>
                </button>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                {stats.map((stat, index) => (
                    <GlassCard key={index} className="p-6">
                        <div className="flex items-center justify-between">
                            <div>
                                <p className="text-sm text-gray-600 mb-1">{stat.label}</p>
                                <p className="text-2xl font-bold text-gray-900">{stat.value}</p>
                            </div>
                            <div className={`p-3 rounded-xl ${stat.color}`}>
                                {stat.icon}
                            </div>
                        </div>
                    </GlassCard>
                ))}
            </div>

            <GlassCard>
                <DataGrid
                    data={users || []}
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
                    title={editingId ? 'تعديل مستخدم' : 'مستخدم جديد'}
                >
                    <EntityForm
                        fields={formFields}
                        initialData={editingUser}
                        onSubmit={(data) => {
                            if (editingId) {
                                updateMutation.mutate({ id: editingId, ...data });
                            } else {
                                createMutation.mutate(data as CreateUserDto);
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

export default UsersPage;


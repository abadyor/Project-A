import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import companyService from '../services/companyService';
import { Plus, Building2, TrendingUp, Shield } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';
import { PermissionGuard } from '../components/PermissionGuard';

const Companies = () => {
    const queryClient = useQueryClient();
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingId, setEditingId] = useState<number | null>(null);

    const { data: companies, isLoading } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll,
    });

    const createMutation = useMutation({
        mutationFn: companyService.create,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['companies'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const updateMutation = useMutation({
        mutationFn: (data: any) => companyService.update(data.id, data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['companies'] });
            setIsModalOpen(false);
            setEditingId(null);
        },
    });

    const deleteMutation = useMutation({
        mutationFn: companyService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['companies'] })
    });

    const handleEdit = (company: any) => {
        setEditingId(company.id);
        setIsModalOpen(true);
    };

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذه الشركة؟')) {
            deleteMutation.mutate(id);
        }
    };

    const stats = [
        { label: 'إجمالي الشركات', value: companies?.length || 0, icon: <Building2 className="text-blue-600" />, color: 'bg-blue-50' },
        { label: 'الشركات النشطة', value: companies?.filter(c => c.isActive).length || 0, icon: <TrendingUp className="text-emerald-600" />, color: 'bg-emerald-50' },
        { label: 'الشركات القابضة', value: companies?.filter(c => c.type === 0).length || 0, icon: <Shield className="text-purple-600" />, color: 'bg-purple-50' },
    ];

    const companyTypes = [
        { value: 0, label: 'شركة قابضة' },
        { value: 1, label: 'شركة تابعة' },
        { value: 2, label: 'فرع' }
    ];
    const currencies = [{ value: 'LYD', label: 'دينار ليبي' }, { value: 'USD', label: 'دولار أمريكي' }, { value: 'EUR', label: 'يورو' }];

    const formFields: FieldConfig[] = [
        { name: 'companyName', label: 'اسم الشركة', type: 'text', required: true, placeholder: 'أدخل اسم الشركة بالعربية' },
        { name: 'companyNameEN', label: 'الاسم بالإنجليزي', type: 'text', placeholder: 'Company Name in English' },
        { name: 'taxNumber', label: 'الرقم الضريبي', type: 'text', required: true, placeholder: 'الرقم الضريبي للشركة' },
        { name: 'commercialRegister', label: 'السجل التجاري', type: 'text', placeholder: 'رقم السجل التجاري' },
        { name: 'city', label: 'المدينة', type: 'text', required: true, placeholder: 'طرابلس، بنغازي...' },
        { name: 'address', label: 'العنوان', type: 'text', required: true, placeholder: 'عنوان الشركة بالتفصيل' },
        { name: 'phone', label: 'رقم الهاتف', type: 'text', required: true, placeholder: '00218...' },
        { name: 'email', label: 'البريد الإلكتروني', type: 'text', placeholder: 'info@company.com' },
        {
            name: 'type',
            label: 'نوع الشركة',
            type: 'select',
            required: true,
            options: companyTypes
        },
        {
            name: 'currencyCode',
            label: 'العملة الأساسية',
            type: 'select',
            required: true,
            options: currencies
        },
        {
            name: 'fiscalYearStart',
            label: 'بداية السنة المالية',
            type: 'date',
            required: true
        },
        {
            name: 'parentCompanyId',
            label: 'الشركة الأم',
            type: 'select',
            options: [
                { value: '', label: 'لا يوجد' },
                ...(companies?.filter(c => c.id !== editingId && c.type === 0).map(c => ({ value: c.id, label: c.companyName })) || [])
            ]
        },
        { name: 'isActive', label: 'نشطة', type: 'checkbox' },
    ];

    const editingCompany = editingId ? companies?.find(c => c.id === editingId) : undefined;

    return (
        <PermissionGuard module="Companies" permissionType="View" fallback={
            <div className="flex items-center justify-center h-96">
                <div className="text-center">
                    <Shield className="w-16 h-16 mx-auto mb-4 text-gray-400" />
                    <h3 className="mb-2 text-lg font-medium text-gray-900">غير مصرح لك بالوصول</h3>
                    <p className="text-gray-500">ليس لديك صلاحية لعرض صفحة الشركات</p>
                </div>
            </div>
        }>
            <div className="space-y-8 duration-700 animate-in fade-in slide-in-from-bottom-4">
            <div className="flex flex-col justify-between gap-4 md:flex-row md:items-center">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">إدارة الشركات</h1>
                    <p className="mt-1 text-gray-500">إدارة بيانات الشركات التابعة والقابضة في المجموعة.</p>
                </div>
                <button
                    onClick={() => { setEditingId(null); setIsModalOpen(true); }}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> إضافة شركة جديدة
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

            <GlassCard title="سجل الشركات">
                <DataGrid
                    isLoading={isLoading}
                    data={companies || []}
                    onEdit={handleEdit}
                    columns={[
                        {
                            header: 'الاسم / الرقم الضريبي',
                            accessor: (c: any) => (
                                <div className="flex flex-col">
                                    <span className="font-bold text-gray-900">{c.companyName}</span>
                                    <span className="font-mono text-xs text-blue-600">{c.taxNumber}</span>
                                </div>
                            )
                        },
                        {
                            header: 'النوع / المدينة',
                            accessor: (c: any) => (
                                <div className="flex flex-col gap-1">
                                    <span className="text-xs px-2 py-0.5 bg-gray-100 text-gray-600 rounded font-bold inline-block w-fit">
                                        {companyTypes.find(t => t.value === c.type)?.label || 'غير محدد'}
                                    </span>
                                    <span className="text-[10px] text-gray-400 font-bold">{c.city}</span>
                                </div>
                            )
                        },
                        {
                            header: 'بيانات الاتصال',
                            accessor: (c: any) => (
                                <div className="flex flex-col">
                                    <span className="text-xs text-gray-600">{c.phone}</span>
                                    <span className="text-[10px] text-gray-400">{c.email}</span>
                                </div>
                            )
                        },
                        {
                            header: 'الحالة',
                            accessor: (c: any) => (
                                <div className="flex gap-1">
                                    {c.type === 0 && (
                                        <span className="text-[9px] px-1.5 py-0.5 bg-purple-50 text-purple-600 rounded uppercase font-bold flex items-center gap-0.5">
                                            <Shield size={10} /> قابضة
                                        </span>
                                    )}
                                    <span className={`text-[9px] px-1.5 py-0.5 rounded uppercase font-bold ${c.isActive ? 'bg-emerald-50 text-emerald-600' : 'bg-red-50 text-red-600'
                                        }`}>
                                        {c.isActive ? 'نشطة' : 'موقوفة'}
                                    </span>
                                </div>
                            )
                        }
                    ]}
                    actions={(c: any) => (
                        <button
                            onClick={(e) => { e.stopPropagation(); handleDelete(c.id); }}
                            className="p-2 text-red-400 transition-colors rounded-lg hover:bg-red-50 hover:text-red-600"
                        >
                            ×
                        </button>
                    )}
                />
            </GlassCard>

            <Modal
                isOpen={isModalOpen}
                onClose={() => { setIsModalOpen(false); setEditingId(null); }}
                title={editingId ? 'تعديل بيانات الشركة' : 'إضافة شركة جديدة'}
            >
                <EntityForm
                    fields={formFields}
                    initialData={editingCompany || { isActive: true, isHolding: false, type: 0 }}
                    onSubmit={(data) => {
                        const sanitizedData = {
                            ...data,
                            type: Number(data.type || 0),
                            parentCompanyId: (data.parentCompanyId && data.parentCompanyId !== '') ? Number(data.parentCompanyId) : null,
                            isActive: !!data.isActive
                        };
                        if (editingId) {
                            updateMutation.mutate({ ...sanitizedData, id: editingId });
                        } else {
                            createMutation.mutate(sanitizedData);
                        }
                    }}
                    onCancel={() => { setIsModalOpen(false); setEditingId(null); }}
                    isLoading={createMutation.isPending || updateMutation.isPending}
                    submitLabel={editingId ? 'حفظ التعديلات' : 'إضافة الشركة'}
                />
            </Modal>
        </div>
        </PermissionGuard>
    );
};

export default Companies;

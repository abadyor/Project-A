import React, { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { paymentService, type CreatePaymentDto, PaymentMethod } from '../services/transactionService';
import customerService from '../services/customerService';
import supplierService from '../services/supplierService';
import companyService from '../services/companyService';
import { Plus, Trash2, DollarSign, Building2, User } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';

const Payments = () => {
    const queryClient = useQueryClient();
    const [view, setView] = useState<'list' | 'create'>('list');
    const { data: payments, isLoading } = useQuery({ queryKey: ['payments'], queryFn: paymentService.getAll });

    const deleteMutation = useMutation({
        mutationFn: paymentService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['payments'] })
    });

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذه العملية؟')) deleteMutation.mutate(id);
    };

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            {view === 'list' ? (
                <PaymentList payments={payments} isLoading={isLoading} onViewCreate={() => setView('create')} onDelete={handleDelete} />
            ) : (
                <PaymentForm onCancel={() => setView('list')} onSuccess={() => { setView('list'); queryClient.invalidateQueries({ queryKey: ['payments'] }); }} />
            )}
        </div>
    );
};

const PaymentList = ({ payments, isLoading, onViewCreate, onDelete }: any) => {
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    return (
        <div className="space-y-6">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">سجل المدفوعات</h1>
                    <p className="text-gray-500 mt-1">تتبع التدفقات النقدية الصادرة والواردة.</p>
                </div>
                <button
                    onClick={onViewCreate}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> عملية دفع جديدة
                </button>
            </div>

            <GlassCard title="المعاملات المالية">
                <DataGrid
                    isLoading={isLoading}
                    data={payments || []}
                    columns={[
                        {
                            header: 'رقم السند',
                            accessor: (p: any) => <span className="font-bold text-gray-900 font-mono text-xs">{p.orderNumber}</span>
                        },
                        {
                            header: 'التاريخ',
                            accessor: (p: any) => (
                                <div className="flex flex-col">
                                    <span className="text-sm font-medium text-gray-600">{new Date(p.paymentDate).toLocaleDateString('ar-EG')}</span>
                                    <span className="text-[10px] text-blue-500 font-bold">
                                        {companies?.find(c => c.id === p.companyId)?.companyName || 'Unknown Corp'}
                                    </span>
                                </div>
                            )
                        },
                        {
                            header: 'المبلغ',
                            accessor: (p: any) => (
                                <div className={`flex items-center gap-1 font-black ${p.supplierId ? 'text-red-600' : 'text-emerald-600'}`}>
                                    <DollarSign size={14} />
                                    {p.totalAmount.toLocaleString()}
                                </div>
                            )
                        },
                        {
                            header: 'الشريك',
                            accessor: (p: any) => (
                                <div className="flex items-center gap-2 text-xs text-gray-500">
                                    {p.supplierId ? <Building2 size={12} /> : <User size={12} />}
                                    {p.supplierId ? `مورد ID: ${p.supplierId}` : p.customerId ? `عميل ID: ${p.customerId}` : 'عام'}
                                </div>
                            )
                        },
                        {
                            header: 'بواسطة',
                            accessor: (p: any) => (
                                <span className="px-2 py-0.5 bg-gray-100 text-gray-600 rounded-md text-[10px] font-bold">
                                    {['كاش', 'تحويل بنكي', 'شيك', 'بطاقة ائتمان'][p.paymentMethod]}
                                </span>
                            )
                        },
                        {
                            header: 'الحالة',
                            accessor: (p: any) => (
                                <span className={`px-2 py-1 rounded-lg text-[10px] font-black uppercase tracking-widest ${p.status === 4 ? 'bg-emerald-50 text-emerald-600' : 'bg-amber-50 text-amber-600'}`}>
                                    {['معلق', 'معتمد', 'مدفوع', 'ملغى', 'مرفوض'][p.paymentStatus]}
                                </span>
                            )
                        }
                    ]}
                    actions={(p: any) => (
                        <button
                            onClick={(e) => { e.stopPropagation(); onDelete(p.id); }}
                            className="p-2 hover:bg-red-50 text-red-400 hover:text-red-600 rounded-lg transition-colors"
                        >
                            <Trash2 size={16} />
                        </button>
                    )}
                />
            </GlassCard>
        </div>
    );
};

const PaymentForm = ({ onCancel, onSuccess }: any) => {
    const [header, setHeader] = useState<Partial<CreatePaymentDto>>({
        orderNumber: `PAY-${Date.now().toString().slice(-4)}`,
        paymentDate: new Date().toISOString().split('T')[0],
        paymentMethod: PaymentMethod.BankTransfer,
        totalAmount: 0,
        companyId: 0,
        description: ''
    });
    const [partnerType, setPartnerType] = useState<'customer' | 'supplier' | 'none'>('none');

    const { data: customers } = useQuery({ queryKey: ['customers'], queryFn: customerService.getAll });
    const { data: suppliers } = useQuery({ queryKey: ['suppliers'], queryFn: supplierService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const createMutation = useMutation({ mutationFn: paymentService.create, onSuccess });

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        createMutation.mutate({ ...header as CreatePaymentDto, totalAmount: Number(header.totalAmount) });
    };

    return (
        <div className="max-w-2xl mx-auto space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-black text-gray-900">تسجيل مستند مالي</h1>
                    <p className="text-xs text-gray-400 font-bold uppercase tracking-wider">سندات القبض والصرف</p>
                </div>
            </div>

            <form onSubmit={handleSubmit} className="space-y-6">
                <GlassCard title="بيانات السند" className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">رقم السند</label>
                        <input className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-mono text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow" value={header.orderNumber} onChange={e => setHeader({ ...header, orderNumber: e.target.value })} required />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">الشركة</label>
                        <select className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow" value={header.companyId} onChange={e => setHeader({ ...header, companyId: Number(e.target.value) })} required>
                            <option value={0}>اختر الشركة</option>
                            {companies?.map(c => <option key={c.id} value={c.id}>{c.companyName}</option>)}
                        </select>
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">التاريخ</label>
                        <input type="date" className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow" value={header.paymentDate} onChange={e => setHeader({ ...header, paymentDate: e.target.value })} required />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">المبلغ</label>
                        <input type="number" step="0.01" className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-black text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow text-emerald-600" value={header.totalAmount} onChange={e => setHeader({ ...header, totalAmount: Number(e.target.value) })} required />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">نوع الشريك</label>
                        <select className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow" value={partnerType} onChange={e => {
                            const val = e.target.value as any;
                            setPartnerType(val);
                            setHeader({ ...header, customerId: undefined, supplierId: undefined });
                        }}>
                            <option value="none">سند عام (بدون شريك)</option>
                            <option value="customer">عميل (سند قبض)</option>
                            <option value="supplier">مورد (سند صرف)</option>
                        </select>
                    </div>
                    {partnerType !== 'none' && (
                        <div>
                            <label className="text-xs font-black text-gray-400 uppercase mb-2 block">
                                {partnerType === 'customer' ? 'العميل' : 'المورد'}
                            </label>
                            <select
                                className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                                value={partnerType === 'customer' ? (header.customerId || 0) : (header.supplierId || 0)}
                                onChange={e => setHeader({
                                    ...header,
                                    customerId: partnerType === 'customer' ? Number(e.target.value) : undefined,
                                    supplierId: partnerType === 'supplier' ? Number(e.target.value) : undefined
                                })}
                                required
                            >
                                <option value={0}>اختر {partnerType === 'customer' ? 'العميل' : 'المورد'}</option>
                                {partnerType === 'customer'
                                    ? customers?.map(c => <option key={c.id} value={c.id}>{c.customerName}</option>)
                                    : suppliers?.map(s => <option key={s.id} value={s.id}>{s.supplierName}</option>)
                                }
                            </select>
                        </div>
                    )}
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">طريقة الدفع</label>
                        <select className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow" value={header.paymentMethod} onChange={e => setHeader({ ...header, paymentMethod: Number(e.target.value) as any })}>
                            <option value={PaymentMethod.Cash}>كاش</option>
                            <option value={PaymentMethod.BankTransfer}>تحويل بنكي</option>
                            <option value={PaymentMethod.Check}>شيك</option>
                            <option value={PaymentMethod.CreditCard}>بطاقة ائتمان</option>
                        </select>
                    </div>
                    <div className="md:col-span-2">
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">الوصف / الملاحظات</label>
                        <textarea className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow h-24" value={header.description} onChange={e => setHeader({ ...header, description: e.target.value })} />
                    </div>
                </GlassCard>

                <div className="flex justify-end gap-3">
                    <button type="button" onClick={onCancel} className="px-8 py-3 rounded-2xl font-bold text-gray-500 hover:bg-gray-100 transition-all">إلغاء</button>
                    <button type="submit" disabled={createMutation.isPending} className="px-8 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] disabled:opacity-50 transition-all">
                        {createMutation.isPending ? 'جاري الحفظ...' : 'حفظ السند المالي'}
                    </button>
                </div>
            </form>
        </div>
    );
};

export default Payments;

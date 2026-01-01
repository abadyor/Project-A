import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { invoiceService, type CreateInvoiceDto } from '../services/transactionService';
import customerService from '../services/customerService';
import companyService from '../services/companyService';
import { Plus, Receipt, Trash2, DollarSign, Clock, CheckCircle2 } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';

const Invoices = () => {
    const queryClient = useQueryClient();
    const [view, setView] = useState<'list' | 'create'>('list');

    const deleteMutation = useMutation({
        mutationFn: invoiceService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['invoices'] })
    });

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذه الفاتورة؟')) deleteMutation.mutate(id);
    };

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            {view === 'list' ? (
                <InvoiceList onViewCreate={() => setView('create')} onDelete={handleDelete} />
            ) : (
                <InvoiceForm onCancel={() => setView('list')} onSuccess={() => setView('list')} />
            )}
        </div>
    );
};

const InvoiceList = ({ onViewCreate, onDelete }: any) => {
    const { data: invoices, isLoading } = useQuery({ queryKey: ['invoices'], queryFn: invoiceService.getAll });

    const stats = [
        { label: 'إجمالي الفواتير', value: invoices?.length || 0, icon: <Receipt className="text-blue-600" />, color: 'bg-blue-50' },
        { label: 'المدفوعة', value: invoices?.filter((i: any) => i.status === 3).length || 0, icon: <CheckCircle2 className="text-emerald-600" />, color: 'bg-emerald-50' },
        { label: 'المعلقة', value: invoices?.filter((i: any) => i.status === 1 || i.status === 2).length || 0, icon: <Clock className="text-amber-600" />, color: 'bg-amber-50' },
        { label: 'المتأخرة', value: invoices?.filter((i: any) => i.status === 4).length || 0, icon: <DollarSign className="text-red-600" />, color: 'bg-red-50' },
    ];

    return (
        <div className="space-y-6">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">إدارة الفواتير</h1>
                    <p className="text-gray-500 mt-1">إنشاء ومتابعة فواتير المبيعات والمشتريات.</p>
                </div>
                <button
                    onClick={onViewCreate}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> فاتورة جديدة
                </button>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                {stats.map((s, i) => (
                    <GlassCard key={i} className="py-4 px-6 flex items-center gap-4">
                        <div className={`p-3 rounded-2xl ${s.color}`}>{s.icon}</div>
                        <div>
                            <p className="text-xs font-bold text-gray-400 uppercase tracking-wider">{s.label}</p>
                            <p className="text-2xl font-black text-gray-900 leading-tight">{s.value}</p>
                        </div>
                    </GlassCard>
                ))}
            </div>

            <GlassCard title="سجل الفواتير">
                <DataGrid
                    isLoading={isLoading}
                    data={invoices || []}
                    columns={[
                        {
                            header: 'رقم الفاتورة / العميل',
                            accessor: (inv: any) => (
                                <div className="flex flex-col">
                                    <span className="font-bold text-gray-900 font-mono">{inv.invoiceNumber}</span>
                                    <span className="text-xs text-gray-500">{inv.customerName}</span>
                                </div>
                            )
                        },
                        {
                            header: 'التاريخ / الاستحقاق',
                            accessor: (inv: any) => (
                                <div className="flex flex-col gap-0.5">
                                    <span className="text-sm font-medium text-gray-600">{new Date(inv.invoiceDate).toLocaleDateString('ar-EG')}</span>
                                    <span className="text-[10px] text-amber-600 font-bold">يستحق: {new Date(inv.dueDate).toLocaleDateString('ar-EG')}</span>
                                </div>
                            )
                        },
                        {
                            header: 'الإجمالي / المتبقي',
                            accessor: (inv: any) => (
                                <div className="flex flex-col gap-0.5">
                                    <div className="flex items-center gap-1 font-black text-gray-900">
                                        <DollarSign size={12} className="text-emerald-600" />
                                        {inv.totalAmount.toLocaleString()}
                                    </div>
                                    <span className="text-[10px] text-red-500">متبقي: {inv.balanceAmount.toLocaleString()}</span>
                                </div>
                            )
                        },
                        {
                            header: 'الحالة',
                            accessor: (inv: any) => (
                                <span className={`px-2 py-1 rounded-lg text-[10px] font-black uppercase tracking-widest ${
                                    inv.status === 3 ? 'bg-emerald-50 text-emerald-600' : // Paid
                                    inv.status === 0 ? 'bg-gray-50 text-gray-600' :     // Draft
                                    inv.status === 4 ? 'bg-red-50 text-red-600' :      // Overdue
                                    inv.status === 2 ? 'bg-orange-50 text-orange-600' : // PartiallyPaid
                                    'bg-amber-50 text-amber-600'                        // Others
                                }`}>
                                    {[
                                        'مسودة', 'مُصدرة', 'مدفوعة جزئياً', 'مدفوعة', 'متأخرة', 'ملغاة'
                                    ][inv.status] || 'غير محدد'}
                                </span>
                            )
                        }
                    ]}
                    actions={(inv: any) => (
                        <button
                            onClick={(e) => { e.stopPropagation(); onDelete(inv.id); }}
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

const InvoiceForm = ({ onCancel, onSuccess }: any) => {
    const queryClient = useQueryClient();
    const [header, setHeader] = useState<Partial<CreateInvoiceDto>>({
        invoiceNumber: `INV-${Date.now().toString().slice(-6)}`,
        invoiceDate: new Date().toISOString().split('T')[0],
        dueDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
        type: 0 as any,
        customerId: 0,
        companyId: 0,
        totalAmount: 0
    });
    const [lines, setLines] = useState<any[]>([
        { itemName: '', quantity: 1, unitPrice: 0, taxRate: 0 }
    ]);

    const { data: customers } = useQuery({ queryKey: ['customers'], queryFn: customerService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const createMutation = useMutation({
        mutationFn: invoiceService.create,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['invoices'] });
            onSuccess();
        }
    });

    const addLine = () => setLines([...lines, { itemName: '', quantity: 1, unitPrice: 0, taxRate: 0 }]);
    const updateLine = (i: number, f: string, v: any) => {
        const n = [...lines];
        (n[i] as any)[f] = v;
        setLines(n);
    };
    const removeLine = (i: number) => {
        if (lines.length > 1) setLines(lines.filter((_, idx) => idx !== i));
    };

    const total = lines.reduce((sum, l) => sum + (Number(l.quantity) * Number(l.unitPrice)), 0);
    const tax = lines.reduce((sum, l) => sum + (Number(l.quantity) * Number(l.unitPrice) * Number(l.taxRate) / 100), 0);

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();

        const finalCompanyId = header.companyId || (companies && companies[0]?.id) || 0;
        const finalCustomerId = header.customerId || (customers && customers[0]?.id) || 0;

        const { customer, company, project, journal, ...rest } = header as any;

        createMutation.mutate({
            ...rest,
            companyId: Number(finalCompanyId),
            customerId: Number(finalCustomerId),
            totalAmount: total + tax,
            type: Number(header.type ?? 0) as any
        });
    };

    return (
        <div className="max-w-5xl mx-auto space-y-6">
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-black text-gray-900">إنشاء فاتورة جديدة</h1>
                    <p className="text-xs text-gray-400 font-bold uppercase tracking-wider">نظام الفواتير</p>
                </div>
                <div className="flex items-center gap-3">
                    <div className="px-4 py-2 rounded-xl bg-blue-50 border border-blue-100 text-blue-600">
                        <span className="text-sm font-black">الإجمالي: {(total + tax).toLocaleString()}</span>
                    </div>
                </div>
            </div>

            <form onSubmit={handleSubmit} className="space-y-6">
                <GlassCard title="بيانات الفاتورة" className="grid grid-cols-1 md:grid-cols-3 gap-6">
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">رقم الفاتورة</label>
                        <input
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-mono text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.invoiceNumber}
                            onChange={e => setHeader({ ...header, invoiceNumber: e.target.value })}
                            required
                        />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">التاريخ</label>
                        <input
                            type="date"
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.invoiceDate}
                            onChange={e => setHeader({ ...header, invoiceDate: e.target.value })}
                            required
                        />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">تاريخ الاستحقاق</label>
                        <input
                            type="date"
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.dueDate}
                            onChange={e => setHeader({ ...header, dueDate: e.target.value })}
                            required
                        />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">العميل</label>
                        <select
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.customerId}
                            onChange={e => setHeader({ ...header, customerId: Number(e.target.value) })}
                            required
                        >
                            <option value={0}>اختر العميل</option>
                            {customers?.map(c => <option key={c.id} value={c.id}>{c.customerName}</option>)}
                        </select>
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">الشركة</label>
                        <select
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.companyId}
                            onChange={e => setHeader({ ...header, companyId: Number(e.target.value) })}
                            required
                        >
                            <option value={0}>اختر الشركة</option>
                            {companies?.map(c => <option key={c.id} value={c.id}>{c.companyName}</option>)}
                        </select>
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">نوع الفاتورة</label>
                        <select
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.type}
                            onChange={e => setHeader({ ...header, type: Number(e.target.value) as any })}
                            required
                        >
                            <option value={0}>قياسية</option>
                            <option value={1}>عرض سعر</option>
                            <option value={2}>إشعار مدين</option>
                            <option value={3}>إشعار دائن</option>
                        </select>
                    </div>
                </GlassCard>

                <div className="relative overflow-hidden rounded-3xl border border-gray-100 bg-white/30 backdrop-blur-xl premium-shadow">
                    <table className="w-full text-right border-collapse">
                        <thead>
                            <tr className="bg-gray-50/50 text-gray-400 text-[10px] font-black uppercase tracking-widest border-b border-gray-100/50">
                                <th className="px-6 py-4">الوصف</th>
                                <th className="px-6 py-4 w-24">الكمية</th>
                                <th className="px-6 py-4 w-32">السعر</th>
                                <th className="px-6 py-4 w-24">الضريبة %</th>
                                <th className="px-6 py-4 w-32">الإجمالي</th>
                                <th className="px-4 py-4 w-12"></th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100/50">
                            {lines.map((line, i) => (
                                <tr key={i} className="group hover:bg-white/50 transition-colors">
                                    <td className="px-4 py-2">
                                        <input
                                            className="w-full p-2 bg-transparent font-bold text-gray-800 focus:bg-white rounded-xl outline-none transition-all text-xs"
                                            placeholder="اسم البند..."
                                            value={line.itemName}
                                            onChange={e => updateLine(i, 'itemName', e.target.value)}
                                            required
                                        />
                                    </td>
                                    <td className="px-4 py-2">
                                        <input
                                            type="number"
                                            className="w-full p-2 bg-transparent text-center font-black text-blue-600 focus:bg-white rounded-xl outline-none transition-all text-sm"
                                            value={line.quantity}
                                            onChange={e => updateLine(i, 'quantity', e.target.value)}
                                            required
                                        />
                                    </td>
                                    <td className="px-4 py-2">
                                        <input
                                            type="number"
                                            step="0.01"
                                            className="w-full p-2 bg-transparent text-center font-black text-emerald-600 focus:bg-white rounded-xl outline-none transition-all text-sm"
                                            value={line.unitPrice}
                                            onChange={e => updateLine(i, 'unitPrice', e.target.value)}
                                            required
                                        />
                                    </td>
                                    <td className="px-4 py-2">
                                        <input
                                            type="number"
                                            className="w-full p-2 bg-transparent text-center font-black text-amber-600 focus:bg-white rounded-xl outline-none transition-all text-sm"
                                            value={line.taxRate}
                                            onChange={e => updateLine(i, 'taxRate', e.target.value)}
                                            required
                                        />
                                    </td>
                                    <td className="px-4 py-2 text-center font-black text-gray-900">
                                        {(Number(line.quantity) * Number(line.unitPrice) * (1 + Number(line.taxRate) / 100)).toLocaleString()}
                                    </td>
                                    <td className="px-4 py-2 text-center">
                                        <button type="button" onClick={() => removeLine(i)} className="p-1 hover:bg-red-50 text-red-300 hover:text-red-500 rounded-lg transition-colors">×</button>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                        <tfoot className="bg-gray-50/80 backdrop-blur font-black">
                            <tr>
                                <td colSpan={4} className="px-8 py-5 text-gray-400 uppercase text-xs tracking-widest">الإجمالي قبل الضريبة</td>
                                <td className="px-6 py-5 text-center text-gray-900 text-lg">{total.toLocaleString()}</td>
                                <td className="px-4 py-5"></td>
                            </tr>
                            <tr>
                                <td colSpan={4} className="px-8 py-3 text-gray-400 uppercase text-xs tracking-widest">الضريبة</td>
                                <td className="px-6 py-3 text-center text-amber-600 text-lg">{tax.toLocaleString()}</td>
                                <td className="px-4 py-3"></td>
                            </tr>
                            <tr className="border-t-2 border-gray-200">
                                <td colSpan={4} className="px-8 py-5 text-gray-900 uppercase text-sm tracking-widest">الإجمالي النهائي</td>
                                <td className="px-6 py-5 text-center text-blue-600 text-2xl">{(total + tax).toLocaleString()}</td>
                                <td className="px-4 py-5"></td>
                            </tr>
                        </tfoot>
                    </table>
                </div>

                <div className="flex items-center justify-between">
                    <button
                        type="button"
                        onClick={addLine}
                        className="px-6 py-3 border border-dashed border-gray-200 text-gray-400 text-sm font-bold rounded-2xl hover:border-blue-500 hover:text-blue-500 hover:bg-blue-50 transition-all flex items-center gap-2"
                    >
                        <Plus size={18} /> إضافة بند جديد
                    </button>

                    <div className="flex items-center gap-4">
                        <button
                            type="button"
                            onClick={onCancel}
                            className="px-6 py-3 text-gray-500 font-bold hover:bg-gray-100 rounded-2xl transition-colors"
                        >
                            إلغاء
                        </button>
                        <button
                            type="submit"
                            disabled={createMutation.isPending}
                            className="px-10 py-4 bg-blue-600 text-white font-black rounded-2xl shadow-xl shadow-blue-200 hover:bg-blue-700 active:scale-[0.98] transition-all disabled:opacity-50 flex items-center gap-3"
                        >
                            {createMutation.isPending ? (
                                <>
                                    <div className="w-5 h-5 border-2 border-white/20 border-t-white rounded-full animate-spin" />
                                    جاري الحفظ...
                                </>
                            ) : (
                                <>
                                    <Receipt size={20} />
                                    حفظ الفاتورة
                                </>
                            )}
                        </button>
                    </div>
                </div>
            </form>
        </div>
    );
};

export default Invoices;

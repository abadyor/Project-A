import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { journalEntryService, type CreateJournalEntryDto, type CreateJournalEntryLineDto, JournalStatus } from '../services/transactionService';
import { accountService, costCenterService } from '../services/masterDataService';
import projectService from '../services/projectService';
import companyService from '../services/companyService';
import { Plus, FileText, Trash2, ArrowRight, Save, History, Calculator, BadgeCheck, AlertCircle, Send, CheckCircle, XCircle, Clock, Eye } from 'lucide-react';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';

const JournalEntries = () => {
    const queryClient = useQueryClient();
    const [view, setView] = useState<'list' | 'create'>('list');

    const deleteMutation = useMutation({
        mutationFn: journalEntryService.delete,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['journalEntries'] })
    });

    const handleDelete = (id: number) => {
        if (confirm('هل أنت متأكد من حذف هذا القيد؟')) deleteMutation.mutate(id);
    };

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            {view === 'list' ? (
                <JournalList onViewCreate={() => setView('create')} onDelete={handleDelete} />
            ) : (
                <JournalForm onCancel={() => setView('list')} onSuccess={() => setView('list')} />
            )}
        </div>
    );
};

const JournalList = ({ onViewCreate, onDelete }: any) => {
    const { data: journals, isLoading } = useQuery({ queryKey: ['journalEntries'], queryFn: journalEntryService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });

    const stats = [
        { label: 'إجمالي القيود', value: journals?.length || 0, icon: <FileText className="text-blue-600" />, color: 'bg-blue-50' },
        { label: 'مُرحلة', value: journals?.filter((j: any) => j.status === JournalStatus.Posted).length || 0, icon: <BadgeCheck className="text-emerald-600" />, color: 'bg-emerald-50' },
        { label: 'مسودات', value: journals?.filter((j: any) => j.status === JournalStatus.Draft).length || 0, icon: <History className="text-amber-600" />, color: 'bg-amber-50' },
        { label: 'قيد المراجعة', value: journals?.filter((j: any) => j.status === JournalStatus.Submitted || j.status === JournalStatus.Approved).length || 0, icon: <Clock className="text-orange-600" />, color: 'bg-orange-50' },
    ];

    return (
        <div className="space-y-6">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">قيود اليومية</h1>
                    <p className="text-gray-500 mt-1">إدخال ومراجعة كافة المعاملات المالية للشركة.</p>
                </div>
                <button
                    onClick={onViewCreate}
                    className="flex items-center gap-2 px-6 py-3 bg-blue-600 text-white rounded-2xl font-bold premium-shadow hover:scale-[1.02] active:scale-[0.98] transition-all"
                >
                    <Plus size={20} /> قيد جديد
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

            <GlassCard title="سجل المعاملات">
                <DataGrid
                    isLoading={isLoading}
                    data={journals || []}
                    columns={[
                        {
                            header: 'رقم القيد / المرجع',
                            accessor: (j: any) => (
                                <div className="flex flex-col">
                                    <span className="font-bold text-gray-900">{j.journalNumber}</span>
                                    <div className="flex gap-1 mt-1">
                                        <span className="text-[9px] px-1.5 py-0.5 bg-gray-100 text-gray-500 rounded uppercase font-bold">
                                            {['بسيط', 'مركب', 'تسوية', 'إقفال', 'افتتاحي', 'بين الشركات'][j.type]}
                                        </span>
                                        <span className="text-[10px] text-gray-400 font-mono">
                                            REF: {j.referenceNumber || '-'}
                                        </span>
                                    </div>
                                </div>
                            )
                        },
                        {
                            header: 'التاريخ / الشركة',
                            accessor: (j: any) => (
                                <div className="flex flex-col">
                                    <span className="text-sm font-medium text-gray-600">{new Date(j.journalDate).toLocaleDateString('ar-EG')}</span>
                                    <span className="text-[10px] text-blue-500 font-bold">
                                        {companies?.find(c => c.id === j.companyId)?.companyName || 'Unknown Corp'}
                                    </span>
                                </div>
                            )
                        },
                        {
                            header: 'الوصف',
                            accessor: (j: any) => <span className="text-xs text-gray-500 inline-block max-w-[250px] truncate">{j.description}</span>
                        },
                        {
                            header: 'المدين / الدائن',
                            accessor: (j: any) => (
                                <div className="flex flex-col text-[10px] font-mono">
                                    <span className="text-emerald-600">DR: {j.totalDebit.toLocaleString()}</span>
                                    <span className="text-amber-600">CR: {j.totalCredit.toLocaleString()}</span>
                                </div>
                            )
                        },
                        {
                            header: 'الحالة',
                            accessor: (j: any) => {
                                const statusConfig = {
                                    [JournalStatus.Draft]: { label: 'مسودة', color: 'bg-gray-50 text-gray-600', icon: <History size={12} /> },
                                    [JournalStatus.Submitted]: { label: 'مرسل للمراجعة', color: 'bg-blue-50 text-blue-600', icon: <Send size={12} /> },
                                    [JournalStatus.Approved]: { label: 'مُعتمد', color: 'bg-orange-50 text-orange-600', icon: <CheckCircle size={12} /> },
                                    [JournalStatus.Posted]: { label: 'مُرحل', color: 'bg-emerald-50 text-emerald-600', icon: <BadgeCheck size={12} /> },
                                    [JournalStatus.Rejected]: { label: 'مرفوض', color: 'bg-red-50 text-red-600', icon: <XCircle size={12} /> },
                                    [JournalStatus.Cancelled]: { label: 'ملغى', color: 'bg-gray-50 text-gray-500', icon: <XCircle size={12} /> },
                                };

                                const config = statusConfig[j.status as keyof typeof statusConfig] || statusConfig[JournalStatus.Draft];
                                return (
                                    <div className={`px-2 py-1 rounded-lg text-[10px] font-black uppercase tracking-widest ${config.color} flex items-center gap-1`}>
                                        {config.icon}
                                        {config.label}
                                    </div>
                                );
                            }
                        }
                    ]}
                    actions={(j: any) => (
                        <div className="flex items-center gap-1">
                            {/* عرض التفاصيل */}
                            <button
                                onClick={(e) => { e.stopPropagation(); /* TODO: Open details modal */ }}
                                className="p-2 hover:bg-blue-50 text-blue-400 hover:text-blue-600 rounded-lg transition-colors"
                                title="عرض التفاصيل"
                            >
                                <Eye size={16} />
                            </button>

                            {/* العمليات حسب الحالة */}
                            {j.status === JournalStatus.Draft && (
                                <>
                                    <button
                                        onClick={(e) => { e.stopPropagation(); /* TODO: Submit journal */ }}
                                        className="p-2 hover:bg-blue-50 text-blue-400 hover:text-blue-600 rounded-lg transition-colors"
                                        title="إرسال للمراجعة"
                                    >
                                        <Send size={16} />
                                    </button>
                                    <button
                                        onClick={(e) => { e.stopPropagation(); onDelete(j.id); }}
                                        className="p-2 hover:bg-red-50 text-red-400 hover:text-red-600 rounded-lg transition-colors"
                                        title="حذف"
                                    >
                                        <Trash2 size={16} />
                                    </button>
                                </>
                            )}

                            {j.status === JournalStatus.Submitted && (
                                <>
                                    <button
                                        onClick={(e) => { e.stopPropagation(); /* TODO: Approve journal */ }}
                                        className="p-2 hover:bg-green-50 text-green-400 hover:text-green-600 rounded-lg transition-colors"
                                        title="موافقة"
                                    >
                                        <CheckCircle size={16} />
                                    </button>
                                    <button
                                        onClick={(e) => { e.stopPropagation(); /* TODO: Reject journal */ }}
                                        className="p-2 hover:bg-red-50 text-red-400 hover:text-red-600 rounded-lg transition-colors"
                                        title="رفض"
                                    >
                                        <XCircle size={16} />
                                    </button>
                                </>
                            )}

                            {j.status === JournalStatus.Approved && (
                                <button
                                    onClick={(e) => { e.stopPropagation(); /* TODO: Post journal */ }}
                                    className="p-2 hover:bg-emerald-50 text-emerald-400 hover:text-emerald-600 rounded-lg transition-colors"
                                    title="ترحيل"
                                >
                                    <BadgeCheck size={16} />
                                </button>
                            )}

                            {(j.status === JournalStatus.Submitted || j.status === JournalStatus.Approved) && (
                                <button
                                    onClick={(e) => { e.stopPropagation(); /* TODO: Cancel journal */ }}
                                    className="p-2 hover:bg-gray-50 text-gray-400 hover:text-gray-600 rounded-lg transition-colors"
                                    title="إلغاء"
                                >
                                    <XCircle size={16} />
                                </button>
                            )}
                        </div>
                    )}
                />
            </GlassCard>
        </div>
    );
};

const JournalForm = ({ onCancel, onSuccess }: any) => {
    const queryClient = useQueryClient();
    const [header, setHeader] = useState<Partial<CreateJournalEntryDto>>({
        journalNumber: `JV-${Date.now().toString().slice(-4)}`,
        journalDate: new Date().toISOString().split('T')[0],
        description: '',
        companyId: 0,
        type: 0,
        referenceNumber: ''
    });
    const [lines, setLines] = useState<CreateJournalEntryLineDto[]>([
        { accountId: 0, description: '', debitAmount: 0, creditAmount: 0 },
        { accountId: 0, description: '', debitAmount: 0, creditAmount: 0 }
    ]);

    const { data: accounts } = useQuery({ queryKey: ['accounts'], queryFn: accountService.getAll });
    const { data: companies } = useQuery({ queryKey: ['companies'], queryFn: companyService.getAll });
    const { data: costCenters } = useQuery({ queryKey: ['costCenters'], queryFn: costCenterService.getAll });
    const { data: projects } = useQuery({ queryKey: ['projects'], queryFn: projectService.getAll });

    const createMutation = useMutation({
        mutationFn: journalEntryService.create,
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['journalEntries'] });
            onSuccess();
        }
    });

    const totalDebit = lines.reduce((sum, l) => sum + (Number(l.debitAmount) || 0), 0);
    const totalCredit = lines.reduce((sum, l) => sum + (Number(l.creditAmount) || 0), 0);
    const diff = Math.abs(totalDebit - totalCredit);
    const isBalanced = diff < 0.01 && totalDebit > 0;

    const addLine = () => setLines([...lines, { accountId: 0, description: '', debitAmount: 0, creditAmount: 0 }]);
    const updateLine = (i: number, f: keyof CreateJournalEntryLineDto, v: any) => {
        const n = [...lines];
        (n[i] as any)[f] = v;
        // Auto-clear other field if one is entered
        if (f === 'debitAmount' && Number(v) > 0) n[i].creditAmount = 0;
        if (f === 'creditAmount' && Number(v) > 0) n[i].debitAmount = 0;
        setLines(n);
    };
    const removeLine = (i: number) => {
        if (lines.length > 2) setLines(lines.filter((_, idx) => idx !== i));
    };

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        if (!isBalanced) return;

        const { company, entryDetails, ...rest } = header as any;

        createMutation.mutate({
            ...rest,
            companyId: Number(header.companyId || (companies && companies[0]?.id) || 0),
            entryDetails: lines.map(l => {
                const { account, project, costCenter, ...lineRest } = l as any;
                return {
                    ...lineRest,
                    debitAmount: Number(l.debitAmount),
                    creditAmount: Number(l.creditAmount),
                    accountId: Number(l.accountId),
                    projectId: l.projectId ? Number(l.projectId) : null,
                    costCenterId: l.costCenterId ? Number(l.costCenterId) : null
                };
            })
        });
    };

    return (
        <div className="max-w-6xl mx-auto space-y-6">
            <div className="flex items-center justify-between">
                <div className="flex items-center gap-4">
                    <button onClick={onCancel} className="p-2 hover:bg-gray-100 rounded-xl text-gray-400 transition-colors">
                        <ArrowRight size={24} />
                    </button>
                    <div>
                        <h1 className="text-2xl font-black text-gray-900">إضافة قيد جديد</h1>
                        <p className="text-xs text-gray-400 font-bold uppercase tracking-wider">السندات والقيود اليومية</p>
                    </div>
                </div>
                <div className="flex items-center gap-3">
                    <div className={`px-4 py-2 rounded-xl flex items-center gap-2 border ${isBalanced ? 'bg-emerald-50 border-emerald-100 text-emerald-600' : 'bg-red-50 border-red-100 text-red-600'}`}>
                        <Calculator size={18} />
                        <span className="text-sm font-black">{isBalanced ? 'القيد متزن' : `الفرق: ${diff.toLocaleString()}`}</span>
                    </div>
                </div>
            </div>

            <form onSubmit={handleSubmit} className="space-y-6">
                <GlassCard title="بيانات السند" className="grid grid-cols-1 md:grid-cols-4 gap-6">
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">رقم القيد</label>
                        <input
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-mono text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.journalNumber}
                            onChange={e => setHeader({ ...header, journalNumber: e.target.value })}
                            required
                        />
                    </div>
                    <div>
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">التاريخ</label>
                        <input
                            type="date"
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            value={header.journalDate}
                            onChange={e => setHeader({ ...header, journalDate: e.target.value })}
                            required
                        />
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
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">المرجع / السند</label>
                        <input
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            placeholder="رقم مرجع خارجي..."
                            value={header.referenceNumber}
                            onChange={e => setHeader({ ...header, referenceNumber: e.target.value })}
                        />
                    </div>
                    <div className="md:col-span-4">
                        <label className="text-xs font-black text-gray-400 uppercase mb-2 block">البيان العام</label>
                        <input
                            className="w-full px-4 py-3 bg-gray-50 border-transparent rounded-2xl font-medium text-sm focus:bg-white focus:border-blue-500/30 outline-none transition-all premium-shadow"
                            placeholder="وصف موجز للمعاملة التجارية..."
                            value={header.description}
                            onChange={e => setHeader({ ...header, description: e.target.value })}
                            required
                        />
                    </div>
                </GlassCard>

                <div className="relative overflow-hidden rounded-3xl border border-gray-100 bg-white/30 backdrop-blur-xl premium-shadow">
                    <table className="w-full text-right border-collapse">
                        <thead>
                            <tr className="bg-gray-50/50 text-gray-400 text-[10px] font-black uppercase tracking-widest border-b border-gray-100/50">
                                <th className="px-6 py-4">الحساب</th>
                                <th className="px-6 py-4">مركز التكلفة / المشروع</th>
                                <th className="px-6 py-4">البيان</th>
                                <th className="px-6 py-4 w-32 border-r border-gray-100/50">مدين (+)</th>
                                <th className="px-6 py-4 w-32">دائن (-)</th>
                                <th className="px-4 py-4 w-12"></th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100/50">
                            {lines.map((line, i) => (
                                <tr key={i} className="group hover:bg-white/50 transition-colors">
                                    <td className="px-4 py-2">
                                        <select
                                            className="w-full p-2 bg-transparent font-bold text-gray-800 focus:bg-white rounded-xl outline-none transition-all text-xs"
                                            value={line.accountId}
                                            onChange={e => updateLine(i, 'accountId', e.target.value)}
                                            required
                                        >
                                            <option value={0}>اختر الحساب...</option>
                                            {accounts?.filter(a => a.level === 4).map(a => <option key={a.id} value={a.id}>{a.accountCode} - {a.accountNameAR}</option>)}
                                        </select>
                                    </td>
                                    <td className="px-4 py-2 space-y-1">
                                        <select className="w-full p-1 bg-transparent text-[9px] text-blue-600 font-bold border-none outline-none" value={line.costCenterId || ''} onChange={e => updateLine(i, 'costCenterId', e.target.value ? Number(e.target.value) : undefined)}>
                                            <option value="">مركز التكلفة</option>
                                            {costCenters?.map((cc: any) => <option key={cc.id} value={cc.id}>{cc.costCenterName}</option>)}
                                        </select>
                                        <select className="w-full p-1 bg-transparent text-[9px] text-purple-600 font-bold border-none outline-none" value={line.projectId || ''} onChange={e => updateLine(i, 'projectId', e.target.value ? Number(e.target.value) : undefined)}>
                                            <option value="">المشروع</option>
                                            {projects?.map((p: any) => <option key={p.id} value={p.id}>{p.projectName}</option>)}
                                        </select>
                                    </td>
                                    <td className="px-4 py-2">
                                        <input
                                            className="w-full p-2 bg-transparent text-gray-500 font-medium focus:bg-white rounded-xl outline-none transition-all text-xs"
                                            placeholder="بيان السطر..."
                                            value={line.description}
                                            onChange={e => updateLine(i, 'description', e.target.value)}
                                        />
                                    </td>
                                    <td className="px-4 py-2 border-r border-gray-100/50">
                                        <input
                                            type="number"
                                            className="w-full p-2 bg-transparent text-center font-black text-emerald-600 focus:bg-white rounded-xl outline-none transition-all text-sm"
                                            value={line.debitAmount || ''}
                                            onChange={e => updateLine(i, 'debitAmount', e.target.value)}
                                        />
                                    </td>
                                    <td className="px-4 py-2">
                                        <input
                                            type="number"
                                            className="w-full p-2 bg-transparent text-center font-black text-amber-600 focus:bg-white rounded-xl outline-none transition-all text-sm"
                                            value={line.creditAmount || ''}
                                            onChange={e => updateLine(i, 'creditAmount', e.target.value)}
                                        />
                                    </td>
                                    <td className="px-4 py-2 text-center">
                                        <button type="button" onClick={() => removeLine(i)} className="p-1 hover:bg-red-50 text-red-300 hover:text-red-500 rounded-lg transition-colors">×</button>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                        <tfoot className="bg-gray-50/80 backdrop-blur font-black">
                            <tr>
                                <td colSpan={3} className="px-8 py-5 text-gray-400 uppercase text-xs tracking-widest">إجمالي الحركات</td>
                                <td className="px-6 py-5 text-center text-emerald-600 text-lg border-r border-gray-100/50">{totalDebit.toLocaleString()}</td>
                                <td className="px-6 py-5 text-center text-amber-600 text-lg">{totalCredit.toLocaleString()}</td>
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
                        {!isBalanced && (
                            <div className="flex items-center gap-2 text-red-500 animate-pulse bg-red-50 px-4 py-2 rounded-xl border border-red-100">
                                <AlertCircle size={18} />
                                <span className="text-sm font-bold">القيد يحتاج للتوازن للاستمرار</span>
                            </div>
                        )}
                        <button
                            type="submit"
                            disabled={createMutation.isPending || !isBalanced}
                            className="px-10 py-4 bg-blue-600 text-white font-black rounded-2xl shadow-xl shadow-blue-200 hover:bg-blue-700 active:scale-[0.98] transition-all disabled:opacity-50 flex items-center gap-3"
                        >
                            {createMutation.isPending ? (
                                <>
                                    <div className="w-5 h-5 border-2 border-white/20 border-t-white rounded-full animate-spin" />
                                    جاري الحفظ...
                                </>
                            ) : (
                                <>
                                    <Save size={20} />
                                    حفظ وترحيل القيد
                                </>
                            )}
                        </button>
                    </div>
                </div>
            </form>
        </div>
    );
};

export default JournalEntries;

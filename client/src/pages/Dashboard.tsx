import { useQuery } from '@tanstack/react-query';
import companyService from '../services/companyService';
import projectService from '../services/projectService';
import {
    Building2, FolderKanban, Wallet, TrendingUp,
    ArrowUpRight, ArrowDownRight, Clock, ShieldCheck
} from 'lucide-react';

const Dashboard = () => {
    const { data: companies, isLoading: companiesLoading } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll,
    });

    const { data: projects, isLoading: projectsLoading } = useQuery({
        queryKey: ['projects'],
        queryFn: projectService.getAll,
    });

    const totalBudget = projects?.reduce((acc, p) => acc + (p.totalBudget || 0), 0) || 0;

    return (
        <div className="space-y-8 animate-in fade-in slide-in-from-bottom-4 duration-700">
            {/* Page Header */}
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-extrabold tracking-tight text-gray-900 font-inter">لوحة المعلومات الرئيسية</h1>
                    <p className="text-gray-500 mt-1">نظرة عامة على الأداء المالي والمشاريع الحالية.</p>
                </div>
                <div className="flex items-center gap-3">
                    <button className="px-4 py-2 bg-white border border-border rounded-xl text-sm font-semibold hover:bg-accent transition-colors premium-shadow">
                        تصدير البيانات
                    </button>
                    <button className="px-4 py-2 bg-blue-600 text-white rounded-xl text-sm font-semibold hover:bg-blue-700 transition-colors premium-shadow shadow-blue-100">
                        تقرير سريع
                    </button>
                </div>
            </div>

            {/* KPI Grid */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
                <StatCard
                    title="إجمالي الشركات"
                    value={companiesLoading ? '...' : companies?.length}
                    icon={<Building2 size={24} />}
                    color="blue"
                    trend="+2 هذا الشهر"
                />
                <StatCard
                    title="المشاريع النشطة"
                    value={projectsLoading ? '...' : projects?.length}
                    icon={<FolderKanban size={24} />}
                    color="indigo"
                    trend="+50% إنتاجية"
                />
                <StatCard
                    title="الميزانية الإجمالية"
                    value={projectsLoading ? '...' : totalBudget.toLocaleString('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 })}
                    icon={<TrendingUp size={24} />}
                    color="emerald"
                    trend="+12.5% نمو"
                />
                <StatCard
                    title="السيولة المتوفرة"
                    value="$1.2M"
                    icon={<Wallet size={24} />}
                    color="amber"
                    trend="مستقر"
                />
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                {/* Main chart placeholder / Activity Table */}
                <div className="lg:col-span-2 glass-card rounded-3xl p-8 relative overflow-hidden">
                    <div className="flex items-center justify-between mb-8">
                        <div>
                            <h2 className="text-xl font-bold">أحدث المشاريع والنشاطات</h2>
                            <p className="text-sm text-gray-500 mt-1">آخر التحديثات المسجلة في النظام.</p>
                        </div>
                        <button className="text-blue-600 font-semibold text-sm hover:underline">عرض الكل</button>
                    </div>

                    {projectsLoading ? (
                        <div className="flex items-center justify-center h-64">
                            <span className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></span>
                        </div>
                    ) : (
                        <div className="overflow-x-auto">
                            <table className="w-full">
                                <thead>
                                    <tr className="text-right text-sm text-gray-400 border-b border-gray-100">
                                        <th className="pb-4 font-medium">اسم المشروع</th>
                                        <th className="pb-4 font-medium px-4 text-center">الشركة</th>
                                        <th className="pb-4 font-medium text-center">الحالة</th>
                                        <th className="pb-4 font-medium text-left">الميزانية</th>
                                    </tr>
                                </thead>
                                <tbody className="divide-y divide-gray-50">
                                    {projects?.slice(0, 5).map(project => (
                                        <tr key={project.id} className="group hover:bg-gray-50/50 transition-colors">
                                            <td className="py-4">
                                                <div className="flex items-center gap-3">
                                                    <div className="w-10 h-10 bg-blue-50 rounded-xl flex items-center justify-center text-blue-600">
                                                        <ShieldCheck size={18} />
                                                    </div>
                                                    <div>
                                                        <p className="font-bold text-gray-800">{project.projectName}</p>
                                                        <p className="text-xs text-gray-400">كود: {project.id}</p>
                                                    </div>
                                                </div>
                                            </td>
                                            <td className="py-4 px-4 text-center">
                                                <span className="text-sm text-gray-600 bg-gray-100 px-3 py-1 rounded-full">{companies?.find(c => c.id === project.companyId)?.companyName || 'Unknown Corp'}</span>
                                            </td>
                                            <td className="py-4 text-center">
                                                <span className={`px-3 py-1 rounded-lg text-xs font-bold
                                                    ${project.status === 0 ? 'bg-emerald-50 text-emerald-600' : 'bg-gray-100 text-gray-500'}`}>
                                                    {project.status === 0 ? 'نشط' : (project.status === 1 ? 'مغلق' : project.status)}
                                                </span>
                                            </td>
                                            <td className="py-4 text-left font-semibold text-gray-900">
                                                {(project.totalBudget || 0).toLocaleString('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 })}
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    )}
                </div>

                {/* Side Content / Quick Stats */}
                <div className="space-y-6">
                    <div className="bg-gradient-to-br from-blue-600 to-indigo-700 rounded-3xl p-8 text-white premium-shadow">
                        <div className="flex items-center justify-between mb-6">
                            <h3 className="font-bold text-lg opacity-90">ملخص سريع</h3>
                            <Clock size={20} className="opacity-60" />
                        </div>
                        <div className="space-y-6">
                            <div className="flex items-center justify-between border-b border-white/10 pb-4">
                                <div>
                                    <p className="text-sm opacity-60">فواتير مستحقة</p>
                                    <p className="text-2xl font-bold mt-1">$45,200</p>
                                </div>
                                <ArrowUpRight className="text-emerald-400" />
                            </div>
                            <div className="flex items-center justify-between">
                                <div>
                                    <p className="text-sm opacity-60">مصاريف شهرية</p>
                                    <p className="text-2xl font-bold mt-1">$12,800</p>
                                </div>
                                <ArrowDownRight className="text-amber-400" />
                            </div>
                        </div>
                        <button className="w-full mt-8 py-3 bg-white/10 hover:bg-white/20 transition-colors rounded-xl font-bold text-sm backdrop-blur-sm border border-white/20">
                            فتح التفاصيل
                        </button>
                    </div>

                    <div className="glass-card rounded-3xl p-8">
                        <h3 className="font-bold text-lg mb-6 text-gray-800">تنبيهات النظام</h3>
                        <div className="space-y-4">
                            <NotificationItem message="تمت الموافقة على طلب دفع جديد" time="منذ ساعتين" />
                            <NotificationItem message="مشروع 'السد العالي' يحتاج مراجعة ميزانية" time="منذ 5 ساعات" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

const StatCard = ({ title, value, icon, color, trend }: any) => {
    const colors: any = {
        blue: 'bg-blue-50 text-blue-600',
        indigo: 'bg-indigo-50 text-indigo-600',
        emerald: 'bg-green-50 text-green-600',
        amber: 'bg-amber-50 text-amber-600'
    };

    return (
        <div className="glass-card rounded-3xl p-6 relative group hover:-translate-y-1 transition-transform duration-300">
            <div className={`p-3 rounded-2xl w-fit mb-4 transition-colors ${colors[color]}`}>
                {icon}
            </div>
            <p className="text-gray-500 font-medium text-sm">{title}</p>
            <div className="mt-1 flex items-end justify-between">
                <p className="text-2xl font-black text-gray-900">{value}</p>
                <span className="text-xs font-bold text-emerald-500 flex items-center gap-1">
                    {trend}
                </span>
            </div>
        </div>
    );
};

const NotificationItem = ({ message, time }: any) => (
    <div className="flex gap-4 p-3 hover:bg-gray-50 rounded-2xl transition-colors cursor-pointer group">
        <div className="w-2 h-2 mt-2 rounded-full bg-blue-600 shrink-0 group-hover:scale-125 transition-transform" />
        <div>
            <p className="text-sm font-medium text-gray-800 leading-snug">{message}</p>
            <p className="text-xs text-gray-400 mt-1">{time}</p>
        </div>
    </div>
);

export default Dashboard;

import { useState } from 'react';
import { useQuery, useMutation } from '@tanstack/react-query';
import reportService, { type ReportDefinition, type ExecuteReportRequest } from '../services/reportService';
import companyService from '../services/companyService';
import { accountService } from '../services/masterDataService';
import {
    FileText, Filter, Download, PieChart, Layers, Printer,
    TrendingUp, BarChart3, Activity, DollarSign, Users,
    Building2, Calculator, Target, AlertTriangle, Zap,
    Star, Award, Trophy, Crown, Sparkles, Rocket, Gem
} from 'lucide-react';
import { GlassCard } from '../components/GlassCard';

// Custom CSS for animations
const customStyles = `
    .animation-delay-200 {
        animation-delay: 0.2s;
    }
    .animation-delay-400 {
        animation-delay: 0.4s;
    }
    .animation-delay-600 {
        animation-delay: 0.6s;
    }
    .animate-fade-in {
        animation: fadeIn 0.6s ease-out;
    }
    .animate-slide-up {
        animation: slideUp 0.5s ease-out;
    }
    @keyframes fadeIn {
        from { opacity: 0; transform: translateY(20px); }
        to { opacity: 1; transform: translateY(0); }
    }
    @keyframes slideUp {
        from { opacity: 0; transform: translateY(30px); }
        to { opacity: 1; transform: translateY(0); }
    }
`;

// Add styles to document
if (typeof document !== 'undefined') {
    const style = document.createElement('style');
    style.textContent = customStyles;
    document.head.appendChild(style);
}

const Reports = () => {
    const [selectedReportCode, setSelectedReportCode] = useState<string | null>(null);
    const [selectedCompanyId, setSelectedCompanyId] = useState<number>(1);
    const [reportResult, setReportResult] = useState<any>(null);
    const [activeCategory, setActiveCategory] = useState<string>('all');

    // Filter States
    const [reportYear, setReportYear] = useState<number>(new Date().getFullYear());
    const [reportMonth, setReportMonth] = useState<number | null>(null);
    const [startDate, setStartDate] = useState<string>(new Date(new Date().getFullYear(), 0, 1).toISOString().split('T')[0]);
    const [endDate, setEndDate] = useState<string>(new Date().toISOString().split('T')[0]);
    const [daysThreshold, setDaysThreshold] = useState<number>(90);
    const [selectedAccountId, setSelectedAccountId] = useState<number | null>(null);

    // Fetch Available Reports
    const { data: reports, isLoading: reportsLoading } = useQuery({
        queryKey: ['available-reports'],
        queryFn: reportService.getAvailableReports
    });

    // Fetch Companies for selection
    const { data: companies } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll
    });

    // Fetch Accounts for General Ledger report
    const { data: accounts } = useQuery({
        queryKey: ['accounts'],
        queryFn: accountService.getAll,
        enabled: selectedReportCode === 'GENERAL_LEDGER'
    });

    const executeMutation = useMutation({
        mutationFn: (request: ExecuteReportRequest) => reportService.executeReport(request),
        onSuccess: (data) => {
            setReportResult(data);
        }
    });

    const handleRunReport = () => {
        if (selectedReportCode) {
            const params: Record<string, string> = {};

            if (selectedReportCode === 'SALES_MONTHLY') {
                params.year = reportYear.toString();
                if (reportMonth) params.month = reportMonth.toString();
            } else if (selectedReportCode === 'SLOW_INVENTORY') {
                params.daysThreshold = daysThreshold.toString();
            } else if (selectedReportCode === 'GENERAL_LEDGER') {
                if (!selectedAccountId) {
                    alert('يرجى اختيار حساب لعرض دفتر الأستاذ');
                    return;
                }
                params.accountId = selectedAccountId.toString();
                params.startDate = startDate;
                params.endDate = endDate;
            } else {
                params.startDate = startDate;
                params.endDate = endDate;
            }

            executeMutation.mutate({
                reportCode: selectedReportCode,
                companyId: selectedCompanyId,
                parameters: params
            });
        }
    };

    // Render Result Section based on Report Code
    const renderResult = () => {
        if (!reportResult) return null;

        if (selectedReportCode === 'TRIAL_BALANCE') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">رقم الحساب</th>
                                <th className="px-4 py-3">اسم الحساب</th>
                                <th className="px-4 py-3">رصيد افتتاحي</th>
                                <th className="px-4 py-3 text-red-600">مدين</th>
                                <th className="px-4 py-3 text-green-600">دائن</th>
                                <th className="px-4 py-3 rounded-tl-lg">رصيد نهائي</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.accountCode}</td>
                                    <td className="px-4 py-3">{row.accountName}</td>
                                    <td className="px-4 py-3">{row.openingBalance.toLocaleString()}</td>
                                    <td className="px-4 py-3 text-red-600 font-medium">{row.debitAmount.toLocaleString()}</td>
                                    <td className="px-4 py-3 text-green-600 font-medium">{row.creditAmount.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-bold">{row.closingBalance.toLocaleString()}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'AGING_RECEIVABLE') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">العميل</th>
                                <th className="px-4 py-3">الحالي</th>
                                <th className="px-4 py-3">30 يوم</th>
                                <th className="px-4 py-3">60 يوم</th>
                                <th className="px-4 py-3">90 يوم</th>
                                <th className="px-4 py-3">+90 يوم</th>
                                <th className="px-4 py-3 rounded-tl-lg">الإجمالي</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.entityName}</td>
                                    <td className="px-4 py-3">{row.currentAmount.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.days30.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.days60.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.days90.toLocaleString()}</td>
                                    <td className="px-4 py-3 text-red-500 font-medium">{row.days90Plus.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-bold">{row.totalAmount.toLocaleString()}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'BUDGET_VARIANCE') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">البند</th>
                                <th className="px-4 py-3">الموازنة</th>
                                <th className="px-4 py-3">الفعلي</th>
                                <th className="px-4 py-3">الانحراف</th>
                                <th className="px-4 py-3">نسبة الانحراف</th>
                                <th className="px-4 py-3 rounded-tl-lg">الحالة</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.itemName}</td>
                                    <td className="px-4 py-3">{row.budgetAmount.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.actualAmount.toLocaleString()}</td>
                                    <td className={`px-4 py-3 dir-ltr text-right font-medium ${row.varianceAmount < 0 ? 'text-red-500' : 'text-green-500'}`}>
                                        {row.varianceAmount.toLocaleString()}
                                    </td>
                                    <td className="px-4 py-3 dir-ltr text-right">{row.variancePercentage.toFixed(2)}%</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-1 rounded-full text-xs font-semibold ${row.status === 'Over Budget' ? 'bg-red-100 text-red-700' : 'bg-green-100 text-green-700'
                                            }`}>
                                            {row.status === 'Over Budget' ? 'تجاوز' : 'ضمن الموازنة'}
                                        </span>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'SALES_MONTHLY') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">الشهر</th>
                                <th className="px-4 py-3">عدد الفواتير</th>
                                <th className="px-4 py-3">عدد العملاء</th>
                                <th className="px-4 py-3">إجمالي المبيعات</th>
                                <th className="px-4 py-3">إجمالي الضريبة</th>
                                <th className="px-4 py-3 rounded-tl-lg">متوسط الفاتورة</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.monthName}</td>
                                    <td className="px-4 py-3">{row.numberOfInvoices}</td>
                                    <td className="px-4 py-3">{row.numberOfCustomers}</td>
                                    <td className="px-4 py-3 font-bold">{row.totalSales.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.totalTax.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.averageInvoiceValue.toLocaleString()}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'OPERATING_EXPENSES') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">فئة المصروف</th>
                                <th className="px-4 py-3">عدد الحسابات</th>
                                <th className="px-4 py-3">إجمالي المصروفات</th>
                                <th className="px-4 py-3 rounded-tl-lg">النسبة من الإجمالي</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.expenseCategory}</td>
                                    <td className="px-4 py-3">{row.numberOfAccounts}</td>
                                    <td className="px-4 py-3 font-bold text-red-600">{row.totalCategoryExpense.toLocaleString()}</td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center gap-2">
                                            <div className="flex-1 h-2 bg-gray-100 rounded-full overflow-hidden">
                                                <div className="h-full bg-red-500" style={{ width: `${row.percentageOfTotal}%` }}></div>
                                            </div>
                                            <span className="text-xs font-medium">{row.percentageOfTotal.toFixed(1)}%</span>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'KPI_REPORT') {
            const row = reportResult;
            return (
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                    <div className="bg-blue-50 p-6 rounded-2xl border border-blue-100">
                        <p className="text-blue-600 text-sm font-bold mb-1">الإيرادات</p>
                        <h4 className="text-2xl font-black text-blue-900">{row.revenue?.toLocaleString()}</h4>
                        <p className={`text-xs mt-2 ${row.revenueGrowth >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                            {row.revenueGrowth >= 0 ? '+' : ''}{row.revenueGrowth}% نمو
                        </p>
                    </div>
                    <div className="bg-red-50 p-6 rounded-2xl border border-red-100">
                        <p className="text-red-600 text-sm font-bold mb-1">المصاريف</p>
                        <h4 className="text-2xl font-black text-red-900">{row.expenses?.toLocaleString()}</h4>
                        <p className={`text-xs mt-2 ${row.expenseGrowth >= 0 ? 'text-red-600' : 'text-green-600'}`}>
                            {row.expenseGrowth >= 0 ? '+' : ''}{row.expenseGrowth}% زيادة
                        </p>
                    </div>
                    <div className="bg-green-50 p-6 rounded-2xl border border-green-100">
                        <p className="text-green-600 text-sm font-bold mb-1">صافي الربح</p>
                        <h4 className="text-2xl font-black text-green-900">{row.netProfit?.toLocaleString()}</h4>
                        <p className="text-xs text-green-700 mt-2">هامش الربح: {row.profitMargin}%</p>
                    </div>
                    <div className="bg-purple-50 p-6 rounded-2xl border border-purple-100">
                        <p className="text-purple-600 text-sm font-bold mb-1">الرصيد النقدي</p>
                        <h4 className="text-2xl font-black text-purple-900">{row.cashBalance?.toLocaleString()}</h4>
                        <p className="text-xs text-purple-700 mt-2">نسبة تغطية المصاريف: {row.cashCoverageRatio}%</p>
                    </div>
                    <div className="bg-orange-50 p-6 rounded-2xl border border-orange-100">
                        <p className="text-orange-600 text-sm font-bold mb-1">النشاط</p>
                        <h4 className="text-2xl font-black text-orange-900">{row.monthlyInvoices} فاتورة</h4>
                        <p className="text-xs text-orange-700 mt-2">{row.activeCustomers} عميل نشط</p>
                    </div>
                    <div className="bg-indigo-50 p-6 rounded-2xl border border-indigo-100 flex items-center justify-between">
                        <div>
                            <p className="text-indigo-600 text-sm font-bold mb-1">تقييم الأداء</p>
                            <h4 className="text-2xl font-black text-indigo-900">{row.performanceRating}</h4>
                        </div>
                        <div className="w-12 h-12 bg-white rounded-full flex items-center justify-center shadow-sm">
                            <PieChart size={24} className="text-indigo-600" />
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'REVENUE_BY_PROJECT') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">المشروع</th>
                                <th className="px-4 py-3">العميل</th>
                                <th className="px-4 py-3">قيمة العقد</th>
                                <th className="px-4 py-3">المفوتر</th>
                                <th className="px-4 py-3">المحصل</th>
                                <th className="px-4 py-3">نسبة التحصيل</th>
                                <th className="px-4 py-3 rounded-tl-lg">المرحلة</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">
                                        <div className="font-bold">{row.projectName}</div>
                                        <div className="text-xs text-gray-500">{row.projectCode}</div>
                                    </td>
                                    <td className="px-4 py-3">{row.customerName}</td>
                                    <td className="px-4 py-3 font-medium">{row.contractValue.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.totalBilled.toLocaleString()}</td>
                                    <td className="px-4 py-3 text-green-600 font-bold">{row.totalPaid.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.collectionPercentage}%</td>
                                    <td className="px-4 py-3">
                                        <span className="px-2 py-1 bg-blue-100 text-blue-700 rounded-lg text-xs font-bold">
                                            {row.projectStage}
                                        </span>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'SLOW_INVENTORY') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="bg-gray-50 text-gray-700 font-medium">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">الصنف</th>
                                <th className="px-4 py-3">المخزون الحالي</th>
                                <th className="px-4 py-3">قيمة المخزون</th>
                                <th className="px-4 py-3">آخر حركة</th>
                                <th className="px-4 py-3">أيام الركود</th>
                                <th className="px-4 py-3 rounded-tl-lg">الحالة</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                    <td className="px-4 py-3 font-medium text-gray-900">
                                        <div className="font-bold">{row.itemNameAR}</div>
                                        <div className="text-xs text-gray-500">{row.itemCode}</div>
                                    </td>
                                    <td className="px-4 py-3">{row.currentStock} {row.unitOfMeasure}</td>
                                    <td className="px-4 py-3 font-bold">{row.stockValue.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.lastMovementDate ? new Date(row.lastMovementDate).toLocaleDateString('ar-EG') : 'لا يوجد'}</td>
                                    <td className="px-4 py-3 text-orange-600 font-bold">{row.daysSinceLastMovement} يوم</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-1 rounded-lg text-xs font-bold ${row.inventoryStatus.includes('جداً') ? 'bg-red-100 text-red-700' : 'bg-orange-100 text-orange-700'}`}>
                                            {row.inventoryStatus}
                                        </span>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'GENERAL_LEDGER') {
            return (
                <div className="space-y-4">
                    <div className="bg-blue-50 p-4 rounded-xl border border-blue-100">
                        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm">
                            <div>
                                <p className="text-blue-600 font-medium mb-1">الحساب</p>
                                <p className="text-gray-900 font-bold">{reportResult.accountCode} - {reportResult.accountName}</p>
                            </div>
                            <div>
                                <p className="text-blue-600 font-medium mb-1">من تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodStart).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="text-blue-600 font-medium mb-1">إلى تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodEnd).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="text-blue-600 font-medium mb-1">الرصيد الافتتاحي</p>
                                <p className="text-gray-900 font-bold">{reportResult.openingBalance?.toLocaleString() || 0}</p>
                            </div>
                        </div>
                    </div>
                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="bg-gray-50 text-gray-700 font-medium">
                                <tr>
                                    <th className="px-4 py-3 rounded-tr-lg">التاريخ</th>
                                    <th className="px-4 py-3">رقم القيد</th>
                                    <th className="px-4 py-3">الوصف</th>
                                    <th className="px-4 py-3">المرجع</th>
                                    <th className="px-4 py-3 text-red-600">مدين</th>
                                    <th className="px-4 py-3 text-green-600">دائن</th>
                                    <th className="px-4 py-3 rounded-tl-lg">الرصيد</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                                {reportResult.entries?.map((entry: any, idx: number) => (
                                    <tr key={idx} className="hover:bg-blue-50/50 transition-colors">
                                        <td className="px-4 py-3">{new Date(entry.entryDate).toLocaleDateString('ar-EG')}</td>
                                        <td className="px-4 py-3 font-medium">{entry.journalNumber}</td>
                                        <td className="px-4 py-3">{entry.description}</td>
                                        <td className="px-4 py-3 text-gray-500">{entry.referenceNumber || '-'}</td>
                                        <td className="px-4 py-3 text-red-600 font-medium">{entry.debitAmount?.toLocaleString() || 0}</td>
                                        <td className="px-4 py-3 text-green-600 font-medium">{entry.creditAmount?.toLocaleString() || 0}</td>
                                        <td className="px-4 py-3 font-bold">{entry.runningBalance?.toLocaleString() || 0}</td>
                                    </tr>
                                ))}
                            </tbody>
                            <tfoot className="bg-gray-50 font-bold">
                                <tr>
                                    <td colSpan={4} className="px-4 py-3 text-right">الإجمالي</td>
                                    <td className="px-4 py-3 text-red-600">{reportResult.totalDebit?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 text-green-600">{reportResult.totalCredit?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3">{reportResult.closingBalance?.toLocaleString() || 0}</td>
                                </tr>
                            </tfoot>
                        </table>
                    </div>
                </div>
            );
        }

        return <div className="p-8 text-center text-gray-500">لا توجد بيانات للعرض</div>;
    };

    // Report Categories with icons and colors
    const categories = [
        {
            id: 'all',
            name: 'جميع التقارير',
            icon: <Layers className="w-6 h-6" />,
            color: 'from-blue-500 to-blue-600',
            bgColor: 'bg-blue-50',
            textColor: 'text-blue-700',
            borderColor: 'border-blue-200',
            count: reports?.length || 0
        },
        {
            id: 'financial',
            name: 'التقارير المالية',
            icon: <DollarSign className="w-6 h-6" />,
            color: 'from-green-500 to-green-600',
            bgColor: 'bg-green-50',
            textColor: 'text-green-700',
            borderColor: 'border-green-200',
            count: reports?.filter(r => r.reportCategory === 0).length || 0
        },
        {
            id: 'customers',
            name: 'تقارير العملاء',
            icon: <Users className="w-6 h-6" />,
            color: 'from-purple-500 to-purple-600',
            bgColor: 'bg-purple-50',
            textColor: 'text-purple-700',
            borderColor: 'border-purple-200',
            count: reports?.filter(r => r.reportCategory === 1).length || 0
        },
        {
            id: 'suppliers',
            name: 'تقارير الموردين',
            icon: <Building2 className="w-6 h-6" />,
            color: 'from-orange-500 to-orange-600',
            bgColor: 'bg-orange-50',
            textColor: 'text-orange-700',
            borderColor: 'border-orange-200',
            count: reports?.filter(r => r.reportCategory === 2).length || 0
        },
        {
            id: 'inventory',
            name: 'تقارير المخزون',
            icon: <BarChart3 className="w-6 h-6" />,
            color: 'from-indigo-500 to-indigo-600',
            bgColor: 'bg-indigo-50',
            textColor: 'text-indigo-700',
            borderColor: 'border-indigo-200',
            count: reports?.filter(r => r.reportCategory === 3).length || 0
        },
        {
            id: 'projects',
            name: 'تقارير المشاريع',
            icon: <Target className="w-6 h-6" />,
            color: 'from-pink-500 to-pink-600',
            bgColor: 'bg-pink-50',
            textColor: 'text-pink-700',
            borderColor: 'border-pink-200',
            count: reports?.filter(r => r.reportCategory === 4).length || 0
        },
        {
            id: 'hr',
            name: 'الموارد البشرية',
            icon: <Activity className="w-6 h-6" />,
            color: 'from-teal-500 to-teal-600',
            bgColor: 'bg-teal-50',
            textColor: 'text-teal-700',
            borderColor: 'border-teal-200',
            count: reports?.filter(r => r.reportCategory === 5).length || 0
        },
        {
            id: 'analysis',
            name: 'التحليلات المتقدمة',
            icon: <TrendingUp className="w-6 h-6" />,
            color: 'from-red-500 to-red-600',
            bgColor: 'bg-red-50',
            textColor: 'text-red-700',
            borderColor: 'border-red-200',
            count: reports?.filter(r => r.reportType === 1).length || 0
        }
    ];

    const filteredReports = activeCategory === 'all'
        ? reports
        : reports?.filter(r => {
            switch (activeCategory) {
                case 'financial': return r.reportCategory === 0;
                case 'customers': return r.reportCategory === 1;
                case 'suppliers': return r.reportCategory === 2;
                case 'inventory': return r.reportCategory === 3;
                case 'projects': return r.reportCategory === 4;
                case 'hr': return r.reportCategory === 5;
                case 'analysis': return r.reportType === 1;
                default: return true;
            }
        });

    return (
        <div className="min-h-screen bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50 p-6">
            {/* Hero Section */}
            <div className="relative overflow-hidden rounded-3xl bg-gradient-to-r from-blue-600 via-purple-600 to-indigo-600 p-8 mb-8 shadow-2xl">
                <div className="absolute inset-0 bg-black/10"></div>
                <div className="absolute -top-4 -right-4 w-32 h-32 bg-white/10 rounded-full blur-2xl"></div>
                <div className="absolute -bottom-4 -left-4 w-24 h-24 bg-white/10 rounded-full blur-2xl"></div>

                <div className="relative z-10 flex flex-col lg:flex-row items-center justify-between gap-6">
                    <div className="text-white text-center lg:text-right">
                        <div className="flex items-center justify-center lg:justify-start gap-4 mb-4">
                            <div className="p-4 bg-white/20 rounded-2xl backdrop-blur-sm shadow-lg">
                                <Sparkles className="w-10 h-10" />
                            </div>
                <div>
                                <h1 className="text-5xl font-black tracking-tight mb-2">التقارير المتقدمة</h1>
                                <p className="text-blue-100 text-xl font-medium">اكتشف رؤى عميقة في بياناتك المالية</p>
                </div>
                        </div>
                        <div className="flex flex-wrap items-center justify-center lg:justify-start gap-6 text-sm font-medium">
                            <div className="flex items-center gap-2 bg-white/10 px-4 py-2 rounded-full backdrop-blur-sm">
                                <Star className="w-4 h-4 text-yellow-300" />
                                <span>{reports?.length || 0}+ تقرير متاح</span>
                            </div>
                            <div className="flex items-center gap-2 bg-white/10 px-4 py-2 rounded-full backdrop-blur-sm">
                                <Award className="w-4 h-4 text-green-300" />
                                <span>تحليلات متقدمة</span>
                            </div>
                            <div className="flex items-center gap-2 bg-white/10 px-4 py-2 rounded-full backdrop-blur-sm">
                                <Rocket className="w-4 h-4 text-purple-300" />
                                <span>تقارير فورية</span>
                            </div>
                            <div className="flex items-center gap-2 bg-white/10 px-4 py-2 rounded-full backdrop-blur-sm">
                                <Crown className="w-4 h-4 text-gold-300" />
                                <span>تصميم عصري</span>
                            </div>
                        </div>
                    </div>

                    <div className="flex flex-col sm:flex-row gap-4 w-full lg:w-auto">
                    {/* Company Selector */}
                        <div className="relative">
                    <select
                                className="w-full lg:w-64 bg-white/10 backdrop-blur-sm border border-white/20 rounded-xl px-4 py-3 text-white font-medium focus:ring-2 focus:ring-white/30 focus:border-white/40 outline-none appearance-none shadow-lg"
                        value={selectedCompanyId}
                        onChange={(e) => setSelectedCompanyId(Number(e.target.value))}
                    >
                        {companies?.map(c => (
                                    <option key={c.id} value={c.id} className="bg-gray-900 text-white">{c.companyName}</option>
                        ))}
                    </select>
                            <div className="absolute left-3 top-1/2 transform -translate-y-1/2 text-white/70 pointer-events-none">
                                <Building2 size={16} />
                            </div>
                        </div>

                        <div className="flex gap-3">
                            <button className="flex items-center gap-2 bg-white/10 backdrop-blur-sm border border-white/20 rounded-xl px-6 py-3 text-white font-semibold hover:bg-white/20 transition-all duration-300 shadow-lg">
                                <Printer size={18} />
                                طباعة
                            </button>
                            <button className="flex items-center gap-2 bg-gradient-to-r from-white to-gray-100 text-gray-900 rounded-xl px-6 py-3 font-bold hover:from-gray-100 hover:to-white transition-all duration-300 shadow-lg">
                        <Download size={18} />
                                تصدير PDF
                    </button>
                        </div>
                    </div>
                </div>
            </div>

            {/* Categories Section */}
            <div className="mb-8">
                <div className="flex items-center justify-between mb-6">
                    <h2 className="text-2xl font-bold text-gray-900">فئات التقارير</h2>
                    <div className="flex items-center gap-2 text-sm text-gray-500">
                        <Gem className="w-4 h-4" />
                        <span>اختر الفئة المناسبة لاحتياجاتك</span>
                    </div>
                </div>

                <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-4">
                    {categories.map((category) => (
                        <button
                            key={category.id}
                            onClick={() => setActiveCategory(category.id)}
                            className={`relative group p-4 rounded-2xl border-2 transition-all duration-300 transform hover:scale-105 hover:shadow-xl ${
                                activeCategory === category.id
                                    ? `bg-gradient-to-br ${category.color} text-white border-transparent shadow-lg`
                                    : `bg-white ${category.bgColor} ${category.textColor} ${category.borderColor} border hover:bg-white`
                            }`}
                        >
                            {/* Background glow effect for active category */}
                            {activeCategory === category.id && (
                                <div className="absolute inset-0 bg-gradient-to-br from-white/20 to-transparent rounded-2xl"></div>
                            )}

                            <div className="relative z-10 flex flex-col items-center gap-3">
                                <div className={`p-3 rounded-xl transition-all duration-300 ${
                                    activeCategory === category.id
                                        ? 'bg-white/20 text-white'
                                        : `${category.bgColor} ${category.textColor} group-hover:scale-110`
                                }`}>
                                    {category.icon}
                                </div>

                                <div className="text-center">
                                    <p className={`font-bold text-xs leading-tight mb-1 ${
                                        activeCategory === category.id ? 'text-white' : ''
                                    }`}>
                                        {category.name}
                                    </p>
                                    <div className={`inline-flex items-center justify-center w-6 h-6 rounded-full text-xs font-bold ${
                                        activeCategory === category.id
                                            ? 'bg-white/20 text-white'
                                            : `${category.bgColor} ${category.textColor}`
                                    }`}>
                                        {category.count}
                                    </div>
                                </div>
                            </div>

                            {/* Active indicator */}
                            {activeCategory === category.id && (
                                <div className="absolute -top-1 -right-1 w-4 h-4 bg-white rounded-full flex items-center justify-center">
                                    <div className="w-2 h-2 bg-gradient-to-br from-green-400 to-green-500 rounded-full animate-pulse"></div>
                                </div>
                            )}
                    </button>
                    ))}
                </div>
            </div>

            <div className="grid grid-cols-12 gap-6">
                {/* Sidebar - Report List */}
                <div className="col-span-12 lg:col-span-4 xl:col-span-3 space-y-6">
                    <GlassCard className="p-6">
                        <div className="flex items-center gap-3 mb-6">
                            <div className="p-2 bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl">
                                <Layers className="w-5 h-5 text-white" />
                            </div>
                            <div>
                                <h3 className="font-bold text-gray-900 text-lg">التقارير المتاحة</h3>
                                <p className="text-sm text-gray-500">{filteredReports?.length || 0} تقرير</p>
                            </div>
                        </div>

                            {reportsLoading ? (
                            <div className="flex items-center justify-center py-12">
                                <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
                                <span className="ml-3 text-gray-600">جاري التحميل...</span>
                            </div>
                        ) : (
                            <div className="space-y-2 max-h-96 overflow-y-auto scrollbar-thin scrollbar-thumb-gray-300 scrollbar-track-gray-100">
                                {filteredReports?.map((report: ReportDefinition) => {
                                    // Get category info for styling
                                    const category = categories.find(cat => {
                                        switch (cat.id) {
                                            case 'financial': return report.reportCategory === 0;
                                            case 'customers': return report.reportCategory === 1;
                                            case 'suppliers': return report.reportCategory === 2;
                                            case 'inventory': return report.reportCategory === 3;
                                            case 'projects': return report.reportCategory === 4;
                                            case 'hr': return report.reportCategory === 5;
                                            case 'analysis': return report.reportType === 1;
                                            default: return false;
                                        }
                                    }) || categories[0];

                                    return (
                                    <button
                                        key={report.reportCode}
                                        onClick={() => {
                                            setSelectedReportCode(report.reportCode);
                                                setReportResult(null);
                                                setSelectedAccountId(null);
                                            }}
                                            className={`group relative w-full p-4 rounded-2xl border-2 transition-all duration-300 transform hover:scale-[1.02] overflow-hidden ${
                                                selectedReportCode === report.reportCode
                                                    ? `bg-gradient-to-r ${category.color} text-white border-transparent shadow-lg`
                                                    : `bg-white border-gray-100 hover:border-blue-200 hover:shadow-md`
                                            }`}
                                        >
                                            {/* Background pattern for selected */}
                                            {selectedReportCode === report.reportCode && (
                                                <div className="absolute inset-0 opacity-10">
                                                    <div className="absolute top-0 right-0 w-20 h-20 bg-white rounded-full -translate-y-6 translate-x-6"></div>
                                                    <div className="absolute bottom-0 left-0 w-16 h-16 bg-white rounded-full translate-y-4 -translate-x-4"></div>
                                                </div>
                                            )}

                                            <div className="relative z-10 flex items-center gap-3">
                                                <div className={`p-2 rounded-xl transition-all duration-300 ${
                                                    selectedReportCode === report.reportCode
                                                        ? 'bg-white/20 text-white scale-110'
                                                        : `${category.bgColor} ${category.textColor} group-hover:scale-110`
                                                }`}>
                                                    {selectedReportCode === report.reportCode ? (
                                                        <Sparkles className="w-4 h-4" />
                                                    ) : (
                                                        <FileText className="w-4 h-4" />
                                                    )}
                                                </div>

                                                <div className="flex-1 text-right">
                                                    <p className={`font-semibold text-sm leading-tight ${
                                                        selectedReportCode === report.reportCode ? 'text-white' : 'text-gray-900'
                                                    }`}>
                                        {report.reportNameAR}
                                                    </p>
                                                    {report.reportNameEN && (
                                                        <p className={`text-xs mt-1 ${
                                                            selectedReportCode === report.reportCode
                                                                ? 'text-blue-100'
                                                                : 'text-gray-500'
                                                        }`}>
                                                            {report.reportNameEN}
                                                        </p>
                            )}
                        </div>
                    </div>

                                            {/* Active indicator */}
                                            {selectedReportCode === report.reportCode && (
                                                <div className="absolute -top-2 -left-2 w-6 h-6 bg-gradient-to-br from-green-400 to-green-500 rounded-full flex items-center justify-center shadow-lg">
                                                    <div className="w-3 h-3 bg-white rounded-full animate-pulse"></div>
                                                </div>
                                            )}
                                        </button>
                                    );
                                })}
                            </div>
                        )}
                    </GlassCard>

                    {/* Parameters Section */}
                    {selectedReportCode && (
                        <GlassCard className="animate-slide-up">
                            <div className="flex items-center gap-3 mb-6">
                                <div className="p-2 bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl">
                                    <Filter className="w-5 h-5 text-white" />
                                </div>
                                <div>
                                    <h3 className="font-bold text-gray-900 text-lg">خيارات التقرير</h3>
                                    <p className="text-sm text-gray-500">تخصيص معلمات التقرير</p>
                                </div>
                            </div>

                            <div className="grid gap-6">
                                {selectedReportCode === 'SALES_MONTHLY' ? (
                                    <>
                                        <div className="space-y-2">
                                            <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                <Calculator className="w-4 h-4 text-blue-500" />
                                                السنة
                                            </label>
                                            <input
                                                type="number"
                                                value={reportYear}
                                                onChange={(e) => setReportYear(parseInt(e.target.value))}
                                                className="w-full bg-gradient-to-r from-gray-50 to-white border-2 border-gray-200 rounded-xl px-4 py-3 text-sm font-medium focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all hover:border-gray-300"
                                                placeholder="أدخل السنة"
                                            />
                                        </div>
                                        <div className="space-y-2">
                                            <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                <Calendar className="w-4 h-4 text-purple-500" />
                                                الشهر (اختياري)
                                            </label>
                                            <select
                                                value={reportMonth || ''}
                                                onChange={(e) => setReportMonth(e.target.value ? parseInt(e.target.value) : null)}
                                                className="w-full bg-gradient-to-r from-gray-50 to-white border-2 border-gray-200 rounded-xl px-4 py-3 text-sm font-medium focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all hover:border-gray-300 appearance-none"
                                            >
                                                <option value="">كل الأشهر</option>
                                                {Array.from({ length: 12 }, (_, i) => (
                                                    <option key={i + 1} value={i + 1} className="bg-white">
                                                        {new Date(2000, i).toLocaleString('ar-EG', { month: 'long' })}
                                                    </option>
                                                ))}
                                            </select>
                                        </div>
                                    </>
                                ) : selectedReportCode === 'SLOW_INVENTORY' ? (
                                    <div className="space-y-2">
                                        <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                            <AlertTriangle className="w-4 h-4 text-orange-500" />
                                            عدد أيام الركود
                                        </label>
                                        <input
                                            type="number"
                                            value={daysThreshold}
                                            onChange={(e) => setDaysThreshold(parseInt(e.target.value))}
                                            className="w-full bg-gradient-to-r from-gray-50 to-white border-2 border-gray-200 rounded-xl px-4 py-3 text-sm font-medium focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all hover:border-gray-300"
                                            placeholder="أدخل عدد الأيام"
                                            min="1"
                                        />
                                        <p className="text-xs text-gray-500">الحد الأدنى لفترة عدم الحركة للمخزون</p>
                                    </div>
                                ) : selectedReportCode === 'GENERAL_LEDGER' ? (
                                    <div className="space-y-2">
                                        <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                            <FileText className="w-4 h-4 text-green-500" />
                                            الحساب <span className="text-red-500 text-lg">*</span>
                                        </label>
                                            <select
                                                value={selectedAccountId || ''}
                                                onChange={(e) => setSelectedAccountId(e.target.value ? parseInt(e.target.value) : null)}
                                            className="w-full bg-gradient-to-r from-gray-50 to-white border-2 border-gray-200 rounded-xl px-4 py-3 text-sm font-medium focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all hover:border-gray-300 appearance-none"
                                                required
                                            >
                                            <option value="" className="bg-white">اختر الحساب</option>
                                                {accounts?.map(account => (
                                                <option key={account.id} value={account.id} className="bg-white">
                                                        {account.accountCode} - {account.accountNameAR || account.accountNameEN}
                                                    </option>
                                                ))}
                                            </select>
                                        <div>
                                            <label className="text-xs font-medium text-gray-500 block mb-1">من تاريخ</label>
                                            <input
                                                type="date"
                                                value={startDate}
                                                onChange={(e) => setStartDate(e.target.value)}
                                                className="w-full bg-gray-50 border border-gray-200 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all"
                                            />
                                        </div>
                                        <div>
                                            <label className="text-xs font-medium text-gray-500 block mb-1">إلى تاريخ</label>
                                            <input
                                                type="date"
                                                value={endDate}
                                                onChange={(e) => setEndDate(e.target.value)}
                                                className="w-full bg-gray-50 border border-gray-200 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all"
                                            />
                                        </div>
                                    </>
                                ) : (
                                    <>
                                        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                                            <div className="space-y-2">
                                                <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                    <Calendar className="w-4 h-4 text-green-500" />
                                                    من تاريخ
                                                </label>
                                            <input
                                                type="date"
                                                value={startDate}
                                                onChange={(e) => setStartDate(e.target.value)}
                                                    className="w-full bg-gradient-to-r from-gray-50 to-white border-2 border-gray-200 rounded-xl px-4 py-3 text-sm font-medium focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all hover:border-gray-300"
                                            />
                                        </div>
                                            <div className="space-y-2">
                                                <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                    <Calendar className="w-4 h-4 text-red-500" />
                                                    إلى تاريخ
                                                </label>
                                            <input
                                                type="date"
                                                value={endDate}
                                                onChange={(e) => setEndDate(e.target.value)}
                                                    className="w-full bg-gradient-to-r from-gray-50 to-white border-2 border-gray-200 rounded-xl px-4 py-3 text-sm font-medium focus:ring-2 focus:ring-blue-100 focus:border-blue-400 outline-none transition-all hover:border-gray-300"
                                            />
                                            </div>
                                        </div>
                                    </>
                                )}

                                {/* Run Report Button */}
                                <div className="pt-4 border-t border-gray-100">
                                <button
                                    onClick={handleRunReport}
                                    disabled={executeMutation.isPending}
                                        className="w-full relative overflow-hidden bg-gradient-to-r from-blue-600 via-purple-600 to-indigo-600 text-white py-4 px-6 rounded-2xl font-bold text-lg hover:shadow-2xl hover:shadow-blue-200/50 transition-all duration-300 disabled:opacity-70 disabled:cursor-not-allowed group"
                                    >
                                        <div className="absolute inset-0 bg-gradient-to-r from-white/0 via-white/10 to-white/0 translate-x-[-100%] group-hover:translate-x-[100%] transition-transform duration-700"></div>
                                        <div className="relative z-10 flex justify-center items-center gap-3">
                                            {executeMutation.isPending ? (
                                                <>
                                                    <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                                                    <span>جاري إعداد التقرير...</span>
                                                </>
                                            ) : (
                                                <>
                                                    <Rocket className="w-5 h-5 group-hover:animate-bounce" />
                                                    <span>تشغيل التقرير</span>
                                                    <Sparkles className="w-5 h-5 group-hover:animate-pulse" />
                                                </>
                                            )}
                                        </div>
                                </button>

                                    {executeMutation.isPending && (
                                        <div className="mt-4 bg-gradient-to-r from-blue-50 to-purple-50 border border-blue-200 rounded-xl p-4">
                                            <div className="flex items-center gap-3">
                                                <div className="animate-pulse w-2 h-2 bg-blue-500 rounded-full"></div>
                                                <div className="animate-pulse w-2 h-2 bg-purple-500 rounded-full animation-delay-200"></div>
                                                <div className="animate-pulse w-2 h-2 bg-indigo-500 rounded-full animation-delay-400"></div>
                                                <span className="text-sm text-gray-600 font-medium">جاري تحليل البيانات...</span>
                                            </div>
                                        </div>
                                    )}
                                </div>
                            </div>
                        </div>
                    )}
                </div>

                {/* Main Content - Report View */}
                <div className="col-span-12 lg:col-span-9">
                    {selectedReportCode ? (
                        <GlassCard className="min-h-[700px] flex flex-col animate-fade-in">
                            {/* Report Header */}
                            <div className="relative p-8 border-b border-gray-100/50 overflow-hidden">
                                <div className="absolute top-0 right-0 w-32 h-32 bg-gradient-to-bl from-blue-100/30 to-purple-100/30 rounded-full blur-2xl"></div>
                                <div className="absolute bottom-0 left-0 w-24 h-24 bg-gradient-to-tr from-green-100/30 to-blue-100/30 rounded-full blur-2xl"></div>

                                <div className="relative z-10 flex items-center justify-between">
                                    <div className="flex items-center gap-4">
                                        <div className="p-3 bg-gradient-to-br from-blue-500 to-purple-600 rounded-2xl shadow-lg">
                                            <BarChart3 className="w-8 h-8 text-white" />
                                        </div>
                                <div>
                                            <h2 className="text-3xl font-black text-gray-900 leading-tight">
                                        {reports?.find(r => r.reportCode === selectedReportCode)?.reportNameAR}
                                    </h2>
                                            <div className="flex items-center gap-4 mt-2">
                                                <div className="flex items-center gap-2 text-sm text-gray-500">
                                                    <Calendar className="w-4 h-4" />
                                                    <span>{new Date().toLocaleDateString('ar-EG')}</span>
                                </div>
                                                <div className="flex items-center gap-2 text-sm text-gray-500">
                                                    <Building2 className="w-4 h-4" />
                                                    <span>الشركة: {companies?.find(c => c.id === selectedCompanyId)?.companyName}</span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div className="flex gap-3">
                                        <button className="flex items-center gap-2 bg-gradient-to-r from-gray-100 to-gray-200 text-gray-700 px-4 py-2 rounded-xl font-medium hover:from-gray-200 hover:to-gray-300 transition-all duration-300 shadow-sm">
                                            <Printer className="w-4 h-4" />
                                            طباعة
                                        </button>
                                        <button className="flex items-center gap-2 bg-gradient-to-r from-blue-500 to-blue-600 text-white px-4 py-2 rounded-xl font-medium hover:from-blue-600 hover:to-blue-700 transition-all duration-300 shadow-lg shadow-blue-200">
                                            <Download className="w-4 h-4" />
                                            تصدير
                                        </button>
                                    </div>
                                </div>
                            </div>

                            {/* Content */}
                            <div className="p-8 flex-1 relative">
                                {executeMutation.isPending ? (
                                    <div className="h-full flex items-center justify-center flex-col gap-6">
                                        <div className="relative">
                                            <div className="w-16 h-16 border-4 border-blue-200 rounded-full animate-spin border-t-blue-600"></div>
                                            <div className="absolute inset-0 w-16 h-16 border-4 border-purple-200 rounded-full animate-spin border-t-purple-600 animation-delay-300"></div>
                                            <div className="absolute inset-0 w-16 h-16 border-4 border-indigo-200 rounded-full animate-spin border-t-indigo-600 animation-delay-600"></div>
                                        </div>
                                        <div className="text-center">
                                            <p className="text-xl font-bold text-gray-700 mb-2">جاري إعداد التقرير</p>
                                            <p className="text-gray-500">يرجى الانتظار حتى انتهاء معالجة البيانات...</p>
                                        </div>
                                    </div>
                                ) : reportResult ? (
                                    <div className="animate-fade-in">
                                        {renderResult()}
                                    </div>
                                ) : (
                                    <div className="h-full flex items-center justify-center flex-col gap-8 text-gray-400">
                                        <div className="relative">
                                            <div className="p-8 bg-gradient-to-br from-gray-100 to-gray-200 rounded-3xl">
                                                <BarChart3 size={80} strokeWidth={0.5} />
                                            </div>
                                            <div className="absolute -top-2 -right-2 p-2 bg-gradient-to-br from-blue-500 to-purple-600 rounded-full">
                                                <Sparkles className="w-4 h-4 text-white" />
                                            </div>
                                        </div>
                                        <div className="text-center max-w-md">
                                            <h3 className="text-2xl font-bold text-gray-600 mb-3">ابدأ رحلة التحليل</h3>
                                            <p className="text-gray-500 leading-relaxed">
                                                اضغط على "تشغيل التقرير" لبدء رحلة اكتشاف البيانات واستخراج الرؤى القيمة من أرقامك المالية
                                            </p>
                                        </div>
                                    </div>
                                )}
                            </div>
                        </div>
                    ) : (
                        <GlassCard className="h-[700px] flex items-center justify-center">
                            <div className="text-center max-w-lg">
                                <div className="relative mb-8">
                                    <div className="p-8 bg-gradient-to-br from-blue-100 via-purple-100 to-indigo-100 rounded-3xl shadow-2xl">
                                        <Layers size={80} className="text-blue-600" />
                            </div>
                                    <div className="absolute -top-4 -right-4 p-3 bg-gradient-to-br from-yellow-400 to-orange-500 rounded-full shadow-lg animate-bounce">
                                        <Star className="w-6 h-6 text-white" />
                            </div>
                                    <div className="absolute -bottom-4 -left-4 p-3 bg-gradient-to-br from-green-400 to-teal-500 rounded-full shadow-lg animate-pulse">
                                        <Gem className="w-6 h-6 text-white" />
                        </div>
                                </div>

                                <h3 className="text-3xl font-black text-gray-800 mb-4">ابدأ رحلتك التحليلية</h3>
                                <p className="text-gray-600 text-lg leading-relaxed mb-6">
                                    اكتشف عالم البيانات المالية من خلال مجموعة شاملة من التقارير المتقدمة
                                </p>

                                <div className="grid grid-cols-3 gap-4 mb-8">
                                    <div className="text-center p-4 bg-gradient-to-br from-blue-50 to-blue-100 rounded-2xl border border-blue-200">
                                        <div className="text-2xl font-black text-blue-600 mb-1">40+</div>
                                        <div className="text-sm text-blue-700 font-medium">تقرير</div>
                                    </div>
                                    <div className="text-center p-4 bg-gradient-to-br from-purple-50 to-purple-100 rounded-2xl border border-purple-200">
                                        <div className="text-2xl font-black text-purple-600 mb-1">8</div>
                                        <div className="text-sm text-purple-700 font-medium">فئات</div>
                                    </div>
                                    <div className="text-center p-4 bg-gradient-to-br from-green-50 to-green-100 rounded-2xl border border-green-200">
                                        <div className="text-2xl font-black text-green-600 mb-1">∞</div>
                                        <div className="text-sm text-green-700 font-medium">رؤى</div>
                                    </div>
                                </div>

                                <div className="bg-gradient-to-r from-blue-50 to-purple-50 border border-blue-200 rounded-2xl p-6">
                                    <p className="text-gray-700 font-medium flex items-center gap-2">
                                        <ArrowDownRight className="w-5 h-5 text-blue-500" />
                                        اختر تقريراً من القائمة الجانبية لبدء الاستكشاف
                                    </p>
                                </div>
                            </div>
                        </GlassCard>
                    )}
                </div>
            </div>
        </div>
    );
};

export default Reports;

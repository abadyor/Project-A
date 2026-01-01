import { useState } from 'react';
import { useQuery, useMutation } from '@tanstack/react-query';
import reportService, { type ReportDefinition, type ExecuteReportRequest } from '../services/reportService';
import companyService from '../services/companyService';
import inventoryService from '../services/inventoryService';
import { accountService } from '../services/masterDataService';
import { testApiConnection } from '../utils/test-api';
import {
    FileText, Filter, Download, PieChart, Layers, Printer,
    TrendingUp, BarChart3, Activity, DollarSign, Users,
    Building2, Calculator, Target, AlertTriangle,
    Star, Award, Crown, Sparkles, Rocket, Gem,
    Calendar, ArrowDownRight
} from 'lucide-react';
/* eslint-disable @typescript-eslint/no-unused-vars */
/* eslint-disable @typescript-eslint/no-explicit-any */
/* eslint-disable @typescript-eslint/no-unused-vars */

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
    const [selectedItemId, setSelectedItemId] = useState<number | null>(null);

    // Comparative Balance Sheet Dates
    const [compareDate1, setCompareDate1] = useState<string>(new Date().toISOString().split('T')[0]);
    const [compareDate2, setCompareDate2] = useState<string>(new Date(new Date().setFullYear(new Date().getFullYear() - 1)).toISOString().split('T')[0]);
    // Comparative Income Statement Dates
    const [compStartDate1] = useState<string>(new Date(new Date().getFullYear(), 0, 1).toISOString().split('T')[0]);
    const [compEndDate1] = useState<string>(new Date().toISOString().split('T')[0]);
    const [compStartDate2] = useState<string>(new Date(new Date().getFullYear() - 1, 0, 1).toISOString().split('T')[0]);
    const [compEndDate2] = useState<string>(new Date(new Date().getFullYear() - 1, 11, 31).toISOString().split('T')[0]);
    // Consolidation
    const [selectedConsolidationRunId] = useState<number | null>(null);
    const [selectedCustomerId, setSelectedCustomerId] = useState<number | null>(null);
    const [selectedSupplierId, setSelectedSupplierId] = useState<number | null>(null);

    // Fetch Available Reports
    const { data: reports, isLoading: reportsLoading } = useQuery<ReportDefinition[]>({
        queryKey: ['available-reports'],
        queryFn: reportService.getAvailableReports
    });

    // Fetch Companies for selection
    const { data: companies } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll
    });

    // Fetch Customers for customer statement
    const { data: customers } = useQuery({
        queryKey: ['customers'],
        queryFn: () => import('../services/customerService').then(m => m.default.getAll()),
        enabled: selectedReportCode === 'CUSTOMER_STATEMENT'
    });

    // Fetch Suppliers for supplier statement
    const { data: suppliers } = useQuery({
        queryKey: ['suppliers'],
        queryFn: () => import('../services/supplierService').then(m => m.default.getAll()),
        enabled: selectedReportCode === 'SUPPLIER_STATEMENT'
    });

    // Fetch Accounts for General Ledger report
    const { data: accounts } = useQuery({
        queryKey: ['accounts'],
        queryFn: accountService.getAll,
        enabled: selectedReportCode === 'GENERAL_LEDGER'
    });

    const { data: items } = useQuery({
        queryKey: ['items'],
        queryFn: inventoryService.getAll,
        enabled: selectedReportCode === 'INVENTORY_MOVEMENT'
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
            } else if (selectedReportCode === 'INVENTORY_MOVEMENT') {
                if (!selectedItemId) {
                    alert('يرجى اختيار صنف لعرض حركة المخزون');
                    return;
                }
                params.itemId = selectedItemId.toString();
                params.startDate = startDate;
                params.endDate = endDate;
            } else if (selectedReportCode === 'COMPARATIVE_INCOME_STATEMENT') {
                params.currentStartDate = compStartDate1;
                params.currentEndDate = compEndDate1;
                params.previousStartDate = compStartDate2;
                params.previousEndDate = compEndDate2;
            } else if (selectedReportCode === 'COMPARATIVE_BALANCE_SHEET') {
                params.currentDate = compareDate1;
                params.previousDate = compareDate2;
            } else if (selectedReportCode === 'LIQUIDITY_ANALYSIS' || selectedReportCode === 'SOLVENCY_ANALYSIS' || selectedReportCode === 'BALANCE_SHEET' || selectedReportCode === 'AGING_RECEIVABLE' || selectedReportCode === 'INVENTORY_VALUATION' || selectedReportCode === 'FIXED_ASSETS_REGISTER') {
                params.asOfDate = endDate; // Use endDate as asOfDate for convenience
                params.startDate = startDate;
                params.endDate = endDate;
            } else if (selectedReportCode?.startsWith('CONSOLIDATED_')) {
                if (selectedConsolidationRunId) {
                    params.consolidationRunId = selectedConsolidationRunId.toString();
                }
            } else if (selectedReportCode === 'CUSTOMER_STATEMENT') {
                if (!selectedCustomerId) { alert('اختر عميل'); return; }
                params.customerId = selectedCustomerId.toString();
                params.startDate = startDate;
                params.endDate = endDate;
            } else if (selectedReportCode === 'SUPPLIER_STATEMENT') {
                if (!selectedSupplierId) { alert('اختر مورد'); return; }
                params.supplierId = selectedSupplierId.toString();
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

        if (selectedReportCode === 'SALES_MONTHLY') {
            return (
                <div className="space-y-6">
                    <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                        <div className="grid grid-cols-2 gap-4 text-center">
                            <div>
                                <p className="text-sm font-medium text-blue-600">السنة</p>
                                <p className="font-bold">{reportResult.year}</p>
                            </div>
                            <div>
                                <p className="text-sm font-medium text-gray-500">الشهر</p>
                                <p className="font-bold">{reportResult.month ? new Date(2000, reportResult.month - 1).toLocaleString('ar-EG', { month: 'long' }) : 'كل الأشهر'}</p>
                            </div>
                        </div>
                    </div>

                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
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
                                    <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                        <td className="px-4 py-3 font-medium text-gray-900">{row.monthName}</td>
                                        <td className="px-4 py-3">{row.numberOfInvoices}</td>
                                        <td className="px-4 py-3">{row.numberOfCustomers}</td>
                                        <td className="px-4 py-3 font-bold">{row.totalSales?.toLocaleString()}</td>
                                        <td className="px-4 py-3">{row.totalTax?.toLocaleString()}</td>
                                        <td className="px-4 py-3">{row.averageInvoiceValue?.toLocaleString()}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'SLOW_INVENTORY') {
            return (
                <div className="space-y-6">
                    <div className="p-4 border border-orange-100 bg-orange-50 rounded-xl">
                        <div className="text-center">
                            <p className="text-sm font-medium text-orange-600">عدد أيام الركود</p>
                            <p className="text-2xl font-bold text-orange-900">{reportResult.daysThreshold} يوم</p>
                        </div>
                    </div>

                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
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
                                    <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                        <td className="px-4 py-3 font-medium text-gray-900">
                                            <div className="font-bold">{row.itemNameAR}</div>
                                            <div className="text-xs text-gray-500">{row.itemCode}</div>
                                        </td>
                                        <td className="px-4 py-3">{row.currentStock} {row.unitOfMeasure}</td>
                                        <td className="px-4 py-3 font-bold">{row.stockValue?.toLocaleString()}</td>
                                        <td className="px-4 py-3">{row.lastMovementDate ? new Date(row.lastMovementDate).toLocaleDateString('ar-EG') : 'لا يوجد'}</td>
                                        <td className="px-4 py-3 font-bold text-orange-600">{row.daysSinceLastMovement} يوم</td>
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
                </div>
            );
        }

        if (selectedReportCode === 'GENERAL_LEDGER') {
            return (
                <div className="space-y-4">
                    <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                        <div className="grid grid-cols-2 gap-4 text-sm md:grid-cols-4">
                            <div>
                                <p className="mb-1 font-medium text-blue-600">الحساب</p>
                                <p className="font-bold text-gray-900">{reportResult.accountCode} - {reportResult.accountName}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">من تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodStart).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">إلى تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodEnd).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">الرصيد الافتتاحي</p>
                                <p className="font-bold text-gray-900">{reportResult.openingBalance?.toLocaleString() || 0}</p>
                            </div>
                        </div>
                    </div>
                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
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
                                    <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                        <td className="px-4 py-3">{new Date(entry.entryDate).toLocaleDateString('ar-EG')}</td>
                                        <td className="px-4 py-3 font-medium">{entry.journalNumber}</td>
                                        <td className="px-4 py-3">{entry.description}</td>
                                        <td className="px-4 py-3 text-gray-500">{entry.referenceNumber || '-'}</td>
                                        <td className="px-4 py-3 font-medium text-red-600">{entry.debitAmount?.toLocaleString() || 0}</td>
                                        <td className="px-4 py-3 font-medium text-green-600">{entry.creditAmount?.toLocaleString() || 0}</td>
                                        <td className="px-4 py-3 font-bold">{entry.runningBalance?.toLocaleString() || 0}</td>
                                    </tr>
                                ))}
                            </tbody>
                            <tfoot className="font-bold bg-gray-50">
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

        if (selectedReportCode === 'INVENTORY_MOVEMENT') {
            return (
                <div className="space-y-4">
                    <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                        <div className="grid grid-cols-2 gap-4 text-sm md:grid-cols-4">
                            <div>
                                <p className="mb-1 font-medium text-blue-600">الصنف</p>
                                <p className="font-bold text-gray-900">{reportResult.itemCode} - {reportResult.itemName}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">من تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodStart).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">إلى تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodEnd).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">الرصيد الافتتاحي</p>
                                <p className="font-bold text-gray-900">{reportResult.openingBalance?.toLocaleString() || 0}</p>
                            </div>
                        </div>
                    </div>
                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
                                <tr>
                                    <th className="px-4 py-3 rounded-tr-lg">التاريخ</th>
                                    <th className="px-4 py-3">رقم المرجع</th>
                                    <th className="px-4 py-3">نوع الحركة</th>
                                    <th className="px-4 py-3 text-green-600">كمية واردة</th>
                                    <th className="px-4 py-3 text-red-600">كمية صادرة</th>
                                    <th className="px-4 py-3">الرصيد</th>
                                    <th className="px-4 py-3 rounded-tl-lg">الموقع</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                                {reportResult.map((row: any, idx: number) => (
                                    <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                        <td className="px-4 py-3">{new Date(row.transactionDate).toLocaleDateString('ar-EG')}</td>
                                        <td className="px-4 py-3 font-medium">{row.referenceNumber}</td>
                                        <td className="px-4 py-3">{row.movementType}</td>
                                        <td className="px-4 py-3 font-bold text-green-600">{row.quantityIn > 0 ? `+${row.quantityIn}` : '-'}</td>
                                        <td className="px-4 py-3 font-bold text-red-600">{row.quantityOut > 0 ? `-${row.quantityOut}` : '-'}</td>
                                        <td className="px-4 py-3 font-black">{row.runningBalance}</td>
                                        <td className="px-4 py-3 text-gray-500">{row.locationName || row.locationCode}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'COMPARATIVE_BALANCE_SHEET') {
            return (
                <div className="space-y-6">
                    <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                        <div className="grid grid-cols-2 gap-4 text-center">
                            <div>
                                <p className="text-sm font-medium text-blue-600">الفترة الحالية</p>
                                <p className="font-bold">{new Date(reportResult.currentDate).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="text-sm font-medium text-gray-500">الفترة السابقة</p>
                                <p className="font-bold">{new Date(reportResult.previousDate).toLocaleDateString('ar-EG')}</p>
                            </div>
                        </div>
                    </div>

                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
                                <tr>
                                    <th className="px-4 py-3 rounded-tr-lg">الحساب</th>
                                    <th className="px-4 py-3">المبلغ الحالي</th>
                                    <th className="px-4 py-3">المبلغ السابق</th>
                                    <th className="px-4 py-3">التغير</th>
                                    <th className="px-4 py-3 rounded-tl-lg">نسبة التغير</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                                {reportResult.items?.map((item: any, idx: number) => (
                                    <tr key={idx} className={`${item.isHeader ? 'bg-gray-50 font-bold' : ''}`}>
                                        <td className="px-4 py-3">{item.accountName}</td>
                                        <td className="px-4 py-3 font-medium">{item.currentAmount?.toLocaleString()}</td>
                                        <td className="px-4 py-3 text-gray-500">{item.previousAmount?.toLocaleString()}</td>
                                        <td className={`px-4 py-3 dir-ltr text-right ${item.variance >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                            {item.variance?.toLocaleString()}
                                        </td>
                                        <td className={`px-4 py-3 dir-ltr text-right ${item.variancePercentage >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                            {item.variancePercentage?.toFixed(2)}%
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'BALANCE_SHEET') {
            return (
                <div className="space-y-8">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                        <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">إجمالي الأصول</p>
                            <p className="text-2xl font-bold text-blue-900">{reportResult.totalAssets?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-red-100 bg-red-50 rounded-xl">
                            <p className="text-sm font-medium text-red-600">إجمالي الالتزامات</p>
                            <p className="text-2xl font-bold text-red-900">{reportResult.totalLiabilities?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">إجمالي حقوق الملكية</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.totalEquity?.toLocaleString()}</p>
                        </div>
                    </div>

                    <div className="grid grid-cols-1 gap-8 lg:grid-cols-2">
                        <div className="space-y-4">
                            <h4 className="flex items-center gap-2 text-lg font-bold text-gray-900">
                                <span className="w-2 h-2 bg-blue-500 rounded-full"></span>
                                الأصول
                            </h4>
                            <table className="w-full text-sm text-right">
                                <tbody className="divide-y divide-gray-100">
                                    {reportResult.assets?.map((item: any, idx: number) => (
                                        <tr key={idx} className={`${item.isTotal ? 'bg-gray-50 font-bold' : ''}`}>
                                            <td className="px-4 py-2">{item.accountName}</td>
                                            <td className="px-4 py-2 text-left">{item.amount?.toLocaleString()}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>

                        <div className="space-y-8">
                            <div className="space-y-4">
                                <h4 className="flex items-center gap-2 text-lg font-bold text-gray-900">
                                    <span className="w-2 h-2 bg-red-500 rounded-full"></span>
                                    الالتزامات
                                </h4>
                                <table className="w-full text-sm text-right">
                                    <tbody className="divide-y divide-gray-100">
                                        {reportResult.liabilities?.map((item: any, idx: number) => (
                                            <tr key={idx} className={`${item.isTotal ? 'bg-gray-50 font-bold' : ''}`}>
                                                <td className="px-4 py-2">{item.accountName}</td>
                                                <td className="px-4 py-2 text-left">{item.amount?.toLocaleString()}</td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>

                            <div className="space-y-4">
                                <h4 className="flex items-center gap-2 text-lg font-bold text-gray-900">
                                    <span className="w-2 h-2 bg-green-500 rounded-full"></span>
                                    حقوق الملكية
                                </h4>
                                <table className="w-full text-sm text-right">
                                    <tbody className="divide-y divide-gray-100">
                                        {reportResult.equity?.map((item: any, idx: number) => (
                                            <tr key={idx} className={`${item.isTotal ? 'bg-gray-50 font-bold' : ''}`}>
                                                <td className="px-4 py-2">{item.accountName}</td>
                                                <td className="px-4 py-2 text-left">{item.amount?.toLocaleString()}</td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'COMPARATIVE_INCOME_STATEMENT') {
            return (
                <div className="space-y-6">
                    <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                        <div className="grid grid-cols-2 gap-4 text-center">
                            <div>
                                <p className="text-sm font-medium text-blue-600">الفترة الحالية</p>
                                <p className="font-bold">{new Date(reportResult.currentStartDate).toLocaleDateString('ar-EG')} - {new Date(reportResult.currentEndDate).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="text-sm font-medium text-gray-500">الفترة السابقة</p>
                                <p className="font-bold">{new Date(reportResult.previousStartDate).toLocaleDateString('ar-EG')} - {new Date(reportResult.previousEndDate).toLocaleDateString('ar-EG')}</p>
                            </div>
                        </div>
                    </div>

                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
                                <tr>
                                    <th className="px-4 py-3 rounded-tr-lg">الحساب</th>
                                    <th className="px-4 py-3">المبلغ الحالي</th>
                                    <th className="px-4 py-3">المبلغ السابق</th>
                                    <th className="px-4 py-3">التغير</th>
                                    <th className="px-4 py-3 rounded-tl-lg">نسبة التغير</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                                {reportResult.items?.map((item: any, idx: number) => (
                                    <tr key={idx} className={`${item.isHeader ? 'bg-gray-50 font-bold' : ''}`}>
                                        <td className="px-4 py-3">{item.accountName}</td>
                                        <td className="px-4 py-3 font-medium">{item.currentAmount?.toLocaleString()}</td>
                                        <td className="px-4 py-3 text-gray-500">{item.previousAmount?.toLocaleString()}</td>
                                        <td className={`px-4 py-3 dir-ltr text-right ${item.variance >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                            {item.variance?.toLocaleString()}
                                        </td>
                                        <td className={`px-4 py-3 dir-ltr text-right ${item.variancePercentage >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                            {item.variancePercentage?.toFixed(2)}%
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'INCOME_STATEMENT') {
            return (
                <div className="space-y-8">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-4">
                        <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">إجمالي الإيرادات</p>
                            <p className="text-2xl font-bold text-blue-900">{reportResult.totalRevenue?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-red-100 bg-red-50 rounded-xl">
                            <p className="text-sm font-medium text-red-600">إجمالي المصروفات</p>
                            <p className="text-2xl font-bold text-red-900">{reportResult.totalExpenses?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">مجمل الربح</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.grossProfit?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-indigo-100 bg-indigo-50 rounded-xl">
                            <p className="text-sm font-medium text-indigo-600">صافي الدخل</p>
                            <p className="text-2xl font-bold text-indigo-900">{reportResult.netIncome?.toLocaleString()}</p>
                        </div>
                    </div>

                    <div className="space-y-6">
                        <div className="space-y-4">
                            <h4 className="pr-4 text-lg font-bold text-gray-900 border-r-4 border-blue-500">الإيرادات</h4>
                            <table className="w-full text-sm text-right">
                                <tbody className="divide-y divide-gray-100">
                                    {reportResult.revenues?.map((item: any, idx: number) => (
                                        <tr key={idx} className={`${item.isTotal ? 'bg-gray-50 font-bold' : ''}`}>
                                            <td className="px-4 py-2">{item.accountName}</td>
                                            <td className="px-4 py-2 text-left">{item.amount?.toLocaleString()}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>

                        <div className="space-y-4">
                            <h4 className="pr-4 text-lg font-bold text-gray-900 border-r-4 border-red-500">المصروفات</h4>
                            <table className="w-full text-sm text-right">
                                <tbody className="divide-y divide-gray-100">
                                    {reportResult.expenses?.map((item: any, idx: number) => (
                                        <tr key={idx} className={`${item.isTotal ? 'bg-gray-50 font-bold' : ''}`}>
                                            <td className="px-4 py-2">{item.accountName}</td>
                                            <td className="px-4 py-2 text-left">{item.amount?.toLocaleString()}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'CASH_FLOW') {
            return (
                <div className="space-y-8">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                        <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">الأنشطة التشغيلية</p>
                            <p className={`text-2xl font-bold ${reportResult.operatingActivities >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                {reportResult.operatingActivities?.toLocaleString()}
                            </p>
                        </div>
                        <div className="p-4 border border-indigo-100 bg-indigo-50 rounded-xl">
                            <p className="text-sm font-medium text-indigo-600">الأنشطة الاستثمارية</p>
                            <p className={`text-2xl font-bold ${reportResult.investingActivities >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                {reportResult.investingActivities?.toLocaleString()}
                            </p>
                        </div>
                        <div className="p-4 border border-purple-100 bg-purple-50 rounded-xl">
                            <p className="text-sm font-medium text-purple-600">الأنشطة التمويلية</p>
                            <p className={`text-2xl font-bold ${reportResult.financingActivities >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                                {reportResult.financingActivities?.toLocaleString()}
                            </p>
                        </div>
                    </div>

                    <div className="p-6 border border-gray-100 bg-gray-50 rounded-2xl">
                        <div className="flex items-center justify-between mb-2">
                            <span className="text-gray-600">صافي التدفق النقدي</span>
                            <span className="text-xl font-black text-gray-900">{reportResult.netCashFlow?.toLocaleString()}</span>
                        </div>
                        <div className="flex items-center justify-between">
                            <span className="text-gray-600">رصيد النقدية النهائي</span>
                            <span className="text-xl font-black text-blue-600">{reportResult.closingCashBalance?.toLocaleString()}</span>
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'TAX_REPORT') {
            return (
                <div className="space-y-6">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                        <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">المبلغ الخاضع للضريبة</p>
                            <p className="text-2xl font-bold text-blue-900">{reportResult.totalTaxableAmount?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-red-100 bg-red-50 rounded-xl">
                            <p className="text-sm font-medium text-red-600">إجمالي الضريبة</p>
                            <p className="text-2xl font-bold text-red-900">{reportResult.totalTaxAmount?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">المبلغ المدفوع</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.totalPaidAmount?.toLocaleString()}</p>
                        </div>
                    </div>

                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
                                <tr>
                                    <th className="px-4 py-3">رقم الفاتورة</th>
                                    <th className="px-4 py-3">التاريخ</th>
                                    <th className="px-4 py-3">الطرف الآخر</th>
                                    <th className="px-4 py-3">المبلغ الخاضع</th>
                                    <th className="px-4 py-3">الضريبة</th>
                                    <th className="px-4 py-3">النوع</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                                {reportResult.items?.map((item: any, idx: number) => (
                                    <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                        <td className="px-4 py-3">{item.invoiceNumber}</td>
                                        <td className="px-4 py-3">{new Date(item.invoiceDate).toLocaleDateString('ar-EG')}</td>
                                        <td className="px-4 py-3">{item.entityName}</td>
                                        <td className="px-4 py-3">{item.taxableAmount?.toLocaleString()}</td>
                                        <td className="px-4 py-3 font-bold text-red-600">{item.taxAmount?.toLocaleString()}</td>
                                        <td className="px-4 py-3">{item.taxType}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'TRIAL_BALANCE') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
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
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.accountCode}</td>
                                    <td className="px-4 py-3">{row.accountName}</td>
                                    <td className="px-4 py-3">{row.openingBalance?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-medium text-red-600">{row.debit?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-medium text-green-600">{row.credit?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-bold">{row.closingBalance?.toLocaleString() || 0}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'LIQUIDITY_ANALYSIS') {
            return (
                <div className="space-y-8">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-4">
                        <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">نسبة التداول (Current Ratio)</p>
                            <p className="text-2xl font-bold text-blue-900">{reportResult.currentRatio?.toFixed(2)}</p>
                        </div>
                        <div className="p-4 border border-indigo-100 bg-indigo-50 rounded-xl">
                            <p className="text-sm font-medium text-indigo-600">نسبة السيولة السريعة (Quick Ratio)</p>
                            <p className="text-2xl font-bold text-indigo-900">{reportResult.quickRatio?.toFixed(2)}</p>
                        </div>
                        <div className="p-4 border border-purple-100 bg-purple-50 rounded-xl">
                            <p className="text-sm font-medium text-purple-600">نسبة النقدية (Cash Ratio)</p>
                            <p className="text-2xl font-bold text-purple-900">{reportResult.cashRatio?.toFixed(2)}</p>
                        </div>
                        <div className="p-4 border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">رأس المال العامل</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.workingCapital?.toLocaleString()}</p>
                        </div>
                    </div>

                    <div className="p-6 border border-gray-100 bg-gray-50 rounded-2xl">
                        <h4 className="mb-4 text-lg font-bold">تفاصيل السيولة</h4>
                        <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">الأصول المتداولة</span>
                                <span className="font-bold">{reportResult.currentAssets?.toLocaleString()}</span>
                            </div>
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">الالتزامات المتداولة</span>
                                <span className="font-bold">{reportResult.currentLiabilities?.toLocaleString()}</span>
                            </div>
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">الأصول السريعة</span>
                                <span className="font-bold">{reportResult.quickAssets?.toLocaleString()}</span>
                            </div>
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">النقدية وما يعادلها</span>
                                <span className="font-bold">{reportResult.cashAndEquivalents?.toLocaleString()}</span>
                            </div>
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'SOLVENCY_ANALYSIS') {
            return (
                <div className="space-y-8">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                        <div className="p-4 border border-orange-100 bg-orange-50 rounded-xl">
                            <p className="text-sm font-medium text-orange-600">نسبة الدين إلى الملكية (Debt-to-Equity)</p>
                            <p className="text-2xl font-bold text-orange-900">{reportResult.debtToEquityRatio?.toFixed(2)}</p>
                        </div>
                        <div className="p-4 border border-red-100 bg-red-50 rounded-xl">
                            <p className="text-sm font-medium text-red-600">نسبة الدين إلى الأصول</p>
                            <p className="text-2xl font-bold text-red-900">{reportResult.debtToAssetsRatio?.toFixed(2)}</p>
                        </div>
                        <div className="p-4 border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">نسبة الملكية</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.equityRatio?.toFixed(2)}</p>
                        </div>
                    </div>

                    <div className="p-6 border border-gray-100 bg-gray-50 rounded-2xl">
                        <h4 className="mb-4 text-lg font-bold">الملاءة المالية</h4>
                        <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">إجمالي الأصول</span>
                                <span className="font-bold">{reportResult.totalAssets?.toLocaleString()}</span>
                            </div>
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">إجمالي الالتزامات</span>
                                <span className="font-bold">{reportResult.totalLiabilities?.toLocaleString()}</span>
                            </div>
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">إجمالي حقوق الملكية</span>
                                <span className="font-bold">{reportResult.totalEquity?.toLocaleString()}</span>
                            </div>
                            <div className="flex justify-between p-2 border-b">
                                <span className="text-gray-600">الديون طويلة الأجل</span>
                                <span className="font-bold">{reportResult.longTermDebt?.toLocaleString()}</span>
                            </div>
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'AGING_RECEIVABLE') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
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
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.entityNameAR || row.entityNameEN}</td>
                                    <td className="px-4 py-3">{row.period_0_30?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3">{row.period_31_60?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3">{row.period_61_90?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3">{row.period_Over_90?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-medium text-red-500">{row.totalOutstanding?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-bold">{row.totalOutstanding?.toLocaleString() || 0}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'SALES_BY_CUSTOMER') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">اسم العميل</th>
                                <th className="px-4 py-3 text-center">عدد الفواتير</th>
                                <th className="px-4 py-3">إجمالي المبيعات</th>
                                <th className="px-4 py-3">إجمالي المحصل</th>
                                <th className="px-4 py-3 rounded-tl-lg">الرصيد المستحق</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.customerName}</td>
                                    <td className="px-4 py-3 text-center">{row.invoiceCount}</td>
                                    <td className="px-4 py-3 font-bold">{row.totalSales?.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-medium text-green-600">{row.totalPaid?.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-bold text-red-600">{row.balance?.toLocaleString()}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'PURCHASE_BY_SUPPLIER') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">اسم المورد</th>
                                <th className="px-4 py-3 text-center">عدد الفواتير</th>
                                <th className="px-4 py-3">إجمالي المشتريات</th>
                                <th className="px-4 py-3">إجمالي المدفوع</th>
                                <th className="px-4 py-3 rounded-tl-lg">الرصيد المستحق</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.supplierName}</td>
                                    <td className="px-4 py-3 text-center">{row.invoiceCount}</td>
                                    <td className="px-4 py-3 font-bold">{row.totalPurchases?.toLocaleString() || row.totalAmount?.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-medium text-red-600">{row.totalPaid?.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-bold text-red-600">{row.balance?.toLocaleString()}</td>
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
                        <thead className="font-medium text-gray-700 bg-gray-50">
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
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.itemName}</td>
                                    <td className="px-4 py-3">{row.budgetAmount.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.actualAmount.toLocaleString()}</td>
                                    <td className={`px-4 py-3 dir-ltr text-right font-medium ${row.varianceAmount < 0 ? 'text-red-500' : 'text-green-500'}`}>
                                        {row.varianceAmount.toLocaleString()}
                                    </td>
                                    <td className="px-4 py-3 text-right dir-ltr">{row.variancePercentage.toFixed(2)}%</td>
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
                        <thead className="font-medium text-gray-700 bg-gray-50">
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
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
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
                        <thead className="font-medium text-gray-700 bg-gray-50">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">فئة المصروف</th>
                                <th className="px-4 py-3">عدد الحسابات</th>
                                <th className="px-4 py-3">إجمالي المصروفات</th>
                                <th className="px-4 py-3 rounded-tl-lg">النسبة من الإجمالي</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{row.expenseCategory}</td>
                                    <td className="px-4 py-3">{row.numberOfAccounts}</td>
                                    <td className="px-4 py-3 font-bold text-red-600">{row.totalCategoryExpense.toLocaleString()}</td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center gap-2">
                                            <div className="flex-1 h-2 overflow-hidden bg-gray-100 rounded-full">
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
                <div className="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3">
                    <div className="p-6 border border-blue-100 bg-blue-50 rounded-2xl">
                        <p className="mb-1 text-sm font-bold text-blue-600">الإيرادات</p>
                        <h4 className="text-2xl font-black text-blue-900">{row.revenue?.toLocaleString()}</h4>
                        <p className={`text-xs mt-2 ${row.revenueGrowth >= 0 ? 'text-green-600' : 'text-red-600'}`}>
                            {row.revenueGrowth >= 0 ? '+' : ''}{row.revenueGrowth}% نمو
                        </p>
                    </div>
                    <div className="p-6 border border-red-100 bg-red-50 rounded-2xl">
                        <p className="mb-1 text-sm font-bold text-red-600">المصاريف</p>
                        <h4 className="text-2xl font-black text-red-900">{row.expenses?.toLocaleString()}</h4>
                        <p className={`text-xs mt-2 ${row.expenseGrowth >= 0 ? 'text-red-600' : 'text-green-600'}`}>
                            {row.expenseGrowth >= 0 ? '+' : ''}{row.expenseGrowth}% زيادة
                        </p>
                    </div>
                    <div className="p-6 border border-green-100 bg-green-50 rounded-2xl">
                        <p className="mb-1 text-sm font-bold text-green-600">صافي الربح</p>
                        <h4 className="text-2xl font-black text-green-900">{row.netProfit?.toLocaleString()}</h4>
                        <p className="mt-2 text-xs text-green-700">هامش الربح: {row.profitMargin}%</p>
                    </div>
                    <div className="p-6 border border-purple-100 bg-purple-50 rounded-2xl">
                        <p className="mb-1 text-sm font-bold text-purple-600">الرصيد النقدي</p>
                        <h4 className="text-2xl font-black text-purple-900">{row.cashBalance?.toLocaleString()}</h4>
                        <p className="mt-2 text-xs text-purple-700">نسبة تغطية المصاريف: {row.cashCoverageRatio}%</p>
                    </div>
                    <div className="p-6 border border-orange-100 bg-orange-50 rounded-2xl">
                        <p className="mb-1 text-sm font-bold text-orange-600">النشاط</p>
                        <h4 className="text-2xl font-black text-orange-900">{row.monthlyInvoices} فاتورة</h4>
                        <p className="mt-2 text-xs text-orange-700">{row.activeCustomers} عميل نشط</p>
                    </div>
                    <div className="flex items-center justify-between p-6 border border-indigo-100 bg-indigo-50 rounded-2xl">
                        <div>
                            <p className="mb-1 text-sm font-bold text-indigo-600">تقييم الأداء</p>
                            <h4 className="text-2xl font-black text-indigo-900">{row.performanceRating}</h4>
                        </div>
                        <div className="flex items-center justify-center w-12 h-12 bg-white rounded-full shadow-sm">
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
                        <thead className="font-medium text-gray-700 bg-gray-50">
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
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">
                                        <div className="font-bold">{row.projectName}</div>
                                        <div className="text-xs text-gray-500">{row.projectCode}</div>
                                    </td>
                                    <td className="px-4 py-3">{row.customerName}</td>
                                    <td className="px-4 py-3 font-medium">{row.contractValue.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.totalBilled.toLocaleString()}</td>
                                    <td className="px-4 py-3 font-bold text-green-600">{row.totalPaid.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.collectionPercentage}%</td>
                                    <td className="px-4 py-3">
                                        <span className="px-2 py-1 text-xs font-bold text-blue-700 bg-blue-100 rounded-lg">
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

        if (selectedReportCode === 'INVENTORY_MOVEMENT') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">التاريخ</th>
                                <th className="px-4 py-3">رقم المرجع</th>
                                <th className="px-4 py-3">نوع الحركة</th>
                                <th className="px-4 py-3 text-green-600">كمية واردة</th>
                                <th className="px-4 py-3 text-red-600">كمية صادرة</th>
                                <th className="px-4 py-3">الرصيد</th>
                                <th className="px-4 py-3 rounded-tl-lg">الموقع</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3">{new Date(row.transactionDate).toLocaleDateString('ar-EG')}</td>
                                    <td className="px-4 py-3 font-medium">{row.referenceNumber}</td>
                                    <td className="px-4 py-3">{row.movementType}</td>
                                    <td className="px-4 py-3 font-bold text-green-600">{row.quantityIn > 0 ? `+${row.quantityIn}` : '-'}</td>
                                    <td className="px-4 py-3 font-bold text-red-600">{row.quantityOut > 0 ? `-${row.quantityOut}` : '-'}</td>
                                    <td className="px-4 py-3 font-black">{row.runningBalance}</td>
                                    <td className="px-4 py-3 text-gray-500">{row.locationName || row.locationCode}</td>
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
                        <thead className="font-medium text-gray-700 bg-gray-50">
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
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">
                                        <div className="font-bold">{row.itemNameAR}</div>
                                        <div className="text-xs text-gray-500">{row.itemCode}</div>
                                    </td>
                                    <td className="px-4 py-3">{row.currentStock} {row.unitOfMeasure}</td>
                                    <td className="px-4 py-3 font-bold">{row.stockValue.toLocaleString()}</td>
                                    <td className="px-4 py-3">{row.lastMovementDate ? new Date(row.lastMovementDate).toLocaleDateString('ar-EG') : 'لا يوجد'}</td>
                                    <td className="px-4 py-3 font-bold text-orange-600">{row.daysSinceLastMovement} يوم</td>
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
                    <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                        <div className="grid grid-cols-2 gap-4 text-sm md:grid-cols-4">
                            <div>
                                <p className="mb-1 font-medium text-blue-600">الحساب</p>
                                <p className="font-bold text-gray-900">{reportResult.accountCode} - {reportResult.accountName}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">من تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodStart).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">إلى تاريخ</p>
                                <p className="text-gray-900">{new Date(reportResult.periodEnd).toLocaleDateString('ar-EG')}</p>
                            </div>
                            <div>
                                <p className="mb-1 font-medium text-blue-600">الرصيد الافتتاحي</p>
                                <p className="font-bold text-gray-900">{reportResult.openingBalance?.toLocaleString() || 0}</p>
                            </div>
                        </div>
                    </div>
                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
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
                                    <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                        <td className="px-4 py-3">{new Date(entry.entryDate).toLocaleDateString('ar-EG')}</td>
                                        <td className="px-4 py-3 font-medium">{entry.journalNumber}</td>
                                        <td className="px-4 py-3">{entry.description}</td>
                                        <td className="px-4 py-3 text-gray-500">{entry.referenceNumber || '-'}</td>
                                        <td className="px-4 py-3 font-medium text-red-600">{entry.debitAmount?.toLocaleString() || 0}</td>
                                        <td className="px-4 py-3 font-medium text-green-600">{entry.creditAmount?.toLocaleString() || 0}</td>
                                        <td className="px-4 py-3 font-bold">{entry.runningBalance?.toLocaleString() || 0}</td>
                                    </tr>
                                ))}
                            </tbody>
                            <tfoot className="font-bold bg-gray-50">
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

        if (selectedReportCode === 'FIXED_ASSETS_REGISTER') {
            return (
                <div className="space-y-6">
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                        <div className="p-4 border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">إجمالي التكلفة</p>
                            <p className="text-2xl font-bold text-blue-900">{reportResult.totalCost?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-red-100 bg-red-50 rounded-xl">
                            <p className="text-sm font-medium text-red-600">إجمالي الإهلاك المتراكم</p>
                            <p className="text-2xl font-bold text-red-900">{reportResult.totalAccumulatedDepreciation?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">إجمالي القيمة الدفترية</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.totalBookValue?.toLocaleString()}</p>
                        </div>
                    </div>

                    <div className="overflow-x-auto">
                        <table className="w-full text-sm text-right">
                            <thead className="font-medium text-gray-700 bg-gray-50">
                                <tr>
                                    <th className="px-4 py-3 rounded-tr-lg">الأصل</th>
                                    <th className="px-4 py-3">تاريخ الشراء</th>
                                    <th className="px-4 py-3">التكلفة</th>
                                    <th className="px-4 py-3">الإهلاك</th>
                                    <th className="px-4 py-3 rounded-tl-lg">القيمة الدفترية</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                                {reportResult.assets?.map((asset: any, idx: number) => (
                                    <tr key={idx}>
                                        <td className="px-4 py-3 font-medium">{asset.assetNameAR || asset.assetNameEN}</td>
                                        <td className="px-4 py-3">{new Date(asset.purchaseDate).toLocaleDateString('ar-EG')}</td>
                                        <td className="px-4 py-3">{asset.purchasePrice?.toLocaleString()}</td>
                                        <td className="px-4 py-3 text-red-500">{asset.accumulatedDepreciation?.toLocaleString()}</td>
                                        <td className="px-4 py-3 font-bold">{asset.bookValue?.toLocaleString()}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'CONSOLIDATED_BALANCE_SHEET') {
            // Reuse Balance Sheet format
            return (
                <div className="space-y-6">
                    <div className="p-4 text-center border border-purple-100 bg-purple-50 rounded-xl">
                        <h4 className="font-bold text-purple-900">تقرير ميزانية مجمعة</h4>
                    </div>
                    {/* Render standard balance sheet layout but with consolidated data if needed */}
                    <div className="grid grid-cols-1 gap-6 md:grid-cols-3">
                        <div className="p-4 text-center border border-blue-100 bg-blue-50 rounded-xl">
                            <p className="text-sm font-medium text-blue-600">إجمالي الأصول المجمعة</p>
                            <p className="text-2xl font-bold text-blue-900">{reportResult.totalAssets?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 text-center border border-red-100 bg-red-50 rounded-xl">
                            <p className="text-sm font-medium text-red-600">إجمالي الالتزامات المجمعة</p>
                            <p className="text-2xl font-bold text-red-900">{reportResult.totalLiabilities?.toLocaleString()}</p>
                        </div>
                        <div className="p-4 text-center border border-green-100 bg-green-50 rounded-xl">
                            <p className="text-sm font-medium text-green-600">إجمالي حقوق الملكية المجمعة</p>
                            <p className="text-2xl font-bold text-green-900">{reportResult.totalEquity?.toLocaleString()}</p>
                        </div>
                    </div>
                </div>
            );
        }

        if (selectedReportCode === 'CUSTOMER_STATEMENT') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">التاريخ</th>
                                <th className="px-4 py-3">الوصف</th>
                                <th className="px-4 py-3">المرجع</th>
                                <th className="px-4 py-3 text-green-600">مدين</th>
                                <th className="px-4 py-3 text-red-600">دائن</th>
                                <th className="px-4 py-3 rounded-tl-lg">الرصيد</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{new Date(row.transactionDate).toLocaleDateString('ar-EG')}</td>
                                    <td className="px-4 py-3">{row.description}</td>
                                    <td className="px-4 py-3 text-gray-500">{row.referenceNumber || '-'}</td>
                                    <td className="px-4 py-3 font-medium text-green-600">{row.debitAmount?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-medium text-red-600">{row.creditAmount?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-bold">{row.balance?.toLocaleString() || 0}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'SUPPLIER_STATEMENT') {
            return (
                <div className="overflow-x-auto">
                    <table className="w-full text-sm text-right">
                        <thead className="font-medium text-gray-700 bg-gray-50">
                            <tr>
                                <th className="px-4 py-3 rounded-tr-lg">التاريخ</th>
                                <th className="px-4 py-3">الوصف</th>
                                <th className="px-4 py-3">المرجع</th>
                                <th className="px-4 py-3 text-green-600">مدين</th>
                                <th className="px-4 py-3 text-red-600">دائن</th>
                                <th className="px-4 py-3 rounded-tl-lg">الرصيد</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {reportResult.map((row: any, idx: number) => (
                                <tr key={idx} className="transition-colors hover:bg-blue-50/50">
                                    <td className="px-4 py-3 font-medium text-gray-900">{new Date(row.transactionDate).toLocaleDateString('ar-EG')}</td>
                                    <td className="px-4 py-3">{row.description}</td>
                                    <td className="px-4 py-3 text-gray-500">{row.referenceNumber || '-'}</td>
                                    <td className="px-4 py-3 font-medium text-green-600">{row.debitAmount?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-medium text-red-600">{row.creditAmount?.toLocaleString() || 0}</td>
                                    <td className="px-4 py-3 font-bold">{row.balance?.toLocaleString() || 0}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );
        }

        if (selectedReportCode === 'JOURNAL_ENTRIES_REPORT') {
            return (
                <div className="space-y-6">
                    {reportResult.entries?.map((entry: any, idx: number) => (
                        <div key={idx} className="overflow-hidden transition-shadow border border-gray-100 shadow-sm rounded-2xl hover:shadow-md">
                            <div className="flex items-center justify-between p-4 bg-gray-50">
                                <div>
                                    <span className="ml-4 font-bold text-blue-600">{entry.journalNumber}</span>
                                    <span className="text-sm text-gray-500">{new Date(entry.journalDate).toLocaleDateString('ar-EG')}</span>
                                </div>
                                <div className="text-sm font-medium text-gray-600">
                                    {entry.description}
                                </div>
                            </div>
                            <table className="w-full text-sm text-right">
                                <thead className="text-xs tracking-wider text-gray-500 uppercase bg-white">
                                    <tr>
                                        <th className="px-4 py-2">الحساب</th>
                                        <th className="px-4 py-2">مدين</th>
                                        <th className="px-4 py-2">دائن</th>
                                    </tr>
                                </thead>
                                <tbody className="divide-y divide-gray-50">
                                    {entry.details?.map((detail: any, dIdx: number) => (
                                        <tr key={dIdx}>
                                            <td className="px-4 py-2">{detail.accountName}</td>
                                            <td className="px-4 py-2 text-red-600">{detail.debitAmount > 0 ? detail.debitAmount.toLocaleString() : '-'}</td>
                                            <td className="px-4 py-2 text-green-600">{detail.creditAmount > 0 ? detail.creditAmount.toLocaleString() : '-'}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    ))}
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
            count: (reports as ReportDefinition[])?.length || 0
        },
        {
            id: 'financial',
            name: 'التقارير المالية',
            icon: <DollarSign className="w-6 h-6" />,
            color: 'from-green-500 to-green-600',
            bgColor: 'bg-green-50',
            textColor: 'text-green-700',
            borderColor: 'border-green-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportCategory === 0).length || 0
        },
        {
            id: 'customers',
            name: 'تقارير العملاء',
            icon: <Users className="w-6 h-6" />,
            color: 'from-purple-500 to-purple-600',
            bgColor: 'bg-purple-50',
            textColor: 'text-purple-700',
            borderColor: 'border-purple-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportCategory === 1).length || 0
        },
        {
            id: 'suppliers',
            name: 'تقارير الموردين',
            icon: <Building2 className="w-6 h-6" />,
            color: 'from-orange-500 to-orange-600',
            bgColor: 'bg-orange-50',
            textColor: 'text-orange-700',
            borderColor: 'border-orange-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportCategory === 2).length || 0
        },
        {
            id: 'inventory',
            name: 'تقارير المخزون',
            icon: <BarChart3 className="w-6 h-6" />,
            color: 'from-indigo-500 to-indigo-600',
            bgColor: 'bg-indigo-50',
            textColor: 'text-indigo-700',
            borderColor: 'border-indigo-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportCategory === 3).length || 0
        },
        {
            id: 'projects',
            name: 'تقارير المشاريع',
            icon: <Target className="w-6 h-6" />,
            color: 'from-pink-500 to-pink-600',
            bgColor: 'bg-pink-50',
            textColor: 'text-pink-700',
            borderColor: 'border-pink-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportCategory === 4).length || 0
        },
        {
            id: 'hr',
            name: 'الموارد البشرية',
            icon: <Activity className="w-6 h-6" />,
            color: 'from-teal-500 to-teal-600',
            bgColor: 'bg-teal-50',
            textColor: 'text-teal-700',
            borderColor: 'border-teal-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportCategory === 5).length || 0
        },
        {
            id: 'analysis',
            name: 'التحليلات المتقدمة',
            icon: <TrendingUp className="w-6 h-6" />,
            color: 'from-red-500 to-red-600',
            bgColor: 'bg-red-50',
            textColor: 'text-red-700',
            borderColor: 'border-red-200',
            count: (reports as ReportDefinition[])?.filter(r => r.reportType === 1).length || 0
        }
    ];

    const filteredReports = activeCategory === 'all'
        ? reports
        : (reports as ReportDefinition[])?.filter(r => {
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
        <div className="min-h-screen p-6 bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-50">
            {/* Hero Section */}
            <div className="relative p-8 mb-8 overflow-hidden shadow-2xl rounded-3xl bg-gradient-to-r from-blue-600 via-purple-600 to-indigo-600">
                <div className="absolute inset-0 bg-black/10"></div>
                <div className="absolute w-32 h-32 rounded-full -top-4 -right-4 bg-white/10 blur-2xl"></div>
                <div className="absolute w-24 h-24 rounded-full -bottom-4 -left-4 bg-white/10 blur-2xl"></div>

                <div className="relative z-10 flex flex-col items-center justify-between gap-6 lg:flex-row">
                    <div className="text-center text-white lg:text-right">
                        <div className="flex items-center justify-center gap-4 mb-4 lg:justify-start">
                            <div className="p-4 shadow-lg bg-white/20 rounded-2xl backdrop-blur-sm">
                                <Sparkles className="w-10 h-10" />
                            </div>
                            <div>
                                <h1 className="mb-2 text-5xl font-black tracking-tight">التقارير المتقدمة</h1>
                                <p className="text-xl font-medium text-blue-100">اكتشف رؤى عميقة في بياناتك المالية</p>
                            </div>
                        </div>
                        <div className="flex flex-wrap items-center justify-center gap-6 text-sm font-medium lg:justify-start">
                            <div className="flex items-center gap-2 px-4 py-2 rounded-full bg-white/10 backdrop-blur-sm">
                                <Star className="w-4 h-4 text-yellow-300" />
                                <span>{reports?.length || 0}+ تقرير متاح</span>
                            </div>
                            <div className="flex items-center gap-2 px-4 py-2 rounded-full bg-white/10 backdrop-blur-sm">
                                <Award className="w-4 h-4 text-green-300" />
                                <span>تحليلات متقدمة</span>
                            </div>
                            <div className="flex items-center gap-2 px-4 py-2 rounded-full bg-white/10 backdrop-blur-sm">
                                <Rocket className="w-4 h-4 text-purple-300" />
                                <span>تقارير فورية</span>
                            </div>
                            <div className="flex items-center gap-2 px-4 py-2 rounded-full bg-white/10 backdrop-blur-sm">
                                <Crown className="w-4 h-4 text-gold-300" />
                                <span>تصميم عصري</span>
                            </div>
                        </div>
                    </div>

                    <div className="flex flex-col w-full gap-4 sm:flex-row lg:w-auto">
                        {/* Company Selector */}
                        <div className="relative">
                            <select
                                className="w-full px-4 py-3 font-medium text-white border shadow-lg outline-none appearance-none lg:w-64 bg-white/10 backdrop-blur-sm border-white/20 rounded-xl focus:ring-2 focus:ring-white/30 focus:border-white/40"
                                value={selectedCompanyId}
                                onChange={(e) => setSelectedCompanyId(Number(e.target.value))}
                            >
                                {companies?.map(c => (
                                    <option key={c.id} value={c.id} className="text-white bg-gray-900">{c.companyName}</option>
                                ))}
                            </select>
                            <div className="absolute transform -translate-y-1/2 pointer-events-none left-3 top-1/2 text-white/70">
                                <Building2 size={16} />
                            </div>
                        </div>

                        <div className="flex gap-3">
                            <button className="flex items-center gap-2 px-6 py-3 font-semibold text-white transition-all duration-300 border shadow-lg bg-white/10 backdrop-blur-sm border-white/20 rounded-xl hover:bg-white/20">
                                <Printer size={18} />
                                طباعة
                            </button>
                            <button className="flex items-center gap-2 px-6 py-3 font-bold text-gray-900 transition-all duration-300 shadow-lg bg-gradient-to-r from-white to-gray-100 rounded-xl hover:from-gray-100 hover:to-white">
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

                <div className="grid grid-cols-2 gap-4 md:grid-cols-4 lg:grid-cols-8">
                    {categories.map((category) => (
                        <button
                            key={category.id}
                            onClick={() => setActiveCategory(category.id)}
                            className={`relative group p-4 rounded-2xl border-2 transition-all duration-300 transform hover:scale-105 hover:shadow-xl ${activeCategory === category.id
                                ? `bg-gradient-to-br ${category.color} text-white border-transparent shadow-lg`
                                : `bg-white ${category.bgColor} ${category.textColor} ${category.borderColor} border hover:bg-white`
                                }`}
                        >
                            {/* Background glow effect for active category */}
                            {activeCategory === category.id && (
                                <div className="absolute inset-0 bg-gradient-to-br from-white/20 to-transparent rounded-2xl"></div>
                            )}

                            <div className="relative z-10 flex flex-col items-center gap-3">
                                <div className={`p-3 rounded-xl transition-all duration-300 ${activeCategory === category.id
                                    ? 'bg-white/20 text-white'
                                    : `${category.bgColor} ${category.textColor} group-hover:scale-110`
                                    }`}>
                                    {category.icon}
                                </div>

                                <div className="text-center">
                                    <p className={`font-bold text-xs leading-tight mb-1 ${activeCategory === category.id ? 'text-white' : ''
                                        }`}>
                                        {category.name}
                                    </p>
                                    <div className={`inline-flex items-center justify-center w-6 h-6 rounded-full text-xs font-bold ${activeCategory === category.id
                                        ? 'bg-white/20 text-white'
                                        : `${category.bgColor} ${category.textColor}`
                                        }`}>
                                        {category.count}
                                    </div>
                                </div>
                            </div>

                            {/* Active indicator */}
                            {activeCategory === category.id && (
                                <div className="absolute flex items-center justify-center w-4 h-4 bg-white rounded-full -top-1 -right-1">
                                    <div className="w-2 h-2 rounded-full bg-gradient-to-br from-green-400 to-green-500 animate-pulse"></div>
                                </div>
                            )}
                        </button>
                    ))}
                </div>
            </div>

            <div className="grid grid-cols-12 gap-6">
                {/* Sidebar - Report List */}
                <div className="col-span-12 space-y-6 lg:col-span-4 xl:col-span-3">
                    <GlassCard className="p-6">
                        <div className="flex items-center gap-3 mb-6">
                            <div className="p-2 bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl">
                                <Layers className="w-5 h-5 text-white" />
                            </div>
                            <div>
                                <h3 className="text-lg font-bold text-gray-900">التقارير المتاحة</h3>
                                <p className="text-sm text-gray-500">{filteredReports?.length || 0} تقرير</p>
                            </div>
                        </div>

                        {reportsLoading ? (
                            <div className="flex items-center justify-center py-12">
                                <div className="w-8 h-8 border-b-2 border-blue-600 rounded-full animate-spin"></div>
                                <span className="ml-3 text-gray-600">جاري التحميل...</span>
                            </div>
                        ) : !reports || reports.length === 0 ? (
                            <div className="flex flex-col items-center justify-center py-12">
                                <FileText className="w-12 h-12 mb-4 text-gray-400" />
                                <p className="mb-2 text-gray-600">لا توجد تقارير متاحة</p>
                                <p className="mb-4 text-sm text-gray-500">تأكد من تشغيل الـ API</p>
                                <div className="flex gap-2">
                                    <button
                                        onClick={() => testApiConnection()}
                                        className="px-4 py-2 text-white bg-blue-500 rounded hover:bg-blue-600"
                                    >
                                        اختبار الاتصال
                                    </button>
                                    <button
                                        onClick={() => window.location.reload()}
                                        className="px-4 py-2 text-white bg-gray-500 rounded hover:bg-gray-600"
                                    >
                                        إعادة تحميل
                                    </button>
                                    <div className="p-2 bg-gradient-to-br from-purple-500 to-purple-600 rounded-xl">
                                        <BarChart3 className="w-5 h-5 text-white" />
                                    </div>
                                    <div>
                                        <h3 className="text-lg font-bold text-gray-900">عرض التقرير</h3>
                                        <p className="text-sm text-gray-500">شاهد نتائج تقريرك هنا</p>
                                    </div>
                                </div>

                            </div>
                        ) : (
                            <div className="space-y-2 overflow-y-auto max-h-96 scrollbar-thin scrollbar-thumb-gray-300 scrollbar-track-gray-100">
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
                                            className={`group relative w-full p-4 rounded-2xl border-2 transition-all duration-300 transform hover:scale-[1.02] overflow-hidden ${selectedReportCode === report.reportCode
                                                ? `bg-gradient-to-r ${category.color} text-white border-transparent shadow-lg`
                                                : `bg-white border-gray-100 hover:border-blue-200 hover:shadow-md`
                                                }`}
                                        >
                                            {/* Background pattern for selected */}
                                            {selectedReportCode === report.reportCode && (
                                                <div className="absolute inset-0 opacity-10">
                                                    <div className="absolute top-0 right-0 w-20 h-20 translate-x-6 -translate-y-6 bg-white rounded-full"></div>
                                                    <div className="absolute bottom-0 left-0 w-16 h-16 -translate-x-4 translate-y-4 bg-white rounded-full"></div>
                                                </div>
                                            )}

                                            <div className="relative z-10 flex items-center gap-3">
                                                <div className={`p-2 rounded-xl transition-all duration-300 ${selectedReportCode === report.reportCode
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
                                                    <p className={`font-semibold text-sm leading-tight ${selectedReportCode === report.reportCode ? 'text-white' : 'text-gray-900'
                                                        }`}>
                                                        {report.reportNameAR}
                                                    </p>
                                                    {report.reportNameEN && (
                                                        <p className={`text-xs mt-1 ${selectedReportCode === report.reportCode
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
                                                <div className="absolute flex items-center justify-center w-6 h-6 rounded-full shadow-lg -top-2 -left-2 bg-gradient-to-br from-green-400 to-green-500">
                                                    <div className="w-3 h-3 bg-white rounded-full animate-pulse"></div>
                                                </div>
                                            )}
                                        </button>
                                    );
                                })}
                            </div>
                        )}
                    </GlassCard>
                </div>

                {/* Main Content */}
                <div className="col-span-12 space-y-6 lg:col-span-8 xl:col-span-9">

                    {/* Parameters Section */}
                    {selectedReportCode && (
                        <GlassCard className="animate-slide-up">
                            <div className="flex items-center gap-3 mb-6">
                                <div className="p-2 bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl">
                                    <Filter className="w-5 h-5 text-white" />
                                </div>
                                <div>
                                    <h3 className="text-lg font-bold text-gray-900">خيارات التقرير</h3>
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
                                                className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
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
                                                className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none appearance-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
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
                                            className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
                                            placeholder="أدخل عدد الأيام"
                                            min="1"
                                        />
                                        <p className="text-xs text-gray-500">الحد الأدنى لفترة عدم الحركة للمخزون</p>
                                    </div>
                                ) : selectedReportCode === 'GENERAL_LEDGER' ? (
                                    <div className="space-y-2">
                                        <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                            <FileText className="w-4 h-4 text-green-500" />
                                            الحساب <span className="text-lg text-red-500">*</span>
                                        </label>
                                        <select
                                            value={selectedAccountId || ''}
                                            onChange={(e) => setSelectedAccountId(e.target.value ? parseInt(e.target.value) : null)}
                                            className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none appearance-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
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
                                            <label className="block mb-1 text-xs font-medium text-gray-500">من تاريخ</label>
                                            <input
                                                type="date"
                                                value={startDate}
                                                onChange={(e) => setStartDate(e.target.value)}
                                                className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                            />
                                        </div>
                                        <div>
                                            <label className="block mb-1 text-xs font-medium text-gray-500">إلى تاريخ</label>
                                            <input
                                                type="date"
                                                value={endDate}
                                                onChange={(e) => setEndDate(e.target.value)}
                                                className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                            />
                                        </div>
                                    </div>

                                ) : selectedReportCode === 'INVENTORY_MOVEMENT' ? (
                                    <div className="space-y-2">
                                        <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                            <Layers className="w-4 h-4 text-indigo-500" />
                                            الصنف <span className="text-lg text-red-500">*</span>
                                        </label>
                                        <select
                                            value={selectedItemId || ''}
                                            onChange={(e) => setSelectedItemId(e.target.value ? parseInt(e.target.value) : null)}
                                            className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none appearance-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
                                            required
                                        >
                                            <option value="" className="bg-white">اختر الصنف</option>
                                            {items?.map(item => (
                                                <option key={item.id} value={item.id} className="bg-white">
                                                    {item.itemCode} - {item.itemNameAR || item.itemNameEN}
                                                </option>
                                            ))}
                                        </select>
                                        <div className="grid grid-cols-2 gap-4">
                                            <div>
                                                <label className="block mb-1 text-xs font-medium text-gray-500">من تاريخ</label>
                                                <input
                                                    type="date"
                                                    value={startDate}
                                                    onChange={(e) => setStartDate(e.target.value)}
                                                    className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                                />
                                            </div>
                                            <div>
                                                <label className="block mb-1 text-xs font-medium text-gray-500">إلى تاريخ</label>
                                                <input
                                                    type="date"
                                                    value={endDate}
                                                    onChange={(e) => setEndDate(e.target.value)}
                                                    className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                                />
                                            </div>
                                        </div>
                                    </div>
                                ) : selectedReportCode === 'CUSTOMER_STATEMENT' ? (
                                    <div className="space-y-2">
                                        <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                            <Users className="w-4 h-4 text-purple-500" />
                                            العميل <span className="text-lg text-red-500">*</span>
                                        </label>
                                        <select
                                            value={selectedCustomerId || ''}
                                            onChange={(e) => setSelectedCustomerId(e.target.value ? parseInt(e.target.value) : null)}
                                            className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none appearance-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
                                            required
                                        >
                                            <option value="" className="bg-white">اختر العميل</option>
                                            {customers?.map(customer => (
                                                <option key={customer.id} value={customer.id} className="bg-white">
                                                    {customer.customerNameAR || customer.customerName} ({customer.customerCode})
                                                </option>
                                            ))}
                                        </select>
                                        <div className="grid grid-cols-2 gap-4">
                                            <div>
                                                <label className="block mb-1 text-xs font-medium text-gray-500">من تاريخ</label>
                                                <input
                                                    type="date"
                                                    value={startDate}
                                                    onChange={(e) => setStartDate(e.target.value)}
                                                    className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                                />
                                            </div>
                                            <div>
                                                <label className="block mb-1 text-xs font-medium text-gray-500">إلى تاريخ</label>
                                                <input
                                                    type="date"
                                                    value={endDate}
                                                    onChange={(e) => setEndDate(e.target.value)}
                                                    className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                                />
                                            </div>
                                        </div>
                                    </div>
                                ) : selectedReportCode === 'SUPPLIER_STATEMENT' ? (
                                    <div className="space-y-2">
                                        <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                            <Building2 className="w-4 h-4 text-orange-500" />
                                            المورد <span className="text-lg text-red-500">*</span>
                                        </label>
                                        <select
                                            value={selectedSupplierId || ''}
                                            onChange={(e) => setSelectedSupplierId(e.target.value ? parseInt(e.target.value) : null)}
                                            className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none appearance-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
                                            required
                                        >
                                            <option value="" className="bg-white">اختر المورد</option>
                                            {suppliers?.map(supplier => (
                                                <option key={supplier.id} value={supplier.id} className="bg-white">
                                                    {supplier.supplierNameAR || supplier.supplierName} ({supplier.supplierCode})
                                                </option>
                                            ))}
                                        </select>
                                        <div className="grid grid-cols-2 gap-4">
                                            <div>
                                                <label className="block mb-1 text-xs font-medium text-gray-500">من تاريخ</label>
                                                <input
                                                    type="date"
                                                    value={startDate}
                                                    onChange={(e) => setStartDate(e.target.value)}
                                                    className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                                />
                                            </div>
                                            <div>
                                                <label className="block mb-1 text-xs font-medium text-gray-500">إلى تاريخ</label>
                                                <input
                                                    type="date"
                                                    value={endDate}
                                                    onChange={(e) => setEndDate(e.target.value)}
                                                    className="w-full px-3 py-2 text-sm transition-all border border-gray-200 rounded-lg outline-none bg-gray-50 focus:ring-2 focus:ring-blue-100 focus:border-blue-400"
                                                />
                                            </div>
                                        </div>
                                    </div>
                                ) : selectedReportCode === 'COMPARATIVE_BALANCE_SHEET' ? (
                                    <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                                        <div className="space-y-2">
                                            <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                <Calendar className="w-4 h-4 text-green-500" />
                                                التاريخ الحالي
                                            </label>
                                            <input
                                                type="date"
                                                value={compareDate1}
                                                onChange={(e) => setCompareDate1(e.target.value)}
                                                className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
                                            />
                                        </div>
                                        <div className="space-y-2">
                                            <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                <Calendar className="w-4 h-4 text-blue-500" />
                                                التاريخ السابق (للمقارنة)
                                            </label>
                                            <input
                                                type="date"
                                                value={compareDate2}
                                                onChange={(e) => setCompareDate2(e.target.value)}
                                                className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
                                            />
                                        </div>
                                    </div>
                                ) : (
                                    <>
                                        <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                                            <div className="space-y-2">
                                                <label className="flex items-center gap-2 text-sm font-semibold text-gray-700">
                                                    <Calendar className="w-4 h-4 text-green-500" />
                                                    من تاريخ
                                                </label>
                                                <input
                                                    type="date"
                                                    value={startDate}
                                                    onChange={(e) => setStartDate(e.target.value)}
                                                    className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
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
                                                    className="w-full px-4 py-3 text-sm font-medium transition-all border-2 border-gray-200 outline-none bg-gradient-to-r from-gray-50 to-white rounded-xl focus:ring-2 focus:ring-blue-100 focus:border-blue-400 hover:border-gray-300"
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
                                        className="relative w-full px-6 py-4 overflow-hidden text-lg font-bold text-white transition-all duration-300 bg-gradient-to-r from-blue-600 via-purple-600 to-indigo-600 rounded-2xl hover:shadow-2xl hover:shadow-blue-200/50 disabled:opacity-70 disabled:cursor-not-allowed group"
                                    >
                                        <div className="absolute inset-0 bg-gradient-to-r from-white/0 via-white/10 to-white/0 translate-x-[-100%] group-hover:translate-x-[100%] transition-transform duration-700"></div>
                                        <div className="relative z-10 flex items-center justify-center gap-3">
                                            {executeMutation.isPending ? (
                                                <>
                                                    <div className="w-5 h-5 border-b-2 border-white rounded-full animate-spin"></div>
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
                                        <div className="p-4 mt-4 border border-blue-200 bg-gradient-to-r from-blue-50 to-purple-50 rounded-xl">
                                            <div className="flex items-center gap-3">
                                                <div className="w-2 h-2 bg-blue-500 rounded-full animate-pulse"></div>
                                                <div className="w-2 h-2 bg-purple-500 rounded-full animate-pulse animation-delay-200"></div>
                                                <div className="w-2 h-2 bg-indigo-500 rounded-full animate-pulse animation-delay-400"></div>
                                                <span className="text-sm font-medium text-gray-600">جاري تحليل البيانات...</span>
                                            </div>
                                        </div>
                                    )}
                                </div>
                            </div>
                        </GlassCard>
                    )}
                </div>

                {/* Main Content - Report View */}
                <div className="col-span-12 lg:col-span-9">
                    {selectedReportCode ? (
                        <GlassCard className="min-h-[700px] flex flex-col animate-fade-in">
                            {/* Report Header */}
                            <div className="relative p-8 overflow-hidden border-b border-gray-100/50">
                                <div className="absolute top-0 right-0 w-32 h-32 rounded-full bg-gradient-to-bl from-blue-100/30 to-purple-100/30 blur-2xl"></div>
                                <div className="absolute bottom-0 left-0 w-24 h-24 rounded-full bg-gradient-to-tr from-green-100/30 to-blue-100/30 blur-2xl"></div>

                                <div className="relative z-10 flex items-center justify-between">
                                    <div className="flex items-center gap-4">
                                        <div className="p-3 shadow-lg bg-gradient-to-br from-blue-500 to-purple-600 rounded-2xl">
                                            <BarChart3 className="w-8 h-8 text-white" />
                                        </div>
                                        <div>
                                            <h2 className="text-3xl font-black leading-tight text-gray-900">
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
                                        <button className="flex items-center gap-2 px-4 py-2 font-medium text-gray-700 transition-all duration-300 shadow-sm bg-gradient-to-r from-gray-100 to-gray-200 rounded-xl hover:from-gray-200 hover:to-gray-300">
                                            <Printer className="w-4 h-4" />
                                            طباعة
                                        </button>
                                        <button className="flex items-center gap-2 px-4 py-2 font-medium text-white transition-all duration-300 shadow-lg bg-gradient-to-r from-blue-500 to-blue-600 rounded-xl hover:from-blue-600 hover:to-blue-700 shadow-blue-200">
                                            <Download className="w-4 h-4" />
                                            تصدير
                                        </button>
                                    </div>
                                </div>
                            </div>

                            {/* Content */}
                            <div className="relative flex-1 p-8">
                                {executeMutation.isPending ? (
                                    <div className="flex flex-col items-center justify-center h-full gap-6">
                                        <div className="relative">
                                            <div className="w-16 h-16 border-4 border-blue-200 rounded-full animate-spin border-t-blue-600"></div>
                                            <div className="absolute inset-0 w-16 h-16 border-4 border-purple-200 rounded-full animate-spin border-t-purple-600 animation-delay-300"></div>
                                            <div className="absolute inset-0 w-16 h-16 border-4 border-indigo-200 rounded-full animate-spin border-t-indigo-600 animation-delay-600"></div>
                                        </div>
                                        <div className="text-center">
                                            <p className="mb-2 text-xl font-bold text-gray-700">جاري إعداد التقرير</p>
                                            <p className="text-gray-500">يرجى الانتظار حتى انتهاء معالجة البيانات...</p>
                                        </div>
                                    </div>
                                ) : reportResult ? (
                                    <div className="animate-fade-in">
                                        {renderResult()}
                                    </div>
                                ) : (
                                    <div className="flex flex-col items-center justify-center h-full gap-8 text-gray-400">
                                        <div className="relative">
                                            <div className="p-8 bg-gradient-to-br from-gray-100 to-gray-200 rounded-3xl">
                                                <BarChart3 size={80} strokeWidth={0.5} />
                                            </div>
                                            <div className="absolute p-2 rounded-full -top-2 -right-2 bg-gradient-to-br from-blue-500 to-purple-600">
                                                <Sparkles className="w-4 h-4 text-white" />
                                            </div>
                                        </div>
                                        <div className="max-w-md text-center">
                                            <h3 className="mb-3 text-2xl font-bold text-gray-600">ابدأ رحلة التحليل</h3>
                                            <p className="leading-relaxed text-gray-500">
                                                اضغط على "تشغيل التقرير" لبدء رحلة اكتشاف البيانات واستخراج الرؤى القيمة من أرقامك المالية
                                            </p>
                                        </div>
                                    </div>
                                )}
                            </div>
                        </GlassCard>
                    ) : (
                        <GlassCard className="h-[700px] flex items-center justify-center">
                            <div className="max-w-lg text-center">
                                <div className="relative mb-8">
                                    <div className="p-8 shadow-2xl bg-gradient-to-br from-blue-100 via-purple-100 to-indigo-100 rounded-3xl">
                                        <Layers size={80} className="text-blue-600" />
                                    </div>
                                    <div className="absolute p-3 rounded-full shadow-lg -top-4 -right-4 bg-gradient-to-br from-yellow-400 to-orange-500 animate-bounce">
                                        <Star className="w-6 h-6 text-white" />
                                    </div>
                                    <div className="absolute p-3 rounded-full shadow-lg -bottom-4 -left-4 bg-gradient-to-br from-green-400 to-teal-500 animate-pulse">
                                        <Gem className="w-6 h-6 text-white" />
                                    </div>
                                </div>

                                <h3 className="mb-4 text-3xl font-black text-gray-800">ابدأ رحلتك التحليلية</h3>
                                <p className="mb-6 text-lg leading-relaxed text-gray-600">
                                    اكتشف عالم البيانات المالية من خلال مجموعة شاملة من التقارير المتقدمة
                                </p>

                                <div className="grid grid-cols-3 gap-4 mb-8">
                                    <div className="p-4 text-center border border-blue-200 bg-gradient-to-br from-blue-50 to-blue-100 rounded-2xl">
                                        <div className="mb-1 text-2xl font-black text-blue-600">40+</div>
                                        <div className="text-sm font-medium text-blue-700">تقرير</div>
                                    </div>
                                    <div className="p-4 text-center border border-purple-200 bg-gradient-to-br from-purple-50 to-purple-100 rounded-2xl">
                                        <div className="mb-1 text-2xl font-black text-purple-600">8</div>
                                        <div className="text-sm font-medium text-purple-700">فئات</div>
                                    </div>
                                    <div className="p-4 text-center border border-green-200 bg-gradient-to-br from-green-50 to-green-100 rounded-2xl">
                                        <div className="mb-1 text-2xl font-black text-green-600">∞</div>
                                        <div className="text-sm font-medium text-green-700">رؤى</div>
                                    </div>
                                </div>

                                <div className="p-6 border border-blue-200 bg-gradient-to-r from-blue-50 to-purple-50 rounded-2xl">
                                    <p className="flex items-center gap-2 font-medium text-gray-700">
                                        <ArrowDownRight className="w-5 h-5 text-blue-500" />
                                        اختر تقريراً من القائمة الجانبية لبدء الاستكشاف
                                    </p>
                                </div>
                            </div>
                        </GlassCard>
                    )}
                </div>
            </div>
        </div >
    );
};

export default Reports;
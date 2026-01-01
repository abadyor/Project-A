import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import auditService from '../services/auditService';
import type { AuditLog, AuditLogFilter } from '../services/auditService';
import { DataGrid } from '../components/DataGrid';
import { FileText, Filter } from 'lucide-react';

export default function AuditLogs() {
    const [filter, setFilter] = useState<AuditLogFilter>({});
    const [showFilters, setShowFilters] = useState(false);

    const { data: logs, isLoading } = useQuery({
        queryKey: ['auditLogs', filter],
        queryFn: () => auditService.getAll(filter),
    });

    const formatDate = (dateString: string) => {
        return new Date(dateString).toLocaleString('ar-SA');
    };

    const columns = [
        {
            header: 'ID',
            accessor: (log: AuditLog) => <span className="font-mono text-xs">{log.id}</span>,
            className: 'w-20',
        },
        {
            header: 'التاريخ',
            accessor: (log: AuditLog) => formatDate(log.actionDate),
            className: 'w-40',
        },
        {
            header: 'المستخدم',
            accessor: (log: AuditLog) => log.username || 'غير معروف',
            className: 'w-32',
        },
        {
            header: 'النوع',
            accessor: (log: AuditLog) => (
                <span className="px-2 py-1 bg-blue-100 text-blue-700 rounded text-xs font-medium">
                    {log.entityType}
                </span>
            ),
            className: 'w-32',
        },
        {
            header: 'الإجراء',
            accessor: (log: AuditLog) => {
                const actionLabels: Record<string, string> = {
                    Create: 'إنشاء',
                    Update: 'تحديث',
                    Delete: 'حذف',
                    Post: 'ترحيل',
                    Approve: 'موافقة',
                    Login: 'تسجيل دخول',
                    Logout: 'تسجيل خروج',
                };
                return (
                    <span className="px-2 py-1 bg-green-100 text-green-700 rounded text-xs font-medium">
                        {actionLabels[log.action] || log.action}
                    </span>
                );
            },
            className: 'w-28',
        },
        {
            header: 'الوصف',
            accessor: (log: AuditLog) => (
                <span className="text-sm text-gray-600">{log.description || '-'}</span>
            ),
            className: 'w-64',
        },
        {
            header: 'الشركة',
            accessor: (log: AuditLog) => log.companyName || '-',
            className: 'w-32',
        },
    ];

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <div className="flex items-center gap-3">
                    <div className="p-3 bg-blue-100 rounded-xl">
                        <FileText className="w-6 h-6 text-blue-600" />
                    </div>
                    <div>
                        <h1 className="text-2xl font-bold text-gray-900">سجلات التدقيق</h1>
                        <p className="text-gray-500 text-sm">تتبع جميع العمليات والتغييرات في النظام</p>
                    </div>
                </div>
                <button
                    onClick={() => setShowFilters(!showFilters)}
                    className="flex items-center gap-2 px-4 py-2 bg-white border border-gray-200 rounded-xl hover:bg-gray-50 transition-colors"
                >
                    <Filter className="w-4 h-4" />
                    <span>فلاتر</span>
                </button>
            </div>

            {showFilters && (
                <div className="bg-white rounded-xl p-4 border border-gray-200 space-y-4">
                    <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-2">نوع الكيان</label>
                            <input
                                type="text"
                                value={filter.entityType || ''}
                                onChange={(e) => setFilter({ ...filter, entityType: e.target.value || undefined })}
                                className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                                placeholder="مثال: User, Company"
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-2">الإجراء</label>
                            <select
                                value={filter.action || ''}
                                onChange={(e) => setFilter({ ...filter, action: e.target.value || undefined })}
                                className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                            >
                                <option value="">الكل</option>
                                <option value="Create">إنشاء</option>
                                <option value="Update">تحديث</option>
                                <option value="Delete">حذف</option>
                                <option value="Post">ترحيل</option>
                                <option value="Approve">موافقة</option>
                                <option value="Login">تسجيل دخول</option>
                            </select>
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-2">من تاريخ</label>
                            <input
                                type="date"
                                value={filter.startDate || ''}
                                onChange={(e) => setFilter({ ...filter, startDate: e.target.value || undefined })}
                                className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-2">إلى تاريخ</label>
                            <input
                                type="date"
                                value={filter.endDate || ''}
                                onChange={(e) => setFilter({ ...filter, endDate: e.target.value || undefined })}
                                className="w-full px-3 py-2 border border-gray-200 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                            />
                        </div>
                    </div>
                    <div className="flex justify-end gap-2">
                        <button
                            onClick={() => setFilter({})}
                            className="px-4 py-2 text-gray-600 border border-gray-200 rounded-lg hover:bg-gray-50"
                        >
                            إعادة تعيين
                        </button>
                    </div>
                </div>
            )}

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                <DataGrid
                    data={logs || []}
                    columns={columns}
                    isLoading={isLoading}
                />
            </div>
        </div>
    );
}


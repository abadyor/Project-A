/* eslint-disable @typescript-eslint/no-explicit-any */
import React, { useState, useEffect } from 'react';
import { useQuery } from '@tanstack/react-query';
import { securityEventService } from '../services/auditService';
import type { SecurityEventDto, UpdateSecurityEventDto } from '../services/auditService';
import userService from '../services/userService';
import companyService from '../services/companyService';
import { DataGrid, type Column } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';
import { GlassCard } from '../components/GlassCard';

const SecurityEvents: React.FC = () => {
    const [events, setEvents] = useState<SecurityEventDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedEvent, setSelectedEvent] = useState<SecurityEventDto | null>(null);
    const [showCreateModal, setShowCreateModal] = useState(false);
    const [showEditModal, setShowEditModal] = useState(false);
    const [showDashboardModal, setShowDashboardModal] = useState(false);
    const [dashboard, setDashboard] = useState<any>(null);

    const { data: users } = useQuery({
        queryKey: ['users'],
        queryFn: userService.getAll
    });

    const { data: companies } = useQuery({
        queryKey: ['companies'],
        queryFn: companyService.getAll
    });

    useEffect(() => {
        loadEvents();
    }, []);

    const loadEvents = async () => {
        try {
            setLoading(true);
            const data = await securityEventService.getAll();
            setEvents(data);
        } catch (error) {
            console.error('Error loading security events:', error);
        } finally {
            setLoading(false);
        }
    };

    const loadDashboard = async () => {
        try {
            const data = await securityEventService.getDashboard();
            setDashboard(data);
            setShowDashboardModal(true);
        } catch (error) {
            console.error('Error loading security dashboard:', error);
        }
    };

    const loadCriticalEvents = async () => {
        try {
            const data = await securityEventService.getCritical();
            setEvents(data);
        } catch (error) {
            console.error('Error loading critical events:', error);
        }
    };

    const loadRecentEvents = async () => {
        try {
            const data = await securityEventService.getRecent();
            setEvents(data);
        } catch (error) {
            console.error('Error loading recent events:', error);
        }
    };

    const handleCreate = async (data: any) => {
        try {
            // Validate required fields first
            if (!data.eventType || !data.severity || !data.description) {
                alert('يرجى ملء جميع الحقول المطلوبة');
                return;
            }

            // Convert data types to match backend expectations
            const dto: any = {
                eventType: data.eventType,
                severity: data.severity,
                ipAddress: data.ipAddress,
                description: data.description,
                riskScore: Number(data.riskScore) || 0,
                isBlocked: Boolean(data.isBlocked),
                alertSent: Boolean(data.alertSent)
            };

            // Add optional fields only if they have valid values
            if (data.userId && !isNaN(parseInt(data.userId))) {
                dto.userId = parseInt(data.userId);
            }
            if (data.companyId && !isNaN(parseInt(data.companyId))) {
                dto.companyId = parseInt(data.companyId);
            }
            if (data.userAgent && data.userAgent.trim()) {
                dto.userAgent = data.userAgent.trim();
            }
            if (data.sessionId && data.sessionId.trim()) {
                dto.sessionId = data.sessionId.trim();
            }
            if (data.details && data.details.trim()) {
                dto.details = data.details.trim();
            }
            if (data.location && data.location.trim()) {
                dto.location = data.location.trim();
            }
            if (data.blockReason && data.blockReason.trim()) {
                dto.blockReason = data.blockReason.trim();
            }
            if (data.responseAction && data.responseAction.trim()) {
                dto.responseAction = data.responseAction.trim();
            }
            if (data.correlationId && data.correlationId.trim()) {
                dto.correlationId = data.correlationId.trim();
            }

            console.log('Sending security event data:', dto);

            await securityEventService.create(dto);
            setShowCreateModal(false);
            loadEvents();
            alert('تم إضافة حدث الأمان بنجاح');
        } catch (error: any) {
            console.error('Error creating security event:', error);
            const errorMessage = error.response?.data?.message ||
                               error.message ||
                               'حدث خطأ أثناء إضافة حدث الأمان';
            alert(`خطأ: ${errorMessage}`);
        }
    };

    const handleUpdate = async (data: UpdateSecurityEventDto) => {
        if (!selectedEvent) return;
        try {
            await securityEventService.update(selectedEvent.id, data);
            setShowEditModal(false);
            setSelectedEvent(null);
            loadEvents();
        } catch (error) {
            console.error('Error updating security event:', error);
        }
    };

    const handleBlockIP = async (ipAddress: string, reason: string) => {
        if (window.confirm(`هل أنت متأكد من حظر عنوان IP: ${ipAddress}?`)) {
            try {
                await securityEventService.blockIP(ipAddress, reason);
                alert('تم حظر عنوان IP بنجاح');
            } catch (error) {
                console.error('Error blocking IP:', error);
            }
        }
    };

    const columns: Column<SecurityEventDto>[] = [
        { header: 'الرقم', accessor: (item) => item.id },
        { header: 'نوع الحدث', accessor: (item) => item.eventType },
        { header: 'الخطورة', accessor: (item) => item.severityText || item.severity },
        { header: 'المستخدم', accessor: (item) => item.user || item.userId || '-' },
        { header: 'عنوان IP', accessor: (item) => item.ipAddress },
        { header: 'الوصف', accessor: (item) => item.description },
        {
            header: 'وقت الحدث',
            accessor: (item) => new Date(item.eventTime).toLocaleString('ar-SA')
        },
        { header: 'محظور', accessor: (item) => item.isBlocked ? 'نعم' : 'لا' },
        { header: 'يحتاج انتباه', accessor: (item) => item.requiresAttention ? 'نعم' : 'لا' }
    ];

    const createFields: FieldConfig[] = [
        {
            name: 'eventType', label: 'نوع الحدث', type: 'select', options: [
                { value: 'LoginSuccess', label: 'دخول ناجح' },
                { value: 'LoginFailed', label: 'دخول فاشل' },
                { value: 'Logout', label: 'خروج' },
                { value: 'PasswordChange', label: 'تغيير كلمة المرور' },
                { value: 'AccessDenied', label: 'وصول مرفوض' },
                { value: 'DataBreachAttempt', label: 'محاولة اختراق' },
                { value: 'SystemError', label: 'خطأ نظام' },
                { value: 'ConfigurationChange', label: 'تغيير إعدادات' },
                { value: 'SuspiciousActivity', label: 'نشاط مشبوه' },
                { value: 'IPBlocked', label: 'حظر IP' },
                { value: 'UserBlocked', label: 'حظر مستخدم' }
            ], required: true
        },
        {
            name: 'severity', label: 'الخطورة', type: 'select', options: [
                { value: 'Information', label: 'معلومات' },
                { value: 'Warning', label: 'تحذير' },
                { value: 'Error', label: 'خطأ' },
                { value: 'Critical', label: 'حرج' }
            ], required: true
        },
        {
            name: 'userId', label: 'المستخدم', type: 'select', options: users?.map(u => ({ value: u.id.toString(), label: `${u.firstName} ${u.lastName} (${u.username})` })) || []
        },
        {
            name: 'companyId', label: 'الشركة', type: 'select', options: companies?.map(c => ({ value: c.id.toString(), label: c.companyName })) || []
        },
        { name: 'ipAddress', label: 'عنوان IP', type: 'text' },
        { name: 'userAgent', label: 'وكيل المستخدم', type: 'text' },
        { name: 'sessionId', label: 'رقم الجلسة', type: 'text' },
        { name: 'description', label: 'الوصف', type: 'textarea', required: true },
        { name: 'details', label: 'التفاصيل', type: 'textarea' },
        { name: 'location', label: 'الموقع', type: 'text' },
        { name: 'riskScore', label: 'درجة المخاطر', type: 'number' },
        { name: 'isBlocked', label: 'محظور', type: 'checkbox' },
        { name: 'blockReason', label: 'سبب الحظر', type: 'text' },
        { name: 'alertSent', label: 'تم إرسال تنبيه', type: 'checkbox' },
        { name: 'responseAction', label: 'إجراء الاستجابة', type: 'text' },
        { name: 'correlationId', label: 'معرف الارتباط', type: 'text' }
    ];

    const editFields: FieldConfig[] = [
        {
            name: 'eventType', label: 'نوع الحدث', type: 'select', options: [
                { value: 'LoginSuccess', label: 'دخول ناجح' },
                { value: 'LoginFailed', label: 'دخول فاشل' },
                { value: 'Logout', label: 'خروج' },
                { value: 'PasswordChange', label: 'تغيير كلمة المرور' },
                { value: 'AccessDenied', label: 'وصول مرفوض' },
                { value: 'DataBreachAttempt', label: 'محاولة اختراق' },
                { value: 'SystemError', label: 'خطأ نظام' },
                { value: 'ConfigurationChange', label: 'تغيير إعدادات' },
                { value: 'SuspiciousActivity', label: 'نشاط مشبوه' },
                { value: 'IPBlocked', label: 'حظر IP' },
                { value: 'UserBlocked', label: 'حظر مستخدم' }
            ]
        },
        {
            name: 'severity', label: 'الخطورة', type: 'select', options: [
                { value: 'Information', label: 'معلومات' },
                { value: 'Warning', label: 'تحذير' },
                { value: 'Error', label: 'خطأ' },
                { value: 'Critical', label: 'حرج' }
            ]
        },
        { name: 'description', label: 'الوصف', type: 'textarea' },
        { name: 'details', label: 'التفاصيل', type: 'textarea' },
        { name: 'riskScore', label: 'درجة المخاطر', type: 'number' },
        { name: 'isBlocked', label: 'محظور', type: 'checkbox' },
        { name: 'blockReason', label: 'سبب الحظر', type: 'text' },
        { name: 'alertSent', label: 'تم إرسال تنبيه', type: 'checkbox' },
        { name: 'responseAction', label: 'إجراء الاستجابة', type: 'text' }
    ];

    return (
        <div className="p-6">
            <GlassCard>
                <div className="flex items-center justify-between mb-6">
                    <h1 className="text-2xl font-bold text-white">أحداث الأمان</h1>
                    <div className="flex gap-2">
                        <button
                            onClick={loadDashboard}
                            className="px-4 py-2 text-white transition-colors bg-blue-600 rounded hover:bg-blue-700"
                        >
                            لوحة التحكم
                        </button>
                        <button
                            onClick={loadCriticalEvents}
                            className="px-4 py-2 text-white transition-colors bg-red-600 rounded hover:bg-red-700"
                        >
                            الأحداث الحرجة
                        </button>
                        <button
                            onClick={loadRecentEvents}
                            className="px-4 py-2 text-white transition-colors bg-yellow-600 rounded hover:bg-yellow-700"
                        >
                            الأحداث الأخيرة
                        </button>
                        <button
                            onClick={loadEvents}
                            className="px-4 py-2 text-white transition-colors bg-green-600 rounded hover:bg-green-700"
                        >
                            جميع الأحداث
                        </button>
                        <button
                            onClick={() => setShowCreateModal(true)}
                            className="px-4 py-2 text-white transition-colors bg-purple-600 rounded hover:bg-purple-700"
                        >
                            إضافة حدث
                        </button>
                    </div>
                </div>

                <DataGrid
                    data={events}
                    columns={columns}
                    isLoading={loading}
                    onEdit={(event) => {
                        setSelectedEvent(event);
                        setShowEditModal(true);
                    }}
                    actions={(event: SecurityEventDto) => (
                        <div className="flex gap-2">
                            {event.ipAddress && !event.isBlocked && (
                                <button
                                    onClick={() => handleBlockIP(event.ipAddress, `Blocked due to ${event.eventType}`)}
                                    className="px-3 py-1 text-sm text-white transition-colors bg-red-600 rounded hover:bg-red-700"
                                >
                                    حظر IP
                                </button>
                            )}
                        </div>
                    )}
                />
            </GlassCard>

            {/* Create Modal */}
            <Modal
                isOpen={showCreateModal}
                onClose={() => setShowCreateModal(false)}
                title="إضافة حدث أمان"
            >
                <EntityForm
                    fields={createFields}
                    onSubmit={handleCreate}
                    onCancel={() => setShowCreateModal(false)}
                    submitLabel="إضافة"
                />
            </Modal>

            {/* Edit Modal */}
            <Modal
                isOpen={showEditModal}
                onClose={() => {
                    setShowEditModal(false);
                    setSelectedEvent(null);
                }}
                title="تعديل حدث الأمان"
            >
                <EntityForm
                    fields={editFields}
                    initialData={selectedEvent}
                    onSubmit={handleUpdate}
                    onCancel={() => {
                        setShowEditModal(false);
                        setSelectedEvent(null);
                    }}
                    submitLabel="تحديث"
                />
            </Modal>

            {/* Dashboard Modal */}
            <Modal
                isOpen={showDashboardModal}
                onClose={() => setShowDashboardModal(false)}
                title="لوحة تحكم الأمان"
                maxWidth="4xl"
            >
                {dashboard && (
                    <div className="grid grid-cols-1 gap-4 text-white md:grid-cols-2 lg:grid-cols-4">
                        <div className="p-4 bg-red-600 rounded-lg">
                            <h3 className="text-lg font-bold">الأحداث الحرجة اليوم</h3>
                            <p className="text-2xl">{dashboard.criticalEventsToday}</p>
                        </div>
                        <div className="p-4 bg-orange-600 rounded-lg">
                            <h3 className="text-lg font-bold">إجمالي الأحداث اليوم</h3>
                            <p className="text-2xl">{dashboard.totalEventsToday}</p>
                        </div>
                        <div className="p-4 bg-yellow-600 rounded-lg">
                            <h3 className="text-lg font-bold">العناوين المحظورة</h3>
                            <p className="text-2xl">{dashboard.activeBlockedIPs}</p>
                        </div>
                        <div className="p-4 bg-green-600 rounded-lg">
                            <h3 className="text-lg font-bold">تحذيرات اليوم</h3>
                            <p className="text-2xl">{dashboard.warningEventsToday}</p>
                        </div>

                        <div className="mt-6 col-span-full">
                            <h3 className="mb-4 text-xl font-bold">أحدث الأحداث</h3>
                            <div className="space-y-2">
                                {dashboard.recentEvents?.slice(0, 10).map((event: any) => (
                                    <div key={event.eventId} className="p-3 bg-gray-700 rounded">
                                        <div className="flex justify-between">
                                            <span>{event.description}</span>
                                            <span className={`px-2 py-1 rounded text-xs ${event.severity === 'Critical' ? 'bg-red-600' :
                                                event.severity === 'Warning' ? 'bg-yellow-600' :
                                                    'bg-blue-600'
                                                }`}>
                                                {event.severity}
                                            </span>
                                        </div>
                                        <div className="mt-1 text-sm text-gray-300">
                                            {event.userName || event.userId} - {new Date(event.eventTime).toLocaleString('ar-SA')}
                                        </div>
                                    </div>
                                ))}
                            </div>
                        </div>
                    </div>
                )}
            </Modal>
        </div>
    );
};

export default SecurityEvents;





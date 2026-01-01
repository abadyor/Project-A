import React, { useState, useEffect } from 'react';
import { securityEventService, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto } from '../services/auditService';
import DataGrid from '../components/DataGrid';
import Modal from '../components/Modal';
import EntityForm from '../components/EntityForm';
import GlassCard from '../components/GlassCard';

const SecurityEvents: React.FC = () => {
    const [events, setEvents] = useState<SecurityEventDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedEvent, setSelectedEvent] = useState<SecurityEventDto | null>(null);
    const [showCreateModal, setShowCreateModal] = useState(false);
    const [showEditModal, setShowEditModal] = useState(false);
    const [showDashboardModal, setShowDashboardModal] = useState(false);
    const [dashboard, setDashboard] = useState<any>(null);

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

    const handleCreate = async (data: CreateSecurityEventDto) => {
        try {
            await securityEventService.create(data);
            setShowCreateModal(false);
            loadEvents();
        } catch (error) {
            console.error('Error creating security event:', error);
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

    const columns = [
        { key: 'id', title: 'الرقم', width: 80 },
        { key: 'eventType', title: 'نوع الحدث', width: 120 },
        { key: 'severity', title: 'الخطورة', width: 100 },
        { key: 'user', title: 'المستخدم', width: 120 },
        { key: 'ipAddress', title: 'عنوان IP', width: 120 },
        { key: 'description', title: 'الوصف', width: 200 },
        {
            key: 'eventTime',
            title: 'وقت الحدث',
            width: 150,
            format: (value: string) => new Date(value).toLocaleString('ar-SA')
        },
        { key: 'isBlocked', title: 'محظور', width: 80, render: (value: boolean) => value ? 'نعم' : 'لا' },
        { key: 'requiresAttention', title: 'يحتاج انتباه', width: 120, render: (value: boolean) => value ? 'نعم' : 'لا' }
    ];

    const createFields = [
        { name: 'eventType', label: 'نوع الحدث', type: 'select', options: [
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
        ], required: true },
        { name: 'severity', label: 'الخطورة', type: 'select', options: [
            { value: 'Information', label: 'معلومات' },
            { value: 'Warning', label: 'تحذير' },
            { value: 'Error', label: 'خطأ' },
            { value: 'Critical', label: 'حرج' }
        ], required: true },
        { name: 'userId', label: 'رقم المستخدم', type: 'number' },
        { name: 'companyId', label: 'رقم الشركة', type: 'number' },
        { name: 'ipAddress', label: 'عنوان IP', type: 'text', required: true },
        { name: 'userAgent', label: 'وكيل المستخدم', type: 'text' },
        { name: 'sessionId', label: 'رقم الجلسة', type: 'text' },
        { name: 'description', label: 'الوصف', type: 'textarea', required: true },
        { name: 'details', label: 'التفاصيل', type: 'textarea' },
        { name: 'location', label: 'الموقع', type: 'text' },
        { name: 'riskScore', label: 'درجة المخاطر', type: 'number', min: 0, max: 100 },
        { name: 'isBlocked', label: 'محظور', type: 'checkbox' },
        { name: 'blockReason', label: 'سبب الحظر', type: 'text' },
        { name: 'alertSent', label: 'تم إرسال تنبيه', type: 'checkbox' },
        { name: 'responseAction', label: 'إجراء الاستجابة', type: 'text' },
        { name: 'correlationId', label: 'معرف الارتباط', type: 'text' }
    ];

    const editFields = [
        { name: 'eventType', label: 'نوع الحدث', type: 'select', options: [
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
        ] },
        { name: 'severity', label: 'الخطورة', type: 'select', options: [
            { value: 'Information', label: 'معلومات' },
            { value: 'Warning', label: 'تحذير' },
            { value: 'Error', label: 'خطأ' },
            { value: 'Critical', label: 'حرج' }
        ] },
        { name: 'description', label: 'الوصف', type: 'textarea' },
        { name: 'details', label: 'التفاصيل', type: 'textarea' },
        { name: 'riskScore', label: 'درجة المخاطر', type: 'number', min: 0, max: 100 },
        { name: 'isBlocked', label: 'محظور', type: 'checkbox' },
        { name: 'blockReason', label: 'سبب الحظر', type: 'text' },
        { name: 'alertSent', label: 'تم إرسال تنبيه', type: 'checkbox' },
        { name: 'responseAction', label: 'إجراء الاستجابة', type: 'text' }
    ];

    return (
        <div className="p-6">
            <GlassCard>
                <div className="flex justify-between items-center mb-6">
                    <h1 className="text-2xl font-bold text-white">أحداث الأمان</h1>
                    <div className="flex gap-2">
                        <button
                            onClick={loadDashboard}
                            className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 transition-colors"
                        >
                            لوحة التحكم
                        </button>
                        <button
                            onClick={loadCriticalEvents}
                            className="px-4 py-2 bg-red-600 text-white rounded hover:bg-red-700 transition-colors"
                        >
                            الأحداث الحرجة
                        </button>
                        <button
                            onClick={loadRecentEvents}
                            className="px-4 py-2 bg-yellow-600 text-white rounded hover:bg-yellow-700 transition-colors"
                        >
                            الأحداث الأخيرة
                        </button>
                        <button
                            onClick={loadEvents}
                            className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700 transition-colors"
                        >
                            جميع الأحداث
                        </button>
                        <button
                            onClick={() => setShowCreateModal(true)}
                            className="px-4 py-2 bg-purple-600 text-white rounded hover:bg-purple-700 transition-colors"
                        >
                            إضافة حدث
                        </button>
                    </div>
                </div>

                <DataGrid
                    data={events}
                    columns={columns}
                    loading={loading}
                    onEdit={(event) => {
                        setSelectedEvent(event);
                        setShowEditModal(true);
                    }}
                    customActions={(event) => (
                        <div className="flex gap-2">
                            {event.ipAddress && !event.isBlocked && (
                                <button
                                    onClick={() => handleBlockIP(event.ipAddress, `Blocked due to ${event.eventType}`)}
                                    className="px-3 py-1 bg-red-600 text-white rounded hover:bg-red-700 transition-colors text-sm"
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
                size="large"
            >
                {dashboard && (
                    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4 text-white">
                        <div className="bg-red-600 p-4 rounded-lg">
                            <h3 className="text-lg font-bold">الأحداث الحرجة</h3>
                            <p className="text-2xl">{dashboard.criticalEvents}</p>
                        </div>
                        <div className="bg-orange-600 p-4 rounded-lg">
                            <h3 className="text-lg font-bold">إجمالي الأحداث</h3>
                            <p className="text-2xl">{dashboard.totalEvents}</p>
                        </div>
                        <div className="bg-yellow-600 p-4 rounded-lg">
                            <h3 className="text-lg font-bold">العناوين المحظورة</h3>
                            <p className="text-2xl">{dashboard.blockedIPs}</p>
                        </div>
                        <div className="bg-green-600 p-4 rounded-lg">
                            <h3 className="text-lg font-bold">التنبيهات النشطة</h3>
                            <p className="text-2xl">{dashboard.activeAlerts}</p>
                        </div>

                        <div className="col-span-full mt-6">
                            <h3 className="text-xl font-bold mb-4">أحدث الأحداث</h3>
                            <div className="space-y-2">
                                {dashboard.recentEvents?.slice(0, 10).map((event: any) => (
                                    <div key={event.id} className="bg-gray-700 p-3 rounded">
                                        <div className="flex justify-between">
                                            <span>{event.description}</span>
                                            <span className={`px-2 py-1 rounded text-xs ${
                                                event.severity === 'Critical' ? 'bg-red-600' :
                                                event.severity === 'Warning' ? 'bg-yellow-600' :
                                                'bg-blue-600'
                                            }`}>
                                                {event.severity}
                                            </span>
                                        </div>
                                        <div className="text-sm text-gray-300 mt-1">
                                            {event.user} - {new Date(event.eventTime).toLocaleString('ar-SA')}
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





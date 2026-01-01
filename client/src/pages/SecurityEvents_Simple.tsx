import React, { useState, useEffect } from 'react';
import { securityEventService } from '../services/auditService';
import type { SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto } from '../services/auditService';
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

    useEffect(() => {
        loadEvents();
    }, []);

    const loadEvents = async () => {
        try {
            setLoading(true);
            const data = await securityEventService.getAll();
            setEvents(data);
        } catch (error) {
            console.error('Error loading events:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleCreate = async (data: CreateSecurityEventDto) => {
        try {
            await securityEventService.create(data);
            setShowCreateModal(false);
            loadEvents();
        } catch (error) {
            console.error('Error creating event:', error);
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
            console.error('Error updating event:', error);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('هل أنت متأكد من حذف هذا الحدث؟')) {
            try {
                await securityEventService.delete(id);
                loadEvents();
            } catch (error) {
                console.error('Error deleting event:', error);
            }
        }
    };

    const columns: Column<SecurityEventDto>[] = [
        { header: 'الرقم', accessor: (item) => item.id },
        { header: 'النوع', accessor: (item) => item.eventType || '' },
        { header: 'الوصف', accessor: (item) => item.description || '' },
        { header: 'المستخدم', accessor: (item) => item.userId || '' },
        { header: 'التاريخ', accessor: (item) => new Date(item.createdAt || '').toLocaleDateString('ar-SA') },
        { header: 'شديد', accessor: (item) => item.severity === 'Critical' ? 'نعم' : 'لا' }
    ];

    const createFields: FieldConfig[] = [
        { name: 'eventType', label: 'نوع الحدث', type: 'text', required: true },
        { name: 'description', label: 'الوصف', type: 'textarea', required: true },
        { name: 'userId', label: 'المستخدم', type: 'text', required: true },
        {
            name: 'severity', label: 'الشدة', type: 'select', options: [
                { value: 'Information', label: 'معلومات' },
                { value: 'Warning', label: 'تحذير' },
                { value: 'Error', label: 'خطأ' },
                { value: 'Critical', label: 'حرج' }
            ]
        }
    ];

    const editFields: FieldConfig[] = [
        { name: 'eventType', label: 'نوع الحدث', type: 'text' },
        { name: 'description', label: 'الوصف', type: 'textarea' },
        {
            name: 'severity', label: 'الشدة', type: 'select', options: [
                { value: 'Information', label: 'معلومات' },
                { value: 'Warning', label: 'تحذير' },
                { value: 'Error', label: 'خطأ' },
                { value: 'Critical', label: 'حرج' }
            ]
        }
    ];

    return (
        <div className="p-6">
            <GlassCard>
                <div className="flex justify-between items-center mb-6">
                    <h1 className="text-2xl font-bold text-white">الأحداث الأمنية</h1>
                    <button
                        onClick={() => setShowCreateModal(true)}
                        className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 transition-colors"
                    >
                        إضافة حدث جديد
                    </button>
                </div>

                <DataGrid
                    data={events}
                    columns={columns}
                    isLoading={loading}
                    onEdit={(event) => {
                        setSelectedEvent(event);
                        setShowEditModal(true);
                    }}
                    onDelete={(event) => handleDelete(event.id)}
                />
            </GlassCard>

            {/* Create Modal */}
            <Modal
                isOpen={showCreateModal}
                onClose={() => setShowCreateModal(false)}
                title="إضافة حدث أمني جديد"
                maxWidth="2xl"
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
                title="تعديل الحدث الأمني"
                maxWidth="2xl"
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
        </div>
    );
};

export default SecurityEvents;

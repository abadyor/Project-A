import React, { useState, useEffect } from 'react';
import { bankReconciliationService } from '../services/bankingService';
import type { BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto } from '../services/bankingService';
import { DataGrid, type Column } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';
import { GlassCard } from '../components/GlassCard';

const BankReconciliation: React.FC = () => {
    const [reconciliations, setReconciliations] = useState<BankReconciliationDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedReconciliation, setSelectedReconciliation] = useState<BankReconciliationDto | null>(null);
    const [showCreateModal, setShowCreateModal] = useState(false);
    const [showEditModal, setShowEditModal] = useState(false);

    useEffect(() => {
        loadReconciliations();
    }, []);

    const loadReconciliations = async () => {
        try {
            setLoading(true);
            const data = await bankReconciliationService.getAll();
            setReconciliations(data);
        } catch (error) {
            console.error('Error loading reconciliations:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleCreate = async (data: CreateBankReconciliationDto) => {
        try {
            await bankReconciliationService.create(data);
            setShowCreateModal(false);
            loadReconciliations();
        } catch (error) {
            console.error('Error creating reconciliation:', error);
        }
    };

    const handleUpdate = async (data: UpdateBankReconciliationDto) => {
        if (!selectedReconciliation) return;
        try {
            await bankReconciliationService.update(selectedReconciliation.id, data);
            setShowEditModal(false);
            setSelectedReconciliation(null);
            loadReconciliations();
        } catch (error) {
            console.error('Error updating reconciliation:', error);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('هل أنت متأكد من حذف التسوية؟')) {
            try {
                await bankReconciliationService.delete(id);
                loadReconciliations();
            } catch (error) {
                console.error('Error deleting reconciliation:', error);
            }
        }
    };

    const columns: Column<BankReconciliationDto>[] = [
        { header: 'الرقم', accessor: (item) => item.id },
        { header: 'رقم الحساب', accessor: (item) => item.accountNumber || '' },
        { header: 'تاريخ الكشف', accessor: (item) => new Date(item.statementDate || '').toLocaleDateString('ar-SA') },
        { header: 'رصيد الكشف', accessor: (item) => (item.statementEndingBalance || 0).toLocaleString() },
        { header: 'رصيد السجل', accessor: (item) => (item.bookEndingBalance || 0).toLocaleString() },
        { header: 'الفرق', accessor: (item) => (item.difference || 0).toLocaleString() },
        { header: 'الحالة', accessor: (item) => item.status === 'Completed' ? 'مُسوى' : 'غير مُسوى' }
    ];

    const createFields: FieldConfig[] = [
        { name: 'bankAccountId', label: 'رقم الحساب البنكي', type: 'number', required: true },
        { name: 'statementDate', label: 'تاريخ الكشف البنكي', type: 'date', required: true },
        { name: 'statementEndingBalance', label: 'رصيد نهاية الكشف', type: 'number', required: true },
        { name: 'bookEndingBalance', label: 'رصيد نهاية الدفتر', type: 'number', required: true }
    ];

    const editFields: FieldConfig[] = [
        { name: 'statementDate', label: 'تاريخ الكشف البنكي', type: 'date' },
        { name: 'statementEndingBalance', label: 'رصيد نهاية الكشف', type: 'number' },
        { name: 'bookEndingBalance', label: 'رصيد نهاية الدفتر', type: 'number' }
    ];

    return (
        <div className="p-6">
            <GlassCard>
                <div className="flex justify-between items-center mb-6">
                    <h1 className="text-2xl font-bold text-white">تسوية البنك</h1>
                    <button
                        onClick={() => setShowCreateModal(true)}
                        className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 transition-colors"
                    >
                        إضافة تسوية جديدة
                    </button>
                </div>

                <DataGrid
                    data={reconciliations}
                    columns={columns}
                    isLoading={loading}
                    onEdit={(reconciliation) => {
                        setSelectedReconciliation(reconciliation);
                        setShowEditModal(true);
                    }}
                    onDelete={(reconciliation) => handleDelete(reconciliation.id)}
                />
            </GlassCard>

            {/* Create Modal */}
            <Modal
                isOpen={showCreateModal}
                onClose={() => setShowCreateModal(false)}
                title="إضافة تسوية بنكية جديدة"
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
                    setSelectedReconciliation(null);
                }}
                title="تعديل التسوية البنكية"
            >
                <EntityForm
                    fields={editFields}
                    initialData={selectedReconciliation}
                    onSubmit={handleUpdate}
                    onCancel={() => {
                        setShowEditModal(false);
                        setSelectedReconciliation(null);
                    }}
                    submitLabel="تحديث"
                />
            </Modal>
        </div>
    );
};

export default BankReconciliation;

import React, { useState, useEffect } from 'react';
import inventoryService, {
    type InventoryBatchDto,
    type CreateInventoryBatchDto,
    type UpdateInventoryBatchDto
} from '../services/inventoryService';
import { DataGrid } from '../components/DataGrid';
import type { Column } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm } from '../components/EntityForm';
import type { FieldConfig } from '../components/EntityForm';
import { GlassCard } from '../components/GlassCard';

const InventoryBatches: React.FC = () => {
    const [batches, setBatches] = useState<InventoryBatchDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedBatch, setSelectedBatch] = useState<InventoryBatchDto | null>(null);
    const [showCreateModal, setShowCreateModal] = useState(false);
    const [showEditModal, setShowEditModal] = useState(false);
    const [showExpiredModal, setShowExpiredModal] = useState(false);
    const [showExpiringModal, setShowExpiringModal] = useState(false);
    const [expiredBatches, setExpiredBatches] = useState<InventoryBatchDto[]>([]);
    const [expiringBatches, setExpiringBatches] = useState<InventoryBatchDto[]>([]);

    useEffect(() => {
        loadBatches();
    }, []);

    const loadBatches = async () => {
        try {
            setLoading(true);
            const data = await inventoryService.getAllBatches();
            setBatches(data);
        } catch (error) {
            console.error('Error loading batches:', error);
        } finally {
            setLoading(false);
        }
    };


    const loadExpiringBatches = async () => {
        try {
            const data = await inventoryService.getExpiringBatches();
            setExpiringBatches(data);
            setShowExpiringModal(true);
        } catch (error) {
            console.error('Error loading expiring batches:', error);
        }
    };

    const handleCreate = async (data: CreateInventoryBatchDto) => {
        try {
            await inventoryService.createBatch(data);
            setShowCreateModal(false);
            loadBatches();
        } catch (error) {
            console.error('Error creating batch:', error);
        }
    };

    const handleUpdate = async (data: UpdateInventoryBatchDto) => {
        if (!selectedBatch) return;
        try {
            await inventoryService.updateBatch(selectedBatch.id, data);
            setShowEditModal(false);
            setSelectedBatch(null);
            loadBatches();
        } catch (error) {
            console.error('Error updating batch:', error);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('هل أنت متأكد من حذف هذه الدفعة؟')) {
            try {
                await inventoryService.deleteBatch(id);
                loadBatches();
            } catch (error) {
                console.error('Error deleting batch:', error);
            }
        }
    };

    const columns: Column<InventoryBatchDto>[] = [
        { header: 'الرقم', accessor: (item: InventoryBatchDto) => item.id },
        { header: 'اسم الصنف', accessor: (item: InventoryBatchDto) => item.itemName },
        { header: 'رقم الدفعة', accessor: (item: InventoryBatchDto) => item.batchNumber },
        { header: 'الكمية', accessor: (item: InventoryBatchDto) => item.quantity },
        { header: 'تكلفة الوحدة', accessor: (item: InventoryBatchDto) => item.unitCost.toFixed(2) },
        {
            header: 'تاريخ الانتهاء',
            accessor: (item: InventoryBatchDto) => new Date(item.expiryDate).toLocaleDateString('ar-SA')
        },
        {
            header: 'منتهية',
            accessor: (item: InventoryBatchDto) => item.isExpired ? 'نعم' : 'لا'
        },
        {
            header: 'الأيام المتبقية',
            accessor: (item: InventoryBatchDto) => item.daysUntilExpiry <= 0 ? 'منتهية' : item.daysUntilExpiry.toString()
        }
    ];

    const createFields = [
        { name: 'inventoryItemId', label: 'رقم الصنف', type: 'number' as const, required: true },
        { name: 'batchNumber', label: 'رقم الدفعة', type: 'text' as const, required: true },
        { name: 'expiryDate', label: 'تاريخ الانتهاء', type: 'date' as const, required: true },
        { name: 'manufacturingDate', label: 'تاريخ التصنيع', type: 'date' as const, required: true },
        { name: 'quantity', label: 'الكمية', type: 'number' as const, required: true },
        { name: 'unitCost', label: 'تكلفة الوحدة', type: 'number' as const, required: true },
        { name: 'supplierBatch', label: 'دفعة المورد', type: 'text' as const }
    ];

    const editFields = [
        { name: 'batchNumber', label: 'رقم الدفعة', type: 'text' as const },
        { name: 'expiryDate', label: 'تاريخ الانتهاء', type: 'date' as const },
        { name: 'manufacturingDate', label: 'تاريخ التصنيع', type: 'date' as const },
        { name: 'quantity', label: 'الكمية', type: 'number' as const },
        { name: 'unitCost', label: 'تكلفة الوحدة', type: 'number' as const },
        { name: 'supplierBatch', label: 'دفعة المورد', type: 'text' as const }
    ];

    return (
        <div className="p-6">
            <GlassCard>
                <div className="flex justify-between items-center mb-6">
                    <h1 className="text-2xl font-bold text-white">إدارة دفعات المخزون</h1>
                    <div className="flex gap-2">
                        <button
                            onClick={() => setShowExpiredModal(true)}
                            className="px-4 py-2 bg-red-600 text-white rounded hover:bg-red-700 transition-colors"
                        >
                            الدفعات المنتهية
                        </button>
                        <button
                            onClick={() => loadExpiringBatches()}
                            className="px-4 py-2 bg-yellow-600 text-white rounded hover:bg-yellow-700 transition-colors"
                        >
                            الدفعات القريبة من الانتهاء
                        </button>
                        <button
                            onClick={() => setShowCreateModal(true)}
                            className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 transition-colors"
                        >
                            إضافة دفعة جديدة
                        </button>
                    </div>
                </div>

                <DataGrid
                    data={batches}
                    columns={columns}
                    isLoading={loading}
                    onEdit={(batch: InventoryBatchDto) => {
                        setSelectedBatch(batch);
                        setShowEditModal(true);
                    }}
                    onDelete={(batch: InventoryBatchDto) => handleDelete(batch.id)}
                />
            </GlassCard>

            {/* Create Modal */}
            <Modal
                isOpen={showCreateModal}
                onClose={() => setShowCreateModal(false)}
                title="إضافة دفعة جديدة"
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
                    setSelectedBatch(null);
                }}
                title="تعديل الدفعة"
            >
                <EntityForm
                    fields={editFields}
                    initialData={selectedBatch}
                    onSubmit={handleUpdate}
                    onCancel={() => {
                        setShowEditModal(false);
                        setSelectedBatch(null);
                    }}
                    submitLabel="تحديث"
                />
            </Modal>

            {/* Expired Batches Modal */}
            <Modal
                isOpen={showExpiredModal}
                onClose={() => setShowExpiredModal(false)}
                title="الدفعات المنتهية"
                maxWidth="2xl"
            >
                <DataGrid
                    data={expiredBatches}
                    columns={columns}
                    isLoading={false}
                />
            </Modal>

            {/* Expiring Batches Modal */}
            <Modal
                isOpen={showExpiringModal}
                onClose={() => setShowExpiringModal(false)}
                title="الدفعات القريبة من الانتهاء"
                maxWidth="2xl"
            >
                <DataGrid
                    data={expiringBatches}
                    columns={columns}
                    isLoading={false}
                />
            </Modal>
        </div>
    );
};

export default InventoryBatches;




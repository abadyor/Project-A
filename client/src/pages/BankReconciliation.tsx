import React, { useState, useEffect } from 'react';
import { bankReconciliationService, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto, BankReconciliationItemDto, CreateBankReconciliationItemDto, UpdateBankReconciliationItemDto } from '../services/bankingService';
import DataGrid from '../components/DataGrid';
import Modal from '../components/Modal';
import EntityForm from '../components/EntityForm';
import GlassCard from '../components/GlassCard';

const BankReconciliation: React.FC = () => {
    const [reconciliations, setReconciliations] = useState<BankReconciliationDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedReconciliation, setSelectedReconciliation] = useState<BankReconciliationDto | null>(null);
    const [reconciliationItems, setReconciliationItems] = useState<BankReconciliationItemDto[]>([]);
    const [showCreateModal, setShowCreateModal] = useState(false);
    const [showEditModal, setShowEditModal] = useState(false);
    const [showItemsModal, setShowItemsModal] = useState(false);
    const [showAddItemModal, setShowAddItemModal] = useState(false);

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

    const loadReconciliationItems = async (reconciliationId: number) => {
        try {
            const items = await bankReconciliationService.getItems(reconciliationId);
            setReconciliationItems(items);
        } catch (error) {
            console.error('Error loading reconciliation items:', error);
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

    const handleComplete = async (id: number) => {
        if (window.confirm('هل أنت متأكد من إتمام التسوية؟')) {
            try {
                await bankReconciliationService.completeReconciliation(id);
                loadReconciliations();
            } catch (error) {
                console.error('Error completing reconciliation:', error);
            }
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

    const handleAddItem = async (data: CreateBankReconciliationItemDto) => {
        try {
            await bankReconciliationService.addItem(data);
            setShowAddItemModal(false);
            if (selectedReconciliation) {
                loadReconciliationItems(selectedReconciliation.id);
            }
        } catch (error) {
            console.error('Error adding reconciliation item:', error);
        }
    };

    const handleMatchItem = async (itemId: number, reference: string) => {
        try {
            await bankReconciliationService.matchItem(itemId, reference);
            if (selectedReconciliation) {
                loadReconciliationItems(selectedReconciliation.id);
            }
        } catch (error) {
            console.error('Error matching item:', error);
        }
    };

    const columns = [
        { key: 'id', title: 'الرقم', width: 80 },
        { key: 'accountNumber', title: 'رقم الحساب', width: 120 },
        { key: 'statementDate', title: 'تاريخ الكشف', width: 120, format: (value: string) => new Date(value).toLocaleDateString('ar-SA') },
        { key: 'statementEndingBalance', title: 'رصيد الكشف', width: 120, format: (value: number) => value.toFixed(2) },
        { key: 'bookEndingBalance', title: 'رصيد الدفتر', width: 120, format: (value: number) => value.toFixed(2) },
        { key: 'difference', title: 'الفرق', width: 100, format: (value: number) => value.toFixed(2) },
        { key: 'status', title: 'الحالة', width: 100 },
        { key: 'reconciledDate', title: 'تاريخ التسوية', width: 120, format: (value: string) => value ? new Date(value).toLocaleDateString('ar-SA') : '' }
    ];

    const itemColumns = [
        { key: 'id', title: 'الرقم', width: 80 },
        { key: 'transactionType', title: 'نوع العملية', width: 120 },
        { key: 'transactionDate', title: 'تاريخ العملية', width: 120, format: (value: string) => new Date(value).toLocaleDateString('ar-SA') },
        { key: 'amount', title: 'المبلغ', width: 100, format: (value: number) => value.toFixed(2) },
        { key: 'description', title: 'الوصف', width: 150 },
        { key: 'isMatched', title: 'مطابق', width: 80, render: (value: boolean) => value ? 'نعم' : 'لا' },
        { key: 'matchedWith', title: 'مطابق مع', width: 120 }
    ];

    const createFields = [
        { name: 'bankAccountId', label: 'رقم الحساب البنكي', type: 'number', required: true },
        { name: 'statementDate', label: 'تاريخ الكشف البنكي', type: 'date', required: true },
        { name: 'statementEndingBalance', label: 'رصيد نهاية الكشف', type: 'number', step: '0.01', required: true },
        { name: 'bookEndingBalance', label: 'رصيد نهاية الدفتر', type: 'number', step: '0.01', required: true }
    ];

    const editFields = [
        { name: 'statementDate', label: 'تاريخ الكشف البنكي', type: 'date' },
        { name: 'statementEndingBalance', label: 'رصيد نهاية الكشف', type: 'number', step: '0.01' },
        { name: 'bookEndingBalance', label: 'رصيد نهاية الدفتر', type: 'number', step: '0.01' }
    ];

    const itemFields = [
        { name: 'reconciliationId', label: 'رقم التسوية', type: 'number', required: true },
        { name: 'transactionType', label: 'نوع العملية', type: 'select', options: [
            { value: 'Deposit', label: 'إيداع' },
            { value: 'Withdrawal', label: 'سحب' },
            { value: 'JournalEntry', label: 'قيد يومية' }
        ], required: true },
        { name: 'transactionDate', label: 'تاريخ العملية', type: 'date', required: true },
        { name: 'amount', label: 'المبلغ', type: 'number', step: '0.01', required: true },
        { name: 'description', label: 'الوصف', type: 'text' },
        { name: 'referenceNumber', label: 'رقم المرجع', type: 'text' }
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
                    loading={loading}
                    onEdit={(reconciliation) => {
                        setSelectedReconciliation(reconciliation);
                        setShowEditModal(true);
                    }}
                    onDelete={(reconciliation) => handleDelete(reconciliation.id)}
                    customActions={(reconciliation) => (
                        <div className="flex gap-2">
                            <button
                                onClick={() => {
                                    setSelectedReconciliation(reconciliation);
                                    loadReconciliationItems(reconciliation.id);
                                    setShowItemsModal(true);
                                }}
                                className="px-3 py-1 bg-green-600 text-white rounded hover:bg-green-700 transition-colors text-sm"
                            >
                                العناصر
                            </button>
                            {reconciliation.status === 'Open' && (
                                <button
                                    onClick={() => handleComplete(reconciliation.id)}
                                    className="px-3 py-1 bg-purple-600 text-white rounded hover:bg-purple-700 transition-colors text-sm"
                                >
                                    إتمام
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

            {/* Items Modal */}
            <Modal
                isOpen={showItemsModal}
                onClose={() => {
                    setShowItemsModal(false);
                    setSelectedReconciliation(null);
                    setReconciliationItems([]);
                }}
                title={`عناصر التسوية - ${selectedReconciliation?.id}`}
                size="large"
            >
                <div className="mb-4">
                    <button
                        onClick={() => setShowAddItemModal(true)}
                        className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700 transition-colors"
                    >
                        إضافة عنصر
                    </button>
                </div>

                <DataGrid
                    data={reconciliationItems}
                    columns={itemColumns}
                    loading={false}
                    customActions={(item) => (
                        <div className="flex gap-2">
                            {!item.isMatched && (
                                <button
                                    onClick={() => handleMatchItem(item.id, `Manual-${item.id}`)}
                                    className="px-3 py-1 bg-blue-600 text-white rounded hover:bg-blue-700 transition-colors text-sm"
                                >
                                    مطابقة
                                </button>
                            )}
                        </div>
                    )}
                />
            </Modal>

            {/* Add Item Modal */}
            <Modal
                isOpen={showAddItemModal}
                onClose={() => setShowAddItemModal(false)}
                title="إضافة عنصر تسوية"
            >
                <EntityForm
                    fields={itemFields.map(field =>
                        field.name === 'reconciliationId'
                            ? { ...field, value: selectedReconciliation?.id }
                            : field
                    )}
                    onSubmit={handleAddItem}
                    onCancel={() => setShowAddItemModal(false)}
                    submitLabel="إضافة"
                />
            </Modal>
        </div>
    );
};

export default BankReconciliation;





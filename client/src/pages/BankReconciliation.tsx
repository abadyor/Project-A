import React, { useState, useEffect } from 'react';
import { Calculator, CheckCircle, FileText } from 'lucide-react';
import { EntityForm } from '../components/EntityForm';
import { Modal } from '../components/Modal';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';

interface BankReconciliation {
  id: number;
  bankAccountId: number;
  statementDate: string;
  statementBalance: number;
  bookBalance: number;
  reconciledBalance: number;
  status: string;
  notes?: string;
  createdBy?: string;
  createdAt?: string;
}

const BankReconciliation: React.FC = () => {
  const [reconciliations, setReconciliations] = useState<BankReconciliation[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [selectedReconciliation, setSelectedReconciliation] = useState<BankReconciliation | null>(null);

  useEffect(() => {
    loadReconciliations();
  }, []);

  const loadReconciliations = async () => {
    try {
      setLoading(true);
      // TODO: Replace with actual API call
      // const data = await bankReconciliationApi.getAll();
      // setReconciliations(data);

      // Mock data for now
      setReconciliations([
        {
          id: 1,
          bankAccountId: 1,
          statementDate: '2024-01-15',
          statementBalance: 50000,
          bookBalance: 48000,
          reconciledBalance: 50000,
          status: 'Completed',
          notes: 'تم التسوية بنجاح',
          createdBy: 'admin',
          createdAt: '2024-01-16'
        }
      ]);
    } catch (error) {
      console.error('Error loading reconciliations:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = async (data: Record<string, unknown>) => {
    try {
      // TODO: Implement API call
      console.log('Creating reconciliation:', data);
      setShowForm(false);
      loadReconciliations();
    } catch (error) {
      console.error('Error creating reconciliation:', error);
      throw error;
    }
  };

  const handleReconcile = async (reconciliation: BankReconciliation) => {
    try {
      // TODO: Implement reconciliation logic
      console.log('Reconciling:', reconciliation);
      alert('تم التسوية بنجاح');
      loadReconciliations();
    } catch (error) {
      console.error('Error reconciling:', error);
    }
  };

  const columns = [
    {
      header: 'تاريخ الكشف',
      accessor: (item: BankReconciliation) => new Date(item.statementDate).toLocaleDateString('ar-SA'),
      sortable: true
    },
    {
      header: 'رصيد الكشف',
      accessor: (item: BankReconciliation) => item.statementBalance.toLocaleString(),
      type: 'currency' as const
    },
    {
      header: 'رصيد الدفتر',
      accessor: (item: BankReconciliation) => item.bookBalance.toLocaleString(),
      type: 'currency' as const
    },
    {
      header: 'الفرق',
      accessor: (item: BankReconciliation) => (item.statementBalance - item.bookBalance).toLocaleString(),
      type: 'currency' as const
    },
    {
      header: 'الحالة',
      accessor: (item: BankReconciliation) => (
        <span className={`px-2 py-1 rounded-full text-xs font-medium ${
          item.status === 'Completed' ? 'bg-green-100 text-green-700' :
          item.status === 'InProgress' ? 'bg-yellow-100 text-yellow-700' :
          'bg-red-100 text-red-700'
        }`}>
          {item.status === 'Completed' ? 'مكتملة' :
           item.status === 'InProgress' ? 'قيد التنفيذ' : 'معلقة'}
        </span>
      ),
    },
    {
      header: 'الإجراءات',
      accessor: (item: BankReconciliation) => (
        <div className="flex gap-2">
          <button
            onClick={() => setSelectedReconciliation(item)}
            className="p-1 text-blue-600 rounded hover:bg-blue-50"
            title="عرض التفاصيل"
          >
            <FileText size={16} />
          </button>
          {item.status !== 'Completed' && (
            <button
              onClick={() => handleReconcile(item)}
              className="p-1 text-green-600 rounded hover:bg-green-50"
              title="تسوية"
            >
              <CheckCircle size={16} />
            </button>
          )}
        </div>
      ),
    }
  ];

  const formFields = [
    {
      name: 'bankAccountId',
      label: 'الحساب البنكي',
      type: 'number' as const,
      required: true
    },
    {
      name: 'statementDate',
      label: 'تاريخ الكشف البنكي',
      type: 'date' as const,
      required: true
    },
    {
      name: 'statementBalance',
      label: 'رصيد الكشف البنكي',
      type: 'number' as const,
      required: true
    },
    {
      name: 'bookBalance',
      label: 'رصيد الدفتر',
      type: 'number' as const,
      required: true
    },
    {
      name: 'notes',
      label: 'ملاحظات',
      type: 'textarea' as const
    }
  ];

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="w-12 h-12 border-b-2 border-blue-600 rounded-full animate-spin"></div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">التسوية البنكية</h1>
          <p className="text-gray-600">مطابقة رصيد البنك مع رصيد الدفتر</p>
        </div>
        <button
          onClick={() => setShowForm(true)}
          className="flex items-center gap-2 px-4 py-2 text-white transition-colors bg-blue-600 rounded-lg hover:bg-blue-700"
        >
          <Calculator size={20} />
          تسوية جديدة
        </button>
      </div>

      <GlassCard>
        <DataGrid
          data={reconciliations}
          columns={columns}
        />
      </GlassCard>

      {/* نموذج إضافة تسوية */}
      <Modal
        isOpen={showForm}
        onClose={() => setShowForm(false)}
        title="إضافة تسوية بنكية جديدة"
      >
        <EntityForm
          fields={formFields}
          onSubmit={handleCreate}
          onCancel={() => setShowForm(false)}
        />
      </Modal>

      {/* عرض التفاصيل */}
      <Modal
        isOpen={!!selectedReconciliation}
        onClose={() => setSelectedReconciliation(null)}
        title="تفاصيل التسوية البنكية"
      >
        {selectedReconciliation && (
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-gray-700">تاريخ الكشف</label>
                <p className="text-sm text-gray-900">
                  {new Date(selectedReconciliation.statementDate).toLocaleDateString('ar-SA')}
                </p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">الحالة</label>
                <p className="text-sm text-gray-900">{selectedReconciliation.status}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">رصيد الكشف</label>
                <p className="text-sm text-gray-900">{selectedReconciliation.statementBalance.toLocaleString()}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">رصيد الدفتر</label>
                <p className="text-sm text-gray-900">{selectedReconciliation.bookBalance.toLocaleString()}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">الفرق</label>
                <p className="text-sm text-gray-900">
                  {(selectedReconciliation.statementBalance - selectedReconciliation.bookBalance).toLocaleString()}
                </p>
              </div>
            </div>

            {selectedReconciliation.notes && (
              <div>
                <label className="block text-sm font-medium text-gray-700">ملاحظات</label>
                <p className="text-sm text-gray-900">{selectedReconciliation.notes}</p>
              </div>
            )}
          </div>
        )}
      </Modal>
    </div>
  );
};

export default BankReconciliation;

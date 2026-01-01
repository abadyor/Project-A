import React, { useState, useEffect } from 'react';
import { BookOpen, Plus, FileText } from 'lucide-react';
import { EntityForm } from '../components/EntityForm';
import { Modal } from '../components/Modal';
import { GlassCard } from '../components/GlassCard';
import { DataGrid } from '../components/DataGrid';

interface GeneralJournal {
  id: number;
  journalNumber: string;
  journalDate: string;
  companyId: number;
  description?: string;
  totalDebit: number;
  totalCredit: number;
  type: string;
  status: string;
  posted: boolean;
  createdBy?: string;
  createdAt?: string;
}

const GeneralJournal: React.FC = () => {
  const [journals, setJournals] = useState<GeneralJournal[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [selectedJournal, setSelectedJournal] = useState<GeneralJournal | null>(null);

  useEffect(() => {
    loadJournals();
  }, []);

  const loadJournals = async () => {
    try {
      setLoading(true);
      // TODO: Replace with actual API call
      // const data = await generalJournalApi.getAll();
      // setJournals(data);

      // Mock data for now
      setJournals([
        {
          id: 1,
          journalNumber: 'JV-001',
          journalDate: '2024-01-15',
          companyId: 1,
          description: 'قيد تجريبي',
          totalDebit: 1000,
          totalCredit: 1000,
          type: 'General',
          status: 'Draft',
          posted: false,
          createdBy: 'admin',
          createdAt: '2024-01-15'
        }
      ]);
    } catch (error) {
      console.error('Error loading journals:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = async (data: Record<string, unknown>) => {
    try {
      // TODO: Implement API call
      console.log('Creating journal:', data);
      setShowForm(false);
      loadJournals();
    } catch (error) {
      console.error('Error creating journal:', error);
      throw error;
    }
  };

  const handlePost = async (journal: GeneralJournal) => {
    try {
      // TODO: Implement posting logic
      console.log('Posting journal:', journal);
      alert('تم ترحيل اليومية بنجاح');
      loadJournals();
    } catch (error) {
      console.error('Error posting journal:', error);
    }
  };

  const columns = [
    {
      header: 'رقم اليومية',
      accessor: (item: GeneralJournal) => item.journalNumber,
      sortable: true
    },
    {
      header: 'التاريخ',
      accessor: (item: GeneralJournal) => new Date(item.journalDate).toLocaleDateString('ar-SA'),
      sortable: true
    },
    {
      header: 'النوع',
      accessor: (item: GeneralJournal) => item.type,
    },
    {
      header: 'إجمالي المدين',
      accessor: (item: GeneralJournal) => item.totalDebit.toLocaleString(),
      type: 'currency' as const
    },
    {
      header: 'إجمالي الدائن',
      accessor: (item: GeneralJournal) => item.totalCredit.toLocaleString(),
      type: 'currency' as const
    },
    {
      header: 'الحالة',
      accessor: (item: GeneralJournal) => (
        <span className={`px-2 py-1 rounded-full text-xs font-medium ${
          item.posted ? 'bg-green-100 text-green-700' :
          item.status === 'Draft' ? 'bg-yellow-100 text-yellow-700' :
          'bg-red-100 text-red-700'
        }`}>
          {item.posted ? 'مرحلة' : item.status === 'Draft' ? 'مسودة' : 'معلقة'}
        </span>
      ),
    },
    {
      header: 'الإجراءات',
      accessor: (item: GeneralJournal) => (
        <div className="flex gap-2">
          <button
            onClick={() => setSelectedJournal(item)}
            className="p-1 text-blue-600 rounded hover:bg-blue-50"
            title="عرض التفاصيل"
          >
            <FileText size={16} />
          </button>
          {!item.posted && (
            <button
              onClick={() => handlePost(item)}
              className="p-1 text-green-600 rounded hover:bg-green-50"
              title="ترحيل"
            >
              <BookOpen size={16} />
            </button>
          )}
        </div>
      ),
    }
  ];

  const formFields = [
    {
      name: 'journalNumber',
      label: 'رقم اليومية',
      type: 'text' as const,
      required: true,
      placeholder: 'JV-001'
    },
    {
      name: 'journalDate',
      label: 'تاريخ اليومية',
      type: 'date' as const,
      required: true
    },
    {
      name: 'companyId',
      label: 'الشركة',
      type: 'number' as const,
      required: true
    },
    {
      name: 'description',
      label: 'الوصف',
      type: 'textarea' as const
    },
    {
      name: 'type',
      label: 'نوع اليومية',
      type: 'select' as const,
      required: true,
      options: [
        { value: 'General', label: 'يومية عامة' },
        { value: 'Adjustment', label: 'يومية تسوية' },
        { value: 'Closing', label: 'يومية إقفال' },
        { value: 'Opening', label: 'يومية افتتاح' }
      ]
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
          <h1 className="text-2xl font-bold text-gray-900">اليوميات المحاسبية</h1>
          <p className="text-gray-600">إدارة اليوميات والقيود المحاسبية</p>
        </div>
        <button
          onClick={() => setShowForm(true)}
          className="flex items-center gap-2 px-4 py-2 text-white transition-colors bg-blue-600 rounded-lg hover:bg-blue-700"
        >
          <Plus size={20} />
          يومية جديدة
        </button>
      </div>

      <GlassCard>
        <DataGrid
          data={journals}
          columns={columns}
        />
      </GlassCard>

      {/* نموذج إضافة يومية */}
      <Modal
        isOpen={showForm}
        onClose={() => setShowForm(false)}
        title="إضافة يومية جديدة"
      >
        <EntityForm
          fields={formFields}
          onSubmit={handleCreate}
          onCancel={() => setShowForm(false)}
        />
      </Modal>

      {/* عرض التفاصيل */}
      <Modal
        isOpen={!!selectedJournal}
        onClose={() => setSelectedJournal(null)}
        title="تفاصيل اليومية"
      >
        {selectedJournal && (
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-gray-700">رقم اليومية</label>
                <p className="text-sm text-gray-900">{selectedJournal.journalNumber}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">التاريخ</label>
                <p className="text-sm text-gray-900">
                  {new Date(selectedJournal.journalDate).toLocaleDateString('ar-SA')}
                </p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">النوع</label>
                <p className="text-sm text-gray-900">{selectedJournal.type}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">الحالة</label>
                <p className="text-sm text-gray-900">{selectedJournal.status}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">إجمالي المدين</label>
                <p className="text-sm text-gray-900">{selectedJournal.totalDebit.toLocaleString()}</p>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700">إجمالي الدائن</label>
                <p className="text-sm text-gray-900">{selectedJournal.totalCredit.toLocaleString()}</p>
              </div>
            </div>

            {selectedJournal.description && (
              <div>
                <label className="block text-sm font-medium text-gray-700">الوصف</label>
                <p className="text-sm text-gray-900">{selectedJournal.description}</p>
              </div>
            )}
          </div>
        )}
      </Modal>
    </div>
  );
};

export default GeneralJournal;
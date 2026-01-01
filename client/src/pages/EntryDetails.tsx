import React from 'react';
import { EntityForm } from '../components/EntityForm';

const EntryDetails: React.FC = () => {
  const formFields = [
    {
      name: 'journalId',
      label: 'رقم اليومية',
      type: 'number' as const,
      required: true
    },
    {
      name: 'accountId',
      label: 'الحساب',
      type: 'number' as const,
      required: true
    },
    {
      name: 'debitAmount',
      label: 'مبلغ المدين',
      type: 'number' as const,
      required: true
    },
    {
      name: 'creditAmount',
      label: 'مبلغ الدائن',
      type: 'number' as const,
      required: true
    },
    {
      name: 'description',
      label: 'الوصف',
      type: 'textarea' as const
    },
    {
      name: 'costCenterId',
      label: 'مركز التكلفة',
      type: 'number' as const
    },
    {
      name: 'projectId',
      label: 'المشروع',
      type: 'number' as const
    },
    {
      name: 'customerId',
      label: 'العميل',
      type: 'number' as const
    },
    {
      name: 'supplierId',
      label: 'المورد',
      type: 'number' as const
    },
    {
      name: 'taxAmount',
      label: 'مبلغ الضريبة',
      type: 'number' as const
    },
    {
      name: 'referenceNumber',
      label: 'رقم المرجع',
      type: 'text' as const
    }
  ];

  const handleSubmit = async (data: any) => {
    console.log('Submitting entry detail:', data);
    // TODO: Implement API call
  };

  return (
    <div className="max-w-4xl p-6 mx-auto">
      <div className="mb-8">
        <h1 className="mb-2 text-3xl font-bold text-gray-900">تفاصيل القيد المحاسبي</h1>
        <p className="text-gray-600">إدخال تفاصيل القيد المحاسبي</p>
      </div>

      <div className="p-6 bg-white border border-gray-200 rounded-lg shadow-sm">
        <EntityForm
          fields={formFields}
          onSubmit={handleSubmit}
          onCancel={() => console.log('Cancelled')}
        />
      </div>
    </div>
  );
};

export default EntryDetails;
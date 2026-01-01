import axios from '../lib/axios';

export interface EntryDetail {
    id: number;
    journalId: number;
    journalNumber: string;
    accountId: number;
    accountCode: string;
    accountNameAR: string;
    debitAmount: number;
    creditAmount: number;
    description?: string;
    costCenterId?: number;
    costCenterName?: string;
    projectId?: number;
    projectName?: string;
    customerId?: number;
    customerName?: string;
    supplierId?: number;
    supplierName?: string;
    taxAmount: number;
    referenceNumber?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateEntryDetailDto {
    journalId: number;
    accountId: number;
    debitAmount: number;
    creditAmount: number;
    description?: string;
    costCenterId?: number;
    projectId?: number;
    customerId?: number;
    supplierId?: number;
    taxAmount: number;
    referenceNumber?: string;
}

export interface UpdateEntryDetailDto {
    debitAmount: number;
    creditAmount: number;
    description?: string;
    costCenterId?: number;
    projectId?: number;
    customerId?: number;
    supplierId?: number;
    taxAmount: number;
    referenceNumber?: string;
}

const entryDetailApi = {
    // جلب جميع تفاصيل القيود
    getAll: async (): Promise<EntryDetail[]> => {
        const response = await axios.get('/EntryDetail');
        return response.data;
    },

    // جلب تفصيل محدد
    getById: async (id: number): Promise<EntryDetail> => {
        const response = await axios.get(`/EntryDetail/${id}`);
        return response.data;
    },

    // جلب تفاصيل يومية محددة
    getByJournal: async (journalId: number): Promise<EntryDetail[]> => {
        const response = await axios.get(`/EntryDetail/journal/${journalId}`);
        return response.data;
    },

    // جلب تفاصيل حساب محدد
    getByAccount: async (accountId: number, startDate?: string, endDate?: string): Promise<EntryDetail[]> => {
        const params = new URLSearchParams();
        if (startDate) params.append('startDate', startDate);
        if (endDate) params.append('endDate', endDate);

        const response = await axios.get(`/EntryDetail/account/${accountId}?${params.toString()}`);
        return response.data;
    },

    // جلب رصيد حساب
    getAccountBalance: async (accountId: number, asOfDate: string): Promise<{ balance: number }> => {
        const response = await axios.get(`/EntryDetail/account/${accountId}/balance`, {
            params: { asOfDate }
        });
        return response.data;
    },

    // إنشاء تفصيل جديد
    create: async (data: CreateEntryDetailDto): Promise<EntryDetail> => {
        const response = await axios.post('/EntryDetail', data);
        return response.data;
    },

    // إنشاء دفعة من التفاصيل
    createBatch: async (entries: CreateEntryDetailDto[]): Promise<EntryDetail[]> => {
        const response = await axios.post('/EntryDetail/batch', entries);
        return response.data;
    },

    // تحديث تفصيل
    update: async (id: number, data: UpdateEntryDetailDto): Promise<EntryDetail> => {
        const response = await axios.put(`/EntryDetail/${id}`, data);
        return response.data;
    },

    // تحديث دفعة من التفاصيل
    updateBatch: async (entries: UpdateEntryDetailDto[]): Promise<void> => {
        await axios.put('/EntryDetail/batch', entries);
    },

    // حذف تفصيل
    delete: async (id: number): Promise<void> => {
        await axios.delete(`/EntryDetail/${id}`);
    },

    // التحقق من صحة تفاصيل اليومية
    validate: async (journalId: number): Promise<{ isValid: boolean }> => {
        const response = await axios.post(`/EntryDetail/validate/${journalId}`);
        return response.data;
    },

    // التحقق من توازن المدين والدائن
    validateBalance: async (journalId: number): Promise<{ isBalanced: boolean }> => {
        const response = await axios.post(`/EntryDetail/validate-balance/${journalId}`);
        return response.data;
    }
};

export { entryDetailApi };
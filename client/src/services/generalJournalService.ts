import axios from '../lib/axios';

export interface GeneralJournal {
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
    postedBy?: string;
    postedDate?: string;
    createdBy?: string;
    createdAt?: string;
    entryDetails?: EntryDetail[];
}

export interface EntryDetail {
    id: number;
    accountId: number;
    accountCode: string;
    accountNameAR: string;
    debitAmount: number;
    creditAmount: number;
    description?: string;
    projectId?: number;
    costCenterId?: number;
}

export interface CreateGeneralJournalDto {
    journalNumber: string;
    journalDate: string;
    companyId: number;
    description?: string;
    type: string;
    entryDetails: CreateEntryDetailDto[];
}

export interface CreateEntryDetailDto {
    accountId: number;
    debitAmount: number;
    creditAmount: number;
    description?: string;
    projectId?: number;
    costCenterId?: number;
}

export interface UpdateGeneralJournalDto extends CreateGeneralJournalDto {
    id: number;
}

const generalJournalApi = {
    // جلب جميع اليوميات
    getAll: async (): Promise<GeneralJournal[]> => {
        const response = await axios.get('/GeneralJournals');
        return response.data;
    },

    // جلب يومية محددة
    getById: async (id: number): Promise<GeneralJournal> => {
        const response = await axios.get(`/GeneralJournals/${id}`);
        return response.data;
    },

    // إنشاء يومية جديدة
    create: async (data: CreateGeneralJournalDto): Promise<GeneralJournal> => {
        const response = await axios.post('/GeneralJournals', data);
        return response.data;
    },

    // تحديث يومية
    update: async (id: number, data: UpdateGeneralJournalDto): Promise<GeneralJournal> => {
        const response = await axios.put(`/GeneralJournals/${id}`, data);
        return response.data;
    },

    // حذف يومية
    delete: async (id: number): Promise<void> => {
        await axios.delete(`/GeneralJournals/${id}`);
    },

    // ترحيل يومية
    post: async (id: number): Promise<GeneralJournal> => {
        const response = await axios.post(`/GeneralJournals/${id}/post`);
        return response.data;
    },

    // إلغاء ترحيل يومية
    unpost: async (id: number): Promise<GeneralJournal> => {
        const response = await axios.post(`/GeneralJournals/${id}/unpost`);
        return response.data;
    },

    // جلب اليوميات حسب التاريخ
    getByDateRange: async (startDate: string, endDate: string): Promise<GeneralJournal[]> => {
        const response = await axios.get(`/GeneralJournals/date-range`, {
            params: { startDate, endDate }
        });
        return response.data;
    },

    // جلب اليوميات حسب الشركة
    getByCompany: async (companyId: number): Promise<GeneralJournal[]> => {
        const response = await axios.get(`/GeneralJournals/company/${companyId}`);
        return response.data;
    },

    // التحقق من توازن اليومية
    validateBalance: async (id: number): Promise<{ isBalanced: boolean; difference: number }> => {
        const response = await axios.post(`/GeneralJournals/${id}/validate-balance`);
        return response.data;
    }
};

export { generalJournalApi };
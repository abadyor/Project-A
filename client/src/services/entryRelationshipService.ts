import axios from '../lib/axios';

export interface EntryRelationship {
    id: number;
    sourceEntryId: number;
    targetEntryId: number;
    relationshipType: string;
    description?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateEntryRelationshipDto {
    sourceEntryId: number;
    targetEntryId: number;
    relationshipType: string;
    description?: string;
}

export interface UpdateEntryRelationshipDto {
    relationshipType: string;
    description?: string;
}

const entryRelationshipApi = {
    // جلب جميع علاقات القيود
    getAll: async (): Promise<EntryRelationship[]> => {
        const response = await axios.get('/EntryRelationship');
        return response.data;
    },

    // جلب علاقة محددة
    getById: async (id: number): Promise<EntryRelationship> => {
        const response = await axios.get(`/EntryRelationship/${id}`);
        return response.data;
    },

    // جلب علاقات قيد مصدر محدد
    getBySourceEntry: async (sourceEntryId: number): Promise<EntryRelationship[]> => {
        const response = await axios.get(`/EntryRelationship/source/${sourceEntryId}`);
        return response.data;
    },

    // جلب علاقات قيد هدف محدد
    getByTargetEntry: async (targetEntryId: number): Promise<EntryRelationship[]> => {
        const response = await axios.get(`/EntryRelationship/target/${targetEntryId}`);
        return response.data;
    },

    // جلب علاقات حسب نوع العلاقة
    getByRelationshipType: async (relationshipType: string): Promise<EntryRelationship[]> => {
        const response = await axios.get(`/EntryRelationship/type/${relationshipType}`);
        return response.data;
    },

    // إنشاء علاقة جديدة
    create: async (data: CreateEntryRelationshipDto): Promise<EntryRelationship> => {
        const response = await axios.post('/EntryRelationship', data);
        return response.data;
    },

    // تحديث علاقة
    update: async (id: number, data: UpdateEntryRelationshipDto): Promise<EntryRelationship> => {
        const response = await axios.put(`/EntryRelationship/${id}`, data);
        return response.data;
    },

    // حذف علاقة
    delete: async (id: number): Promise<void> => {
        await axios.delete(`/EntryRelationship/${id}`);
    },

    // التحقق من وجود علاقة
    exists: async (sourceEntryId: number, targetEntryId: number, relationshipType: string): Promise<{ exists: boolean }> => {
        const response = await axios.post('/EntryRelationship/exists', {
            sourceEntryId,
            targetEntryId,
            relationshipType
        });
        return response.data;
    }
};

export { entryRelationshipApi };
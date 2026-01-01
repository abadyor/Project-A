import api from '../lib/axios';

export interface BaseEntity {
    id: number;
}

export class GenericService<T extends BaseEntity, TCreate, TUpdate> {
    protected endpoint: string;

    constructor(endpoint: string) {
        this.endpoint = endpoint;
    }

    getAll = async (): Promise<T[]> => {
        const response = await api.get<T[]>(this.endpoint);
        return response.data;
    };

    getById = async (id: number): Promise<T> => {
        const response = await api.get<T>(`${this.endpoint}/${id}`);
        return response.data;
    };

    create = async (data: TCreate): Promise<T> => {
        const response = await api.post<T>(this.endpoint, data);
        return response.data;
    };

    update = async (id: number, data: TUpdate): Promise<void> => {
        await api.put(`${this.endpoint}/${id}`, data);
    };

    delete = async (id: number): Promise<void> => {
        await api.delete(`${this.endpoint}/${id}`);
    };

    getAllCustom = async (path: string): Promise<any[]> => {
        const response = await api.get<any[]>(path);
        return response.data;
    };
}

import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// --- Types ---
export const PeriodStatus = { Open: 0, Closed: 1 } as const;
export type PeriodStatusNum = typeof PeriodStatus[keyof typeof PeriodStatus];

export const SettlementStatus = { Pending: 0, Completed: 1, Cancelled: 2 } as const;
export type SettlementStatusNum = typeof SettlementStatus[keyof typeof SettlementStatus];

export interface FinancialPeriod extends BaseEntity {
    periodName: string;
    startDate: string;
    endDate: string;
    periodStatus: PeriodStatusNum;
    companyId: number;
}

export interface CreateFinancialPeriodDto {
    periodName: string;
    startDate: string;
    endDate: string;
    companyId: number;
}

export interface UpdateFinancialPeriodDto {
    periodName: string;
    startDate: string;
    endDate: string;
    periodStatus: PeriodStatusNum;
    companyId: number;
}

// Closing Entry
export interface ClosingEntry extends BaseEntity {
    periodId: number;
    closingDate: string;
    closingJournalId?: number;
    closingType: number;
}

export interface CreateClosingEntryDto {
    periodId: number;
    closingDate: string;
    closingType: number;
}

export interface UpdateClosingEntryDto extends CreateClosingEntryDto {
    closingJournalId?: number;
}

// Settlement
export interface IntercompanySettlement extends BaseEntity {
    settlementNumber: string;
    fromCompanyId: number;
    toCompanyId: number;
    settlementDate: string;
    settlementAmount: number;
    settlementType: number;
    description?: string;
    settlementStatus: SettlementStatusNum;
    journalId?: number;
}

export interface CreateSettlementDto {
    settlementNumber: string;
    fromCompanyId: number;
    toCompanyId: number;
    settlementDate: string;
    settlementAmount: number;
    settlementType: number;
    description?: string;
}

export interface UpdateSettlementDto extends CreateSettlementDto {
    settlementStatus: SettlementStatusNum;
    journalId?: number;
}

// --- Service ---
class FinanceService extends GenericService<FinancialPeriod, CreateFinancialPeriodDto, UpdateFinancialPeriodDto> {
    constructor() {
        super('/Finance/periods'); // Base for periods, custom paths for others
    }

    // Periods
    // Standard CRUD from GenericService works for Periods because base endpoint is /Finance/periods (careful: FinanceController uses /Finance/periods for create, but /Finance for base? No, controller route is [Route("api/[controller]")])
    // FinanceController route is /api/Finance
    // Endpoints: GET /api/Finance/periods, POST /api/Finance/periods
    // Base generic service assumes /api/Endpoint. 
    // If I pass '/Finance', generic getAll calls /Finance. Controller expects /Finance/periods for GetAll.
    // GenericService logic: api.get(this.endpoint).
    // So I should define separate services or override methods.

    // Better strategy: Separate classes or method overrides.

    // Period Methods overrides to match controller route structure
    getAllPeriods = async (): Promise<FinancialPeriod[]> => {
        const response = await api.get<FinancialPeriod[]>('/Finance/periods');
        return response.data;
    }

    getPeriodById = async (id: number): Promise<FinancialPeriod> => {
        const response = await api.get<FinancialPeriod>(`/Finance/periods/${id}`);
        return response.data;
    }

    createPeriod = async (data: CreateFinancialPeriodDto): Promise<FinancialPeriod> => {
        const response = await api.post<FinancialPeriod>('/Finance/periods', data);
        return response.data;
    }

    updatePeriod = async (id: number, data: UpdateFinancialPeriodDto): Promise<void> => {
        await api.put(`/Finance/periods/${id}`, data);
    }

    deletePeriod = async (id: number): Promise<void> => {
        await api.delete(`/Finance/periods/${id}`);
    }

    // Closing Entries
    getAllClosingEntries = async (): Promise<ClosingEntry[]> => {
        const response = await api.get<ClosingEntry[]>('/Finance/closing-entries');
        return response.data;
    }

    createClosingEntry = async (data: any): Promise<ClosingEntry> => { // Logic usually involves 'ClosePeriod' endpoint
        const response = await api.post<ClosingEntry>('/Finance/periods/close', data);
        return response.data;
    }

    // Settlements
    getAllSettlements = async (): Promise<IntercompanySettlement[]> => {
        const response = await api.get<IntercompanySettlement[]>('/Finance/settlements');
        return response.data;
    }

    createSettlement = async (data: CreateSettlementDto): Promise<IntercompanySettlement> => {
        const response = await api.post<IntercompanySettlement>('/Finance/settlements', data);
        return response.data;
    }

    updateSettlement = async (id: number, data: UpdateSettlementDto): Promise<void> => {
        await api.put(`/Finance/settlements/${id}`, data);
    }

    deleteSettlement = async (id: number): Promise<void> => {
        await api.delete(`/Finance/settlements/${id}`);
    }
}

export default new FinanceService();

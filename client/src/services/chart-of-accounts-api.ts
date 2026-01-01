import apiClient from '../lib/axios';

// Types
export interface ChartOfAccount {
  id: number;
  accountCode: string;
  accountName: string;
  accountNameAR: string;
  accountNameEN?: string;
  type: number;
  accountNature: number;
  parentAccountId?: number;
  companyId: number;
  level: number;
  isActive: boolean;
  taxable: boolean;
  currentBalance: number;
}

export interface CreateChartOfAccount {
  accountCode: string;
  accountNameAR: string;
  accountNameEN?: string;
  type: number;
  accountNature: number;
  parentAccountId?: number;
  companyId: number;
  taxable?: boolean;
}

export interface UpdateChartOfAccount {
  accountCode?: string;
  accountNameAR?: string;
  accountNameEN?: string;
  type?: number;
  accountNature?: number;
  parentAccountId?: number;
  companyId?: number;
  taxable?: boolean;
  isActive?: boolean;
}

// Chart of Accounts Service
export const chartOfAccountsService = {
  getAll: async (): Promise<ChartOfAccount[]> => {
    const response = await apiClient.get<ChartOfAccount[]>('/ChartOfAccounts');
    return response.data;
  },
  getById: async (id: number): Promise<ChartOfAccount> => {
    const response = await apiClient.get<ChartOfAccount>(`/ChartOfAccounts/${id}`);
    return response.data;
  },
  create: async (data: CreateChartOfAccount): Promise<ChartOfAccount> => {
    const response = await apiClient.post<ChartOfAccount>('/ChartOfAccounts', data);
    return response.data;
  },
  update: async (id: number, data: UpdateChartOfAccount): Promise<void> => {
    await apiClient.put(`/ChartOfAccounts/${id}`, data);
  },
  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/ChartOfAccounts/${id}`);
  },
};

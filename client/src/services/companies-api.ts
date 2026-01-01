// Companies API Service for Next.js Integration
import api from '../lib/axios';

// Types
export interface Company {
  id: number;
  companyName: string;
  companyNameAR: string;
  companyNameEN?: string;
  taxNumber: string;
  commercialRegister?: string;
  address: string;
  city: string;
  phone: string;
  email?: string;
  currencyCode: string;
  fiscalYearStart: string;
  type: number;
  parentCompanyId?: number;
  isActive: boolean;
}

export interface CreateCompany {
  companyName: string;
  companyNameAR: string;
  companyNameEN?: string;
  taxNumber: string;
  commercialRegister?: string;
  address: string;
  city: string;
  phone: string;
  email?: string;
  currencyCode: string;
  fiscalYearStart: string;
  type: number;
  parentCompanyId?: number;
}

export interface UpdateCompany extends Partial<CreateCompany> {
  isActive?: boolean;
}

// Companies Service
export const companiesService = {
  getAll: () => api.get<Company[]>('/Companies'),
  getById: (id: number) => api.get<Company>(`/Companies/${id}`),
  create: (data: CreateCompany) => api.post<Company>('/Companies', data),
  update: (id: number, data: UpdateCompany) => api.put(`/Companies/${id}`, data),
  delete: (id: number) => api.delete(`/Companies/${id}`),
};

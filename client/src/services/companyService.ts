import { GenericService, type BaseEntity } from './genericService';

// Types matching backend
export const CompanyType = {
    Holding: 0,
    Subsidiary: 1,
    Branch: 2
} as const;

export type CompanyTypeNum = typeof CompanyType[keyof typeof CompanyType];

export interface Company extends BaseEntity {
    companyName: string;
    companyNameEN?: string;
    taxNumber: string;
    commercialRegister?: string;
    city: string;
    address: string;
    phone: string;
    email?: string;
    currencyCode: string; // Default 'LYD'
    fiscalYearStart: string;
    type: CompanyTypeNum;
    isActive: boolean;
    parentCompanyId?: number;
    parentCompanyName?: string;
}

export interface CreateCompanyDto {
    companyName: string;
    companyNameEN?: string;
    taxNumber: string;
    commercialRegister?: string;
    city: string;
    address: string;
    phone: string;
    email?: string;
    currencyCode: string;
    fiscalYearStart: string;
    type: CompanyTypeNum;
    parentCompanyId?: number;
}

export interface UpdateCompanyDto extends CreateCompanyDto {
    id: number;
    isActive: boolean;
}

class CompanyService extends GenericService<Company, CreateCompanyDto, UpdateCompanyDto> {
    constructor() {
        super('/Companies');
    }
}

export default new CompanyService();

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
    companyNameAR: string;
    companyNameEN?: string;
    taxNumber: string;
    commercialRegister?: string;
    address: string;
    city: string;
    phone: string;
    email: string;
    currencyCode: string;
    fiscalYearStart: string;
    type: number;
    parentCompanyId?: number;
    isActive: boolean;
    createdAt: string;
    createdBy?: string;
}

export interface CreateCompanyDto {
    companyName: string;
    companyNameAR: string;
    companyNameEN?: string;
    taxNumber: string;
    commercialRegister?: string;
    address: string;
    city: string;
    phone: string;
    email: string;
    currencyCode: string;
    fiscalYearStart: string;
    type: number;
    parentCompanyId?: number;
}

export interface UpdateCompanyDto extends Partial<CreateCompanyDto> {
    id: number;
    isActive?: boolean;
}

class CompanyService extends GenericService<Company, CreateCompanyDto, UpdateCompanyDto> {
    constructor() {
        super('/Companies');
    }
}

export default new CompanyService();

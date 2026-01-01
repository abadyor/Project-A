import { GenericService, type BaseEntity } from './genericService';

export const CustomerType = {
    Individual: 0,
    Company: 1,
    Government: 2,
    Foreign: 3
} as const;

export type CustomerTypeNum = typeof CustomerType[keyof typeof CustomerType];

export interface Customer extends BaseEntity {
    customerCode: string;
    customerName: string;
    customerNameAR: string;
    customerType: CustomerTypeNum;
    taxNumber?: string;
    taxCardNumber?: string;
    commercialRegister?: string;
    address?: string;
    city?: string;
    phone?: string;
    email?: string;
    companyId: number;
    creditLimit: number;
    currentBalance: number;
    isActive: boolean;
}

export interface CreateCustomerDto {
    customerCode: string;
    customerName: string;
    customerNameAR: string;
    customerType: CustomerTypeNum;
    taxNumber?: string;
    city?: string;
    phone?: string;
    companyId: number;
    creditLimit: number;
}

export interface UpdateCustomerDto extends CreateCustomerDto {
    id: number;
    isActive: boolean;
}

class CustomerService extends GenericService<Customer, CreateCustomerDto, UpdateCustomerDto> {
    constructor() {
        super('/Customers');
    }
}

export default new CustomerService();

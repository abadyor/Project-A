import { GenericService, type BaseEntity } from './genericService';

export const SupplierType = {
  Local: 0,
  International: 1,
  Government: 2
} as const;

export type SupplierTypeNum = typeof SupplierType[keyof typeof SupplierType];

export interface Supplier extends BaseEntity {
  supplierCode: string;
  supplierName: string;
  supplierNameAR: string;
  supplierType: SupplierTypeNum;
  taxNumber?: string;
  taxCardNumber?: string;
  commercialRegister?: string;
  address?: string;
  city?: string;
  phone?: string;
  email?: string;
  bankDetails?: string;
  companyId: number;
  currentBalance: number;
  isActive: boolean;
}

export interface CreateSupplierDto {
  supplierCode: string;
  supplierName: string;
  supplierNameAR: string;
  supplierType: SupplierTypeNum;
  taxNumber?: string;
  companyId: number;
}

export interface UpdateSupplierDto extends CreateSupplierDto {
  id: number;
  isActive: boolean;
}

class SupplierService extends GenericService<Supplier, CreateSupplierDto, UpdateSupplierDto> {
  constructor() {
    super('/Suppliers');
  }
}

export default new SupplierService();

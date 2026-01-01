import { GenericService, type BaseEntity } from './genericService';

export const SupplierType = {
  Corporate: 0,
  Individual: 1
} as const;

export type SupplierTypeNum = typeof SupplierType[keyof typeof SupplierType];

export interface Supplier extends BaseEntity {
  supplierCode: string;
  supplierName: string;
  supplierType: SupplierTypeNum;
  taxNumber?: string;
  companyId: number;
  currentBalance: number;
  isActive: boolean;
}

export interface CreateSupplierDto {
  supplierCode: string;
  supplierName: string;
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

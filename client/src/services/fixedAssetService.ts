import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// Enums
export const AssetStatus = {
    Active: 0,
    UnderMaintenance: 1,
    Sold: 2,
    Scrapped: 3,
    Disposed: 4
} as const;
export type AssetStatusNum = typeof AssetStatus[keyof typeof AssetStatus];

export const AssetType = {
    Building: 0,
    Vehicle: 1,
    Equipment: 2,
    Furniture: 3,
    Computer: 4,
    Machinery: 5
} as const;
export type AssetTypeNum = typeof AssetType[keyof typeof AssetType];

export const DepreciationMethod = {
    StraightLine: 0,
    DecliningBalance: 1
} as const;
export type DepreciationMethodNum = typeof DepreciationMethod[keyof typeof DepreciationMethod];

// Interfaces
export interface FixedAsset extends BaseEntity {
    assetCode: string;
    assetNameAR: string;
    assetNameEN?: string;
    assetType: AssetTypeNum;
    purchaseDate: string;
    purchaseCost: number;
    salvageValue: number;
    usefulLife: number;
    depreciationMethod: DepreciationMethodNum;
    currentBookValue: number;
    companyId: number;
    costCenterId?: number;
    projectId?: number;
    location?: string;
    status: AssetStatusNum;
    isActive: boolean;
}

export interface CreateFixedAssetDto {
    assetCode: string;
    assetNameAR: string;
    assetNameEN?: string;
    assetType: AssetTypeNum;
    purchaseDate: string;
    purchaseCost: number;
    salvageValue: number;
    usefulLife: number;
    depreciationMethod: DepreciationMethodNum;
    companyId: number;
    costCenterId?: number;
    projectId?: number;
    location?: string;
}

export interface UpdateFixedAssetDto {
    assetNameAR: string;
    assetNameEN?: string;
    salvageValue: number;
    usefulLife: number;
    depreciationMethod: DepreciationMethodNum;
    costCenterId?: number;
    projectId?: number;
    location?: string;
}

export interface AssetDepreciationDto {
    id: number;
    assetId: number;
    depreciationDate: string;
    depreciationAmount: number;
    accumulatedDepreciation: number;
    journalId?: number;
}

class FixedAssetService extends GenericService<FixedAsset, CreateFixedAssetDto, UpdateFixedAssetDto> {
    constructor() {
        super('/FixedAssets');
    }

    // عمليات إدارة الأصول
    async transfer(id: number, newCostCenterId: number) {
        return api.post(`${this.endpoint}/${id}/transfer`, { newCostCenterId });
    }

    async maintenance(id: number, notes: string) {
        return api.post(`${this.endpoint}/${id}/maintenance`, { notes });
    }

    async dispose(id: number, reason: string) {
        return api.post(`${this.endpoint}/${id}/dispose`, { reason });
    }

    async sell(id: number, salePrice: number) {
        return api.post(`${this.endpoint}/${id}/sell`, { salePrice });
    }

    async calculateDepreciation(id: number, calculationDate: string) {
        return api.post(`${this.endpoint}/${id}/calculate-depreciation`, { calculationDate });
    }

    async getDetails(id: number) {
        return api.get(`${this.endpoint}/${id}/details`);
    }

    async getDepreciationHistory(id: number) {
        return api.get(`${this.endpoint}/${id}/depreciation-history`);
    }

    async generatePurchaseJournal(id: number) {
        return api.post(`${this.endpoint}/${id}/generate-purchase-journal`);
    }

    async generateDepreciationJournal(id: number, depreciationDate: string, depreciationAmount: number) {
        return api.post(`${this.endpoint}/${id}/generate-depreciation-journal`, {
            depreciationDate,
            depreciationAmount
        });
    }
}

const fixedAssetService = new FixedAssetService();
export default fixedAssetService;
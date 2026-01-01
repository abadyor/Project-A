import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// Enums
export const InventoryStatus = {
    Active: 0,
    Inactive: 1,
    Discontinued: 2,
    OutOfStock: 3
} as const;
export type InventoryStatusNum = typeof InventoryStatus[keyof typeof InventoryStatus];

export const ItemType = {
    Material: 0,
    Equipment: 1,
    Consumable: 2,
    SparePart: 3,
    Tool: 4
} as const;
export type ItemTypeNum = typeof ItemType[keyof typeof ItemType];

export const InventoryTransactionType = {
    Purchase: 0,
    Sale: 1,
    Return: 2,
    Adjustment: 3,
    Transfer: 4,
    Consumption: 5
} as const;
export type InventoryTransactionTypeNum = typeof InventoryTransactionType[keyof typeof InventoryTransactionType];

// Interfaces
export interface InventoryItem extends BaseEntity {
    itemCode: string;
    itemNameAR: string;
    itemNameEN?: string;
    itemType: ItemTypeNum;
    unitOfMeasure: string;
    unitCost: number;
    sellingPrice: number;
    minStockLevel: number;
    maxStockLevel: number;
    currentStock: number;
    companyId: number;
    status: InventoryStatusNum;
    isActive: boolean;
}

export interface CreateInventoryItemDto {
    itemCode: string;
    itemNameAR: string;
    itemNameEN?: string;
    itemType: ItemTypeNum;
    unitOfMeasure: string;
    unitCost: number;
    sellingPrice: number;
    minStockLevel: number;
    maxStockLevel: number;
    companyId: number;
}

export interface UpdateInventoryItemDto {
    itemNameAR?: string;
    itemNameEN?: string;
    itemType?: ItemTypeNum;
    unitOfMeasure?: string;
    unitCost?: number;
    sellingPrice?: number;
    minStockLevel?: number;
    maxStockLevel?: number;
    status?: InventoryStatusNum;
}
export interface InventoryTransactionDto {
    id?: number;
    itemId?: number;
    transactionDate: string;
    transactionType?: InventoryTransactionTypeNum;
    quantity: number;
    unitCost?: number;
    totalCost?: number;
    referenceType?: string;
    referenceId?: number;
    projectId?: number;
    warehouseId?: number;
}

// Inventory Batch Interfaces
export interface InventoryBatchDto {
    id: number;
    inventoryItemId: number;
    itemName?: string;
    batchNumber: string;
    expiryDate: string;
    manufacturingDate: string;
    quantity: number;
    unitCost: number;
    supplierBatch: string;
    isExpired: boolean;
    daysUntilExpiry: number;
    createdAt: string;
    createdBy?: string;
}

export interface CreateInventoryBatchDto {
    inventoryItemId: number;
    batchNumber: string;
    expiryDate: string;
    manufacturingDate: string;
    quantity: number;
    unitCost: number;
    supplierBatch: string;
}

export interface UpdateInventoryBatchDto {
    batchNumber?: string;
    expiryDate?: string;
    manufacturingDate?: string;
    quantity?: number;
    unitCost?: number;
    supplierBatch?: string;
}

// Inventory Cost Layer Interfaces
export interface InventoryCostLayerDto {
    id: number;
    inventoryItemId: number;
    itemName?: string;
    quantity: number;
    unitCost: number;
    remainingQuantity: number;
    transactionDate: string;
    costMethod: string;
    totalCost: number;
    costPerUnit: number;
    createdAt: string;
    createdBy?: string;
}

export interface CreateInventoryCostLayerDto {
    inventoryItemId: number;
    quantity: number;
    unitCost: number;
    remainingQuantity: number;
    transactionDate: string;
    costMethod: string;
}

export interface UpdateInventoryCostLayerDto {
    quantity?: number;
    unitCost?: number;
    remainingQuantity?: number;
    transactionDate?: string;
    costMethod?: string;
}

class InventoryService extends GenericService<InventoryItem, CreateInventoryItemDto, UpdateInventoryItemDto> {
    constructor() {
        super('/Inventory');
    }

    // ÚãáíÇÊ ÅÏÇÑÉ ÇáãÎÒæä
    // Ø¹Ù…Ù„ÙŠØ§Øª Ø¥Ø¯Ø§Ø±Ø© Ø§Ù„Ù…Ø®Ø²ÙˆÙ†
    async addStock(id: number, transactionDto: InventoryTransactionDto) {
        return api.post(`${this.endpoint}/${id}/add-stock`, transactionDto);
    }
    async removeStock(id: number, transactionDto: InventoryTransactionDto) {
        return api.post(`${this.endpoint}/${id}/remove-stock`, transactionDto);
    }

    // Inventory Batch Methods
    async getAllBatches(): Promise<InventoryBatchDto[]> {
        const response = await api.get(`${this.endpoint}/batches`);
        return response.data;
    }

    async getBatchById(id: number): Promise<InventoryBatchDto> {
        const response = await api.get(`${this.endpoint}/batches/${id}`);
        return response.data;
    }

    async createBatch(dto: CreateInventoryBatchDto): Promise<InventoryBatchDto> {
        const response = await api.post(`${this.endpoint}/batches`, dto);
        return response.data;
    }

    async updateBatch(id: number, dto: UpdateInventoryBatchDto): Promise<void> {
        await api.put(`${this.endpoint}/batches/${id}`, dto);
    }

    async deleteBatch(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/batches/${id}`);
    }

    // Inventory Cost Layer Methods
    async getAllCostLayers(): Promise<InventoryCostLayerDto[]> {
        const response = await api.get(`${this.endpoint}/cost-layers`);
        return response.data;
    }

    async getCostLayerById(id: number): Promise<InventoryCostLayerDto> {
        const response = await api.get(`${this.endpoint}/cost-layers/${id}`);
        return response.data;
    }

    async getCostLayersByItem(itemId: number): Promise<InventoryCostLayerDto[]> {
        const response = await api.get(`${this.endpoint}/items/${itemId}/cost-layers`);
        return response.data;
    }

    async createCostLayer(dto: CreateInventoryCostLayerDto): Promise<InventoryCostLayerDto> {
        const response = await api.post(`${this.endpoint}/cost-layers`, dto);
        return response.data;
    }

    async updateCostLayer(id: number, dto: UpdateInventoryCostLayerDto): Promise<void> {
        await api.put(`${this.endpoint}/cost-layers/${id}`, dto);
    }

    async deleteCostLayer(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/cost-layers/${id}`);
    }

    // Cost Calculations
    async getWeightedAverageCost(itemId: number): Promise<number> {
        const response = await api.get(`${this.endpoint}/items/${itemId}/weighted-average-cost`);
        return response.data;
    }

    async getSlowMovingBatches(daysThreshold: number = 90): Promise<InventoryBatchDto[]> {
        const response = await api.get(`${this.endpoint}/batches/slow-moving?daysThreshold=${daysThreshold}`);
        return response.data;
    }

    async getTotalInventoryValue(): Promise<number> {
        const response = await api.get(`${this.endpoint}/total-value`);
        return response.data;
    }

    async getInventoryValueByCostMethod(): Promise<Record<string, number>> {
        const response = await api.get(`${this.endpoint}/value-by-cost-method`);
        return response.data;
    }

    async getExpiringBatches(): Promise<InventoryBatchDto[]> {
        const response = await api.get(`${this.endpoint}/batches/expiring`);
        return response.data;
    }
}

const inventoryService = new InventoryService();
export default inventoryService;

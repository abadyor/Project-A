import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// Enums
export const SupplierInvoiceStatus = {
    Draft: 0,
    Received: 1,
    PartiallyPaid: 2,
    Paid: 3,
    Overdue: 4,
    Cancelled: 5
} as const;
export type SupplierInvoiceStatusNum = typeof SupplierInvoiceStatus[keyof typeof SupplierInvoiceStatus];

export const SupplierInvoiceType = {
    Purchase: 0,
    Service: 1,
    Contract: 2,
    Expense: 3
} as const;
export type SupplierInvoiceTypeNum = typeof SupplierInvoiceType[keyof typeof SupplierInvoiceType];

// Interfaces
export interface SupplierInvoice extends BaseEntity {
    invoiceNumber: string;
    supplierId: number;
    supplierName: string;
    projectId?: number;
    invoiceDate: string;
    dueDate: string;
    totalAmount: number;
    taxAmount: number;
    discountAmount: number;
    netAmount: number;
    paidAmount: number;
    balanceAmount: number;
    status: SupplierInvoiceStatusNum;
    type: SupplierInvoiceTypeNum;
    paymentTerms?: string;
    journalId?: number;
    companyId: number;
}

export interface CreateSupplierInvoiceDto {
    invoiceNumber: string;
    supplierId: number;
    projectId?: number;
    companyId: number;
    invoiceDate: string;
    dueDate: string;
    totalAmount: number;
    type: SupplierInvoiceTypeNum;
    paymentTerms?: string;
}

export interface UpdateSupplierInvoiceDto extends CreateSupplierInvoiceDto {
    id: number;
}

export interface PaymentRecordDto {
    paymentAmount: number;
    paymentDate: string;
    paymentMethod?: string;
    reference?: string;
    notes?: string;
}

class SupplierInvoiceService extends GenericService<SupplierInvoice, CreateSupplierInvoiceDto, UpdateSupplierInvoiceDto> {
    constructor() {
        super('/SupplierInvoices');
    }

    // عمليات الحالة الجديدة
    async receive(id: number) {
        return api.post(`${this.endpoint}/${id}/receive`);
    }

    async recordPayment(id: number, paymentDto: PaymentRecordDto) {
        return api.post(`${this.endpoint}/${id}/record-payment`, paymentDto);
    }

    async cancel(id: number) {
        return api.post(`${this.endpoint}/${id}/cancel`);
    }

    async markOverdue(id: number) {
        return api.post(`${this.endpoint}/${id}/mark-overdue`);
    }

    async getDetails(id: number) {
        return api.get(`${this.endpoint}/${id}/details`);
    }

    async getPaymentHistory(id: number) {
        return api.get(`${this.endpoint}/${id}/payment-history`);
    }

    async generateJournal(id: number) {
        return api.post(`${this.endpoint}/${id}/generate-journal`);
    }
}

const supplierInvoiceService = new SupplierInvoiceService();
export default supplierInvoiceService;

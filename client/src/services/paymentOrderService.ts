import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// Enums
export const PaymentOrderStatus = {
    Draft: 0,
    PendingApproval: 1,
    Approved: 2,
    Rejected: 3,
    Paid: 4,
    Cancelled: 5
} as const;
export type PaymentOrderStatusNum = typeof PaymentOrderStatus[keyof typeof PaymentOrderStatus];

export const PaymentMethod = {
    Cash: 0,
    Check: 1,
    BankTransfer: 2,
    CreditCard: 3,
    LetterOfCredit: 4
} as const;
export type PaymentMethodNum = typeof PaymentMethod[keyof typeof PaymentMethod];

// Interfaces
export interface PaymentOrder extends BaseEntity {
    orderNumber: string;
    supplierId?: number;
    supplierName?: string;
    customerId?: number;
    customerName?: string;
    companyId: number;
    paymentDate: string;
    paymentMethod: PaymentMethodNum;
    bankAccount?: string;
    totalAmount: number;
    description?: string;
    status: PaymentOrderStatusNum;
    journalId?: number;
}

export interface CreatePaymentOrderDto {
    orderNumber: string;
    supplierId?: number;
    customerId?: number;
    companyId: number;
    paymentDate: string;
    paymentMethod: PaymentMethodNum;
    bankAccount?: string;
    totalAmount: number;
    description?: string;
}

export interface UpdatePaymentOrderDto extends CreatePaymentOrderDto {
    id: number;
}

export interface ApprovalChainDto {
    id: number;
    paymentOrderId: number;
    action: string;
    actionBy: string;
    actionDate: string;
    comments?: string;
}

class PaymentOrderService extends GenericService<PaymentOrder, CreatePaymentOrderDto, UpdatePaymentOrderDto> {
    constructor() {
        super('/PaymentOrders');
    }

    // عمليات سير العمل
    async submitForApproval(id: number) {
        return api.post(`${this.endpoint}/${id}/submit`);
    }

    async approve(id: number) {
        return api.post(`${this.endpoint}/${id}/approve`);
    }

    async reject(id: number) {
        return api.post(`${this.endpoint}/${id}/reject`);
    }

    async executePayment(id: number) {
        return api.post(`${this.endpoint}/${id}/execute`);
    }

    async cancel(id: number) {
        return api.post(`${this.endpoint}/${id}/cancel`);
    }

    async getDetails(id: number) {
        return api.get(`${this.endpoint}/${id}/details`);
    }

    async getApprovalHistory(id: number) {
        return api.get(`${this.endpoint}/${id}/approval-history`);
    }

    async generateJournal(id: number) {
        return api.post(`${this.endpoint}/${id}/generate-journal`);
    }
}

const paymentOrderService = new PaymentOrderService();
export default paymentOrderService;

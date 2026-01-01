import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// --- Types ---
export const PaymentStatus = { Pending: 0, Approved: 1, Rejected: 2, Paid: 3, Void: 4 } as const;
export type PaymentStatusNum = typeof PaymentStatus[keyof typeof PaymentStatus];

export const InvoiceType = { Standard: 0, CreditNote: 1, DebitNote: 2 } as const;
export type InvoiceTypeNum = typeof InvoiceType[keyof typeof InvoiceType];

// Intercompany Invoice
export interface IntercompanyInvoice extends BaseEntity {
    invoiceNumber: string;
    fromCompanyId: number;
    toCompanyId: number;
    invoiceDate: string;
    dueDate: string;
    totalAmount: number;
    currency: string;
    description?: string;
    status: number; // InvoiceStatus
}

export interface CreateIntercompanyInvoiceDto {
    invoiceNumber: string;
    fromCompanyId: number;
    toCompanyId: number;
    invoiceDate: string;
    dueDate: string;
    totalAmount: number;
    currency: string;
    description?: string;
}

export interface UpdateIntercompanyInvoiceDto extends CreateIntercompanyInvoiceDto {
    status: number;
}

// Payment Order
export interface PaymentOrder extends BaseEntity {
    orderNumber: string;
    requestDate: string;
    dueDate: string;
    beneficiaryName: string;
    amount: number;
    currency: string;
    paymentMethod: number; // 0: Transfer, 1: Check, 2: Cash
    companyId: number;
    departmentId?: number;
    requesterId: number;
    status: PaymentStatusNum;
    description?: string;
}

export interface CreatePaymentOrderDto {
    orderNumber: string;
    requestDate: string;
    dueDate: string;
    beneficiaryName: string;
    amount: number;
    currency: string;
    paymentMethod: number;
    companyId: number;
    departmentId?: number;
    requesterId: number;
    description?: string;
}

export interface UpdatePaymentOrderDto extends CreatePaymentOrderDto {
    status: PaymentStatusNum;
}

export interface ApprovalChain extends BaseEntity {
    paymentOrderId: number;
    approverId: number;
    approvalDate?: string;
    status: number; // 0: Pending, 1: Approved, 2: Rejected
    comments?: string;
    stepNumber: number;
}

// --- Service ---
class PaymentService extends GenericService<PaymentOrder, CreatePaymentOrderDto, UpdatePaymentOrderDto> {
    constructor() {
        super('/Payments'); // Route: api/Payments
    }
    // Controller routes are slightly mixed: /api/Payments/orders, /api/Payments/intercompany-invoices

    // Override standard methods or explicitly define
    getAllOrders = async (): Promise<PaymentOrder[]> => {
        const response = await api.get<PaymentOrder[]>('/Payments/orders');
        return response.data;
    }

    getOrderById = async (id: number): Promise<PaymentOrder> => {
        const response = await api.get<PaymentOrder>(`/Payments/orders/${id}`);
        return response.data;
    }

    createOrder = async (data: CreatePaymentOrderDto): Promise<PaymentOrder> => {
        const response = await api.post<PaymentOrder>('/Payments/orders', data);
        return response.data;
    }

    updateOrder = async (id: number, data: UpdatePaymentOrderDto): Promise<void> => {
        await api.put(`/Payments/orders/${id}`, data);
    }

    deleteOrder = async (id: number): Promise<void> => {
        await api.delete(`/Payments/orders/${id}`);
    }

    approveOrder = async (id: number, approverId: number, comments: string): Promise<ApprovalChain> => {
        const response = await api.post<ApprovalChain>(`/Payments/orders/${id}/approve?approverId=${approverId}&comments=${encodeURIComponent(comments)}`);
        return response.data;
    }

    // Intercompany Invoices
    getAllInvoices = async (): Promise<IntercompanyInvoice[]> => {
        const response = await api.get<IntercompanyInvoice[]>('/Payments/intercompany-invoices');
        return response.data;
    }

    getInvoiceById = async (id: number): Promise<IntercompanyInvoice> => {
        const response = await api.get<IntercompanyInvoice>(`/Payments/intercompany-invoices/${id}`);
        return response.data;
    }

    createInvoice = async (data: CreateIntercompanyInvoiceDto): Promise<IntercompanyInvoice> => {
        const response = await api.post<IntercompanyInvoice>('/Payments/intercompany-invoices', data);
        return response.data;
    }

    updateInvoice = async (id: number, data: UpdateIntercompanyInvoiceDto): Promise<void> => {
        await api.put(`/Payments/intercompany-invoices/${id}`, data);
    }

    deleteInvoice = async (id: number): Promise<void> => {
        await api.delete(`/Payments/intercompany-invoices/${id}`);
    }
}

export default new PaymentService();

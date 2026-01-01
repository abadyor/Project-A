import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// --- Enums ---
export const JournalType = {
    General: 0,
    Opening: 1,
    Closing: 2,
    Adjustment: 3,
    Reversal: 4,
    Transfer: 5
} as const;
export type JournalTypeNum = typeof JournalType[keyof typeof JournalType];

export const JournalStatus = {
    Draft: 0,
    Submitted: 1,
    Approved: 2,
    Posted: 3,
    Rejected: 4,
    Cancelled: 5
} as const;
export type JournalStatusNum = typeof JournalStatus[keyof typeof JournalStatus];

export const InvoiceStatus = {
    Draft: 0,
    Issued: 1,
    PartiallyPaid: 2,
    Paid: 3,
    Overdue: 4,
    Cancelled: 5
} as const;
export type InvoiceStatusNum = typeof InvoiceStatus[keyof typeof InvoiceStatus];

export const InvoiceType = {
    Sales: 0,
    Service: 1,
    Contract: 2,
    Progress: 3
} as const;
export type InvoiceTypeNum = typeof InvoiceType[keyof typeof InvoiceType];

export const SupplierInvoiceStatus = {
    Draft: 0,
    Received: 1,
    PartiallyPaid: 2,
    Paid: 3,
    Overdue: 4,
    Cancelled: 5
} as const;
export type SupplierInvoiceStatusNum = typeof SupplierInvoiceStatus[keyof typeof SupplierInvoiceStatus];

export const PaymentMethod = {
    Cash: 0,
    Check: 1,
    BankTransfer: 2,
    CreditCard: 3,
    LetterOfCredit: 4
} as const;
export type PaymentMethodNum = typeof PaymentMethod[keyof typeof PaymentMethod];

export const PaymentOrderStatus = {
    Draft: 0,
    PendingApproval: 1,
    Approved: 2,
    Rejected: 3,
    Paid: 4,
    Cancelled: 5
} as const;
export type PaymentOrderStatusNum = typeof PaymentOrderStatus[keyof typeof PaymentOrderStatus];

export const AssetStatus = {
    Active: 0,
    UnderMaintenance: 1,
    Sold: 2,
    Scrapped: 3,
    Disposed: 4
} as const;
export type AssetStatusNum = typeof AssetStatus[keyof typeof AssetStatus];

export const InventoryStatus = {
    Active: 0,
    Inactive: 1,
    Discontinued: 2,
    OutOfStock: 3
} as const;
export type InventoryStatusNum = typeof InventoryStatus[keyof typeof InventoryStatus];

export const EmployeeStatus = {
    Active: 0,
    Inactive: 1,
    Terminated: 2,
    OnLeave: 3,
    Suspended: 4
} as const;
export type EmployeeStatusNum = typeof EmployeeStatus[keyof typeof EmployeeStatus];

export const PayrollPaymentStatus = {
    Pending: 0,
    Paid: 1,
    OnHold: 2,
    Deducted: 3
} as const;
export type PayrollPaymentStatusNum = typeof PayrollPaymentStatus[keyof typeof PayrollPaymentStatus];

export const BankAccountStatus = {
    Active: 0,
    Inactive: 1,
    Closed: 2,
    Frozen: 3,
    Suspended: 4
} as const;
export type BankAccountStatusNum = typeof BankAccountStatus[keyof typeof BankAccountStatus];

// --- General Journal ---
export interface JournalEntry extends BaseEntity {
    journalNumber: string;
    journalDate: string;
    companyId: number;
    description?: string;
    totalDebit: number;
    totalCredit: number;
    type: JournalTypeNum;
    referenceNumber?: string;
    status: JournalStatusNum;
    posted: boolean;
    postedBy?: string;
    postedDate?: string;
    createdBy?: string;
    createdDate?: string;
    lastModifiedBy?: string;
    lastModifiedDate?: string;
    entryDetails: JournalEntryLine[];
}

export interface JournalEntryLine extends BaseEntity {
    accountId: number;
    accountName: string;
    debitAmount: number;
    creditAmount: number;
    description?: string;
    projectId?: number;
    costCenterId?: number;
}

export interface CreateJournalEntryDto {
    journalNumber: string;
    journalDate: string;
    companyId: number;
    description?: string;
    type: JournalTypeNum;
    referenceNumber?: string;
    entryDetails: CreateJournalEntryLineDto[];
}

export interface CreateJournalEntryLineDto {
    accountId: number;
    debitAmount: number;
    creditAmount: number;
    description?: string;
    projectId?: number;
    costCenterId?: number;
}

export interface UpdateJournalEntryDto extends CreateJournalEntryDto {
    id: number;
}

class JournalEntryService extends GenericService<JournalEntry, CreateJournalEntryDto, UpdateJournalEntryDto> {
    constructor() {
        super('/GeneralJournals'); // Route: api/GeneralJournals
    }

    // عمليات الحالة الجديدة
    async submit(id: number) {
        return api.post(`${this.endpoint}/${id}/submit`);
    }

    async approve(id: number) {
        return api.post(`${this.endpoint}/${id}/approve`);
    }

    async post(id: number) {
        return api.post(`${this.endpoint}/${id}/post`);
    }

    async reject(id: number) {
        return api.post(`${this.endpoint}/${id}/reject`);
    }

    async cancel(id: number) {
        return api.post(`${this.endpoint}/${id}/cancel`);
    }

    async getDetails(id: number) {
        return api.get(`${this.endpoint}/${id}/details`);
    }
}
export const journalEntryService = new JournalEntryService();

// --- Invoices ---
export interface Invoice extends BaseEntity {
    invoiceNumber: string;
    customerId: number;
    customerName: string;
    projectId?: number;
    invoiceDate: string;
    dueDate: string;
    totalAmount: number;
    taxAmount: number;
    discountAmount: number;
    netAmount: number;
    paidAmount: number;
    balanceAmount: number;
    status: InvoiceStatusNum;
    type: InvoiceTypeNum;
}

export interface CreateInvoiceDto {
    invoiceNumber: string;
    customerId: number;
    projectId?: number;
    companyId: number;
    invoiceDate: string;
    dueDate: string;
    totalAmount: number;
    type: InvoiceTypeNum;
    paymentTerms?: string;
}

export interface UpdateInvoiceDto extends CreateInvoiceDto {
    id: number;
    status: InvoiceStatusNum;
}

class InvoiceService extends GenericService<Invoice, CreateInvoiceDto, UpdateInvoiceDto> {
    constructor() {
        super('/CustomerInvoices'); // Route: api/CustomerInvoices
    }
}
export const invoiceService = new InvoiceService();

// --- Payments ---
export interface Payment extends BaseEntity {
    orderNumber: string;
    supplierId?: number;
    customerId?: number;
    companyId: number;
    paymentDate: string;
    paymentMethod: PaymentMethodNum;
    bankAccount?: string;
    totalAmount: number;
    description?: string;
    status: PaymentOrderStatusNum;
    journalId?: number;
}

export interface CreatePaymentDto {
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

export interface UpdatePaymentDto extends CreatePaymentDto {
    id: number;
    status: PaymentOrderStatusNum;
}

class PaymentService extends GenericService<Payment, CreatePaymentDto, UpdatePaymentDto> {
    constructor() {
        super('/PaymentOrders'); // Route: api/PaymentOrders
    }
}
export const paymentService = new PaymentService();

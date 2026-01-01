import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// --- Types ---
export const BankAccountType = {
    Checking: 0,
    Savings: 1,
    FixedDeposit: 2,
    CreditCard: 3
} as const;

export type BankAccountTypeNum = typeof BankAccountType[keyof typeof BankAccountType];

export interface BankAccount extends BaseEntity {
    accountNumber: string;
    bankName: string;
    branchName?: string;
    accountType: BankAccountTypeNum;
    currencyCode: string;
    openingBalance: number;
    currentBalance: number;
    companyId: number;
    isActive: boolean;
}

export interface CreateBankAccountDto {
    accountNumber: string;
    bankName: string;
    branchName?: string;
    accountType: BankAccountTypeNum;
    currencyCode: string;
    openingBalance: number;
    companyId: number;
}

export interface UpdateBankAccountDto extends CreateBankAccountDto {
    id: number;
    isActive: boolean;
}

export interface BankStatement extends BaseEntity {
    bankAccountId: number;
    statementDate: string;
    openingBalance: number;
    closingBalance: number;
    statementFile?: string;
    isReconciled: boolean;
}

export interface CreateBankStatementDto {
    bankAccountId: number;
    statementDate: string;
    openingBalance: number;
    closingBalance: number;
    statementFile?: string;
}

export interface UpdateBankStatementDto extends CreateBankStatementDto {
    isReconciled: boolean;
}

// Bank Reconciliation Interfaces
export interface BankReconciliationDto {
    id: number;
    bankAccountId: number;
    accountNumber?: string;
    statementDate: string;
    statementEndingBalance: number;
    bookEndingBalance: number;
    difference: number;
    status: string;
    reconciledDate?: string;
    reconciledBy?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankReconciliationDto {
    bankAccountId: number;
    statementDate: string;
    statementEndingBalance: number;
    bookEndingBalance: number;
}

export interface UpdateBankReconciliationDto {
    statementDate?: string;
    statementEndingBalance?: number;
    bookEndingBalance?: number;
}

export interface BankReconciliationItemDto {
    id: number;
    bankReconciliationId: number;
    transactionType: string;
    referenceNumber?: string;
    transactionDate: string;
    amount: number;
    description?: string;
    isMatched: boolean;
    matchedDate?: string;
    matchedWith?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankReconciliationItemDto {
    bankReconciliationId: number;
    transactionType: string;
    referenceNumber?: string;
    transactionDate: string;
    amount: number;
    description?: string;
}

export interface UpdateBankReconciliationItemDto {
    transactionType?: string;
    referenceNumber?: string;
    transactionDate?: string;
    amount?: number;
    description?: string;
    isMatched?: boolean;
}

// Bank Statement Import Interfaces
export interface BankStatementImportDto {
    id: number;
    bankAccountId: number;
    accountNumber?: string;
    fileName: string;
    fileType: string;
    importDate: string;
    recordsImported: number;
    recordsMatched: number;
    totalAmount: number;
    status: string;
    importedBy?: string;
    errorDetails?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankStatementImportDto {
    bankAccountId: number;
    fileName: string;
    fileType: string;
}

export interface UpdateBankStatementImportDto {
    fileName?: string;
    fileType?: string;
    status?: string;
    errorDetails?: string;
}

export interface BankStatementTransactionDto {
    id: number;
    bankStatementImportId: number;
    transactionDate: string;
    description: string;
    amount: number;
    transactionType: string;
    reference?: string;
    isMatched: boolean;
    matchedJournalEntryId?: number;
    matchedPaymentOrderId?: number;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankStatementTransactionDto {
    bankStatementImportId: number;
    transactionDate: string;
    description: string;
    amount: number;
    transactionType: string;
    reference?: string;
}

export interface UpdateBankStatementTransactionDto {
    transactionDate?: string;
    description?: string;
    amount?: number;
    transactionType?: string;
    reference?: string;
    isMatched?: boolean;
}

// Payment Batch Interfaces
export const PaymentMethod = {
    Check: 'Check',
    WireTransfer: 'WireTransfer',
    EFT: 'EFT',
    Cash: 'Cash',
    Other: 'Other'
} as const;

export interface PaymentBatchDto {
    id: number;
    batchNumber: string;
    batchDate: string;
    paymentMethod: string;
    totalAmount: number;
    totalPayments: number;
    status: string;
    processedBy?: string;
    processedDate?: string;
    approvedByUserId?: number;
    approvedByUser?: string;
    approvedDate?: string;
    notes?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreatePaymentBatchDto {
    batchNumber: string;
    batchDate: string;
    paymentMethod: string;
    notes?: string;
}

export interface UpdatePaymentBatchDto {
    batchNumber?: string;
    batchDate?: string;
    paymentMethod?: string;
    status?: string;
    notes?: string;
}

export interface PaymentBatchLogDto {
    id: number;
    paymentBatchId: number;
    logDate: string;
    action: string;
    details?: string;
    userId?: string;
    user?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreatePaymentBatchLogDto {
    paymentBatchId: number;
    action: string;
    details?: string;
}

export interface UpdatePaymentBatchLogDto {
    action?: string;
    details?: string;
}

// Bank Integration Interfaces
export interface BankIntegrationDto {
    id: number;
    bankAccountId: number;
    accountNumber?: string;
    bankCode: string;
    integrationType: string;
    apiEndpoint?: string;
    apiKey?: string;
    apiSecret?: string;
    username?: string;
    password?: string;
    isActive: boolean;
    lastSyncDate?: string;
    syncStatus: string;
    lastSyncMessage?: string;
    syncFrequencyMinutes: number;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankIntegrationDto {
    bankAccountId: number;
    bankCode: string;
    integrationType: string;
    apiEndpoint?: string;
    apiKey?: string;
    apiSecret?: string;
    username?: string;
    password?: string;
    syncFrequencyMinutes?: number;
}

export interface UpdateBankIntegrationDto {
    bankCode?: string;
    integrationType?: string;
    apiEndpoint?: string;
    apiKey?: string;
    apiSecret?: string;
    username?: string;
    password?: string;
    isActive?: boolean;
    syncFrequencyMinutes?: number;
}

export interface BankIntegrationLogDto {
    id: number;
    bankIntegrationId: number;
    logDate: string;
    status: string;
    message: string;
    details?: string;
    recordsProcessed: number;
    recordsAdded: number;
    recordsUpdated: number;
    recordsFailed: number;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankIntegrationLogDto {
    bankIntegrationId: number;
    status: string;
    message: string;
    details?: string;
    recordsProcessed: number;
    recordsAdded: number;
    recordsUpdated: number;
    recordsFailed: number;
}

export interface UpdateBankIntegrationLogDto {
    status?: string;
    message?: string;
    details?: string;
    recordsProcessed?: number;
    recordsAdded?: number;
    recordsUpdated?: number;
    recordsFailed?: number;
}

export interface BankApiConfigurationDto {
    id: number;
    bankIntegrationId: number;
    configKey: string;
    configValue: string;
    isSensitive: boolean;
    lastUpdated?: string;
    updatedBy?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBankApiConfigurationDto {
    bankIntegrationId: number;
    configKey: string;
    configValue: string;
    isSensitive?: boolean;
}

export interface UpdateBankApiConfigurationDto {
    configKey?: string;
    configValue?: string;
    isSensitive?: boolean;
}

// --- Services ---

// Bank Account Service
class BankService extends GenericService<BankAccount, CreateBankAccountDto, UpdateBankAccountDto> {
    constructor() {
        super('/BankAccounts');
    }

    // Bank Statements
    async getStatementById(id: number): Promise<BankStatement> {
        const response = await api.get<BankStatement>(`${this.endpoint}/statements/${id}`);
        return response.data;
    }

    async addStatement(data: CreateBankStatementDto): Promise<BankStatement> {
        const response = await api.post<BankStatement>(`${this.endpoint}/statements`, data);
        return response.data;
    }

    async updateStatement(id: number, data: UpdateBankStatementDto): Promise<void> {
        await api.put(`${this.endpoint}/statements/${id}`, data);
    }

    async deleteStatement(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/statements/${id}`);
    }

    async getStatementsByAccount(accountId: number): Promise<BankStatement[]> {
        const response = await api.get<BankStatement[]>(`${this.endpoint}/${accountId}/statements`);
        return response.data;
    }
}

// Bank Reconciliation Service
class BankReconciliationService {
    private endpoint = '/Banking/reconciliations';

    async getAll(): Promise<BankReconciliationDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<BankReconciliationDto> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByAccount(accountId: number): Promise<BankReconciliationDto[]> {
        const response = await api.get(`${this.endpoint}/account/${accountId}`);
        return response.data;
    }

    async create(dto: CreateBankReconciliationDto): Promise<BankReconciliationDto> {
        const response = await api.post(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateBankReconciliationDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async completeReconciliation(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/complete`);
    }

    async getItems(reconciliationId: number): Promise<BankReconciliationItemDto[]> {
        const response = await api.get(`${this.endpoint}/${reconciliationId}/items`);
        return response.data;
    }

    async addItem(dto: CreateBankReconciliationItemDto): Promise<BankReconciliationItemDto> {
        const response = await api.post(`${this.endpoint}/items`, dto);
        return response.data;
    }

    async updateItem(id: number, dto: UpdateBankReconciliationItemDto): Promise<void> {
        await api.put(`${this.endpoint}/items/${id}`, dto);
    }

    async deleteItem(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/items/${id}`);
    }

    async matchItem(itemId: number, reference: string): Promise<void> {
        await api.put(`${this.endpoint}/items/${itemId}/match`, { reference });
    }
}

// Bank Statement Import Service
class BankStatementImportService {
    private endpoint = '/Banking/statement-imports';

    async getAll(): Promise<BankStatementImportDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<BankStatementImportDto> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByAccount(accountId: number): Promise<BankStatementImportDto[]> {
        const response = await api.get(`${this.endpoint}/account/${accountId}`);
        return response.data;
    }

    async create(dto: CreateBankStatementImportDto): Promise<BankStatementImportDto> {
        const response = await api.post(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateBankStatementImportDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async processImport(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/process`);
    }

    async getTransactions(importId: number): Promise<BankStatementTransactionDto[]> {
        const response = await api.get(`${this.endpoint}/${importId}/transactions`);
        return response.data;
    }

    async addTransaction(dto: CreateBankStatementTransactionDto): Promise<BankStatementTransactionDto> {
        const response = await api.post(`${this.endpoint}/transactions`, dto);
        return response.data;
    }

    async updateTransaction(id: number, dto: UpdateBankStatementTransactionDto): Promise<void> {
        await api.put(`${this.endpoint}/transactions/${id}`, dto);
    }

    async deleteTransaction(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/transactions/${id}`);
    }

    async matchTransaction(transactionId: number, journalEntryId?: number, paymentOrderId?: number): Promise<void> {
        await api.put(`${this.endpoint}/transactions/${transactionId}/match`, {
            journalEntryId,
            paymentOrderId
        });
    }
}

// Payment Batch Service
class PaymentBatchService {
    private endpoint = '/Banking/payment-batches';

    async getAll(): Promise<PaymentBatchDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<PaymentBatchDto> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async create(dto: CreatePaymentBatchDto): Promise<PaymentBatchDto> {
        const response = await api.post(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdatePaymentBatchDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async approve(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/approve`);
    }

    async process(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/process`);
    }

    async addPayment(batchId: number, paymentOrderId: number): Promise<void> {
        await api.post(`${this.endpoint}/${batchId}/payments`, { paymentOrderId });
    }

    async removePayment(batchId: number, paymentOrderId: number): Promise<void> {
        await api.delete(`${this.endpoint}/${batchId}/payments/${paymentOrderId}`);
    }

    async getLogs(batchId: number): Promise<PaymentBatchLogDto[]> {
        const response = await api.get(`${this.endpoint}/${batchId}/logs`);
        return response.data;
    }

    async addLog(dto: CreatePaymentBatchLogDto): Promise<PaymentBatchLogDto> {
        const response = await api.post(`${this.endpoint}/logs`, dto);
        return response.data;
    }
}

// Bank Integration Service
class BankIntegrationService {
    private endpoint = '/Banking/integrations';

    async getAll(): Promise<BankIntegrationDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<BankIntegrationDto> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByAccount(accountId: number): Promise<BankIntegrationDto[]> {
        const response = await api.get(`${this.endpoint}/account/${accountId}`);
        return response.data;
    }

    async create(dto: CreateBankIntegrationDto): Promise<BankIntegrationDto> {
        const response = await api.post(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateBankIntegrationDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async testConnection(id: number): Promise<{ success: boolean; message: string }> {
        const response = await api.post(`${this.endpoint}/${id}/test-connection`);
        return response.data;
    }

    async sync(id: number): Promise<void> {
        await api.post(`${this.endpoint}/${id}/sync`);
    }

    async getLogs(integrationId: number): Promise<BankIntegrationLogDto[]> {
        const response = await api.get(`${this.endpoint}/${integrationId}/logs`);
        return response.data;
    }

    async addLog(dto: CreateBankIntegrationLogDto): Promise<BankIntegrationLogDto> {
        const response = await api.post(`${this.endpoint}/logs`, dto);
        return response.data;
    }

    async getConfigurations(integrationId: number): Promise<BankApiConfigurationDto[]> {
        const response = await api.get(`${this.endpoint}/${integrationId}/configurations`);
        return response.data;
    }

    async addConfiguration(dto: CreateBankApiConfigurationDto): Promise<BankApiConfigurationDto> {
        const response = await api.post(`${this.endpoint}/configurations`, dto);
        return response.data;
    }

    async updateConfiguration(id: number, dto: UpdateBankApiConfigurationDto): Promise<void> {
        await api.put(`${this.endpoint}/configurations/${id}`, dto);
    }

    async deleteConfiguration(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/configurations/${id}`);
    }
}

export const bankService = new BankService();
export const bankReconciliationService = new BankReconciliationService();
export const bankStatementImportService = new BankStatementImportService();
export const paymentBatchService = new PaymentBatchService();
export const bankIntegrationService = new BankIntegrationService();

export default bankService;

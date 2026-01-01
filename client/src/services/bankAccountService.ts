import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// Enums
export const BankAccountStatus = {
    Active: 0,
    Inactive: 1,
    Closed: 2,
    Frozen: 3,
    Suspended: 4
} as const;
export type BankAccountStatusNum = typeof BankAccountStatus[keyof typeof BankAccountStatus];

export const BankAccountType = {
    Current: 0,
    Savings: 1,
    Investment: 2,
    LetterOfCredit: 3
} as const;
export type BankAccountTypeNum = typeof BankAccountType[keyof typeof BankAccountType];

// Interfaces
export interface BankAccount extends BaseEntity {
    accountNumber: string;
    bankName: string;
    bankNameAR: string;
    branchName?: string;
    accountType: BankAccountTypeNum;
    currencyCode: string;
    openingBalance: number;
    currentBalance: number;
    companyId: number;
    status: BankAccountStatusNum;
    isActive: boolean;
}

export interface CreateBankAccountDto {
    accountNumber: string;
    bankName: string;
    bankNameAR: string;
    branchName?: string;
    accountType: BankAccountTypeNum;
    currencyCode: string;
    openingBalance: number;
    companyId: number;
}

export interface UpdateBankAccountDto {
    bankName: string;
    branchName?: string;
    accountType: BankAccountTypeNum;
}

export interface BankStatementDto {
    id?: number;
    bankAccountId?: number;
    statementDate: string;
    openingBalance: number;
    closingBalance: number;
    statementFile?: string;
    isReconciled?: boolean;
    reconciledBy?: number;
    reconciledDate?: string;
}

export interface BankTransactionDto {
    id?: number;
    transactionDate: string;
    amount: number;
    description: string;
    reference?: string;
    relatedAccountId?: number;
}

class BankAccountService extends GenericService<BankAccount, CreateBankAccountDto, UpdateBankAccountDto> {
    constructor() {
        super('/BankAccounts');
    }

    // عمليات إدارة الحسابات البنكية
    async deposit(id: number, transactionDto: BankTransactionDto) {
        return api.post(`${this.endpoint}/${id}/deposit`, transactionDto);
    }

    async withdraw(id: number, transactionDto: BankTransactionDto) {
        return api.post(`${this.endpoint}/${id}/withdraw`, transactionDto);
    }

    async transfer(fromAccountId: number, toAccountId: number, transactionDto: BankTransactionDto) {
        return api.post(`${this.endpoint}/transfer`, {
            fromAccountId,
            toAccountId,
            transaction: transactionDto
        });
    }

    async reconcileStatement(accountId: number, statementDto: BankStatementDto) {
        return api.post(`${this.endpoint}/${accountId}/reconcile-statement`, statementDto);
    }

    async close(id: number) {
        return api.post(`${this.endpoint}/${id}/close`);
    }

    async freeze(id: number, reason: string) {
        return api.post(`${this.endpoint}/${id}/freeze`, { reason });
    }

    async unfreeze(id: number) {
        return api.post(`${this.endpoint}/${id}/unfreeze`);
    }

    async suspend(id: number, reason: string) {
        return api.post(`${this.endpoint}/${id}/suspend`, { reason });
    }

    async reactivate(id: number) {
        return api.post(`${this.endpoint}/${id}/reactivate`);
    }

    async getDetails(id: number) {
        return api.get(`${this.endpoint}/${id}/details`);
    }

    async getStatementHistory(accountId: number) {
        return api.get(`${this.endpoint}/${accountId}/statement-history`);
    }

    async getTransactionHistory(accountId: number) {
        return api.get(`${this.endpoint}/${accountId}/transaction-history`);
    }

    // إنشاء القيود المحاسبية
    async generateDepositJournal(transactionId: number) {
        return api.post(`${this.endpoint}/transactions/${transactionId}/generate-deposit-journal`);
    }

    async generateWithdrawalJournal(transactionId: number) {
        return api.post(`${this.endpoint}/transactions/${transactionId}/generate-withdrawal-journal`);
    }
}

const bankAccountService = new BankAccountService();
export default bankAccountService;

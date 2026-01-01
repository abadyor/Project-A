import { GenericService, type BaseEntity } from './genericService';

// Account
export const AccountType = {
    Asset: 0,
    Liability: 1,
    Equity: 2,
    Revenue: 3,
    Expense: 4
} as const;
export type AccountTypeNum = typeof AccountType[keyof typeof AccountType];

export const AccountNature = {
    Debit: 0,
    Credit: 1
} as const;
export type AccountNatureNum = typeof AccountNature[keyof typeof AccountNature];

export interface Account extends BaseEntity {
    accountCode: string;
    accountNameAR: string;
    accountNameEN?: string;
    type: AccountTypeNum;
    accountNature: AccountNatureNum;
    parentAccountId?: number;
    parentAccountName?: string;
    companyId: number;
    level: number;
    isActive: boolean;
    taxable: boolean;
    currentBalance: number;
}
export interface CreateAccountDto {
    accountCode: string;
    accountNameAR: string;
    accountNameEN?: string;
    type: AccountTypeNum;
    accountNature: AccountNatureNum;
    parentAccountId?: number;
    companyId: number;
    taxable: boolean;
}
export interface UpdateAccountDto extends CreateChartOfAccountDto {
    id: number;
    isActive: boolean;
}

// Chart of Account is the same as Account in our context
export interface CreateChartOfAccountDto extends CreateAccountDto { }
export interface UpdateChartOfAccountDto extends UpdateAccountDto { }

class AccountService extends GenericService<Account, CreateAccountDto, UpdateAccountDto> { constructor() { super('/ChartOfAccounts'); } }
export const accountService = new AccountService();

// CostCenter
export const CostCenterType = {
    Department: 0,
    Project: 1,
    Activity: 2,
    Geographic: 3,
    Administrative: 4
} as const;
export type CostCenterTypeNum = typeof CostCenterType[keyof typeof CostCenterType];

export interface CostCenter extends BaseEntity {
    costCenterCode: string;
    costCenterName: string;
    costCenterNameAR: string;
    type: CostCenterTypeNum;
    projectId?: number;
    parentCostCenterId?: number;
    managerId?: number;
    companyId: number;
    budget: number;
    isActive: boolean;
}
export interface CreateCostCenterDto {
    costCenterCode: string;
    costCenterName: string;
    costCenterNameAR: string;
    type: CostCenterTypeNum;
    parentCostCenterId?: number;
    managerId?: number;
    companyId: number;
    budget: number;
}
export interface UpdateCostCenterDto extends CreateCostCenterDto { id: number; isActive: boolean; }
class CostCenterService extends GenericService<CostCenter, CreateCostCenterDto, UpdateCostCenterDto> { constructor() { super('/CostCenters'); } }
export const costCenterService = new CostCenterService();

// Currency
export interface Currency extends BaseEntity {
    code: string;
    name: string;
    symbol: string;
    exchangeRate: number;
    isBaseCurrency: boolean;
}
export interface CreateCurrencyDto {
    code: string;
    name: string;
    symbol: string;
    exchangeRate: number;
    isBaseCurrency: boolean;
}
export interface UpdateCurrencyDto extends CreateCurrencyDto { id: number; }
class CurrencyService extends GenericService<Currency, CreateCurrencyDto, UpdateCurrencyDto> { constructor() { super('/Currencies'); } }
export const currencyService = new CurrencyService();

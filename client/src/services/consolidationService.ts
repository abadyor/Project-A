import api from '../lib/axios';

export interface ConsolidationRun {
    id: number;
    runNumber: string;
    runName: string;
    consolidationType: string;
    periodStartDate: string;
    periodEndDate: string;
    holdingCompanyId: number;
    holdingCompanyName?: string;
    status: string;
    runDate?: string;
    runByUserId?: number;
    runByUserName?: string;
    notes?: string;
    companies: ConsolidationCompany[];
    eliminations: IntercompanyElimination[];
}

export interface ConsolidationCompany {
    id: number;
    consolidationRunId: number;
    companyId: number;
    companyName?: string;
    currencyCode: string;
    exchangeRate: number;
    exchangeRateDate: string;
    isIncluded: boolean;
    processedDate?: string;
}

export interface ConsolidationEntry {
    id: number;
    consolidationRunId: number;
    companyId: number;
    companyName?: string;
    accountId: number;
    accountName?: string;
    accountCode?: string;
    localAmount: number;
    consolidatedAmount: number;
    localCurrency: string;
    consolidatedCurrency: string;
    exchangeRate: number;
    entryDate: string;
    description?: string;
}

export interface IntercompanyElimination {
    id: number;
    consolidationRunId: number;
    fromCompanyId: number;
    fromCompanyName?: string;
    toCompanyId: number;
    toCompanyName?: string;
    accountId: number;
    accountName?: string;
    eliminationAmount: number;
    currency: string;
    description?: string;
    eliminationDate: string;
    sourceInvoiceId?: number;
    sourceSettlementId?: number;
}

export interface CreateConsolidationRun {
    runName: string;
    consolidationType: number | string; // Can be number (enum) or string
    periodStartDate: string;
    periodEndDate: string;
    holdingCompanyId: number;
    companyIds: number[];
    notes?: string;
}

export interface CurrencyRate {
    id: number;
    fromCurrency: string;
    toCurrency: string;
    exchangeRate: number;
    rateDate: string;
    effectiveDate?: string;
    expiryDate?: string;
    source?: string;
    isActive: boolean;
}

export interface CreateCurrencyRate {
    fromCurrency: string;
    toCurrency: string;
    exchangeRate: number;
    rateDate: string;
    effectiveDate?: string;
    expiryDate?: string;
    source?: string;
}

export interface ConsolidatedBalanceSheet {
    consolidationRunId: number;
    asOfDate: string;
    currency: string;
    accounts: ConsolidatedAccountBalance[];
    totalAssets: number;
    totalLiabilities: number;
    totalEquity: number;
}

export interface ConsolidatedIncomeStatement {
    consolidationRunId: number;
    periodStart: string;
    periodEnd: string;
    currency: string;
    revenueAccounts: ConsolidatedAccountBalance[];
    expenseAccounts: ConsolidatedAccountBalance[];
    totalRevenue: number;
    totalExpenses: number;
    netIncome: number;
}

export interface ConsolidatedAccountBalance {
    accountId: number;
    accountCode: string;
    accountName: string;
    consolidatedAmount: number;
    companyBreakdown: CompanyAccountBalance[];
}

export interface CompanyAccountBalance {
    companyId: number;
    companyName: string;
    localAmount: number;
    localCurrency: string;
    consolidatedAmount: number;
    exchangeRate: number;
}

class ConsolidationService {
    private readonly endpoint = '/Consolidation';

    // Consolidation Runs
    createRun = async (data: CreateConsolidationRun): Promise<ConsolidationRun> => {
        // Convert consolidationType to number if it's a string
        const payload = {
            ...data,
            consolidationType: typeof data.consolidationType === 'string' 
                ? parseInt(data.consolidationType) 
                : data.consolidationType
        };
        const response = await api.post<ConsolidationRun>(`${this.endpoint}/runs`, payload);
        return response.data;
    };

    executeConsolidation = async (id: number): Promise<ConsolidationRun> => {
        const response = await api.post<ConsolidationRun>(`${this.endpoint}/runs/${id}/execute`);
        return response.data;
    };

    getAllRuns = async (): Promise<ConsolidationRun[]> => {
        const response = await api.get<ConsolidationRun[]>(`${this.endpoint}/runs`);
        return response.data;
    };

    getRunById = async (id: number): Promise<ConsolidationRun> => {
        const response = await api.get<ConsolidationRun>(`${this.endpoint}/runs/${id}`);
        return response.data;
    };

    // Financial Statements
    getBalanceSheet = async (id: number): Promise<ConsolidatedBalanceSheet> => {
        const response = await api.get<ConsolidatedBalanceSheet>(`${this.endpoint}/runs/${id}/balance-sheet`);
        return response.data;
    };

    getIncomeStatement = async (id: number): Promise<ConsolidatedIncomeStatement> => {
        const response = await api.get<ConsolidatedIncomeStatement>(`${this.endpoint}/runs/${id}/income-statement`);
        return response.data;
    };

    // Currency Rates
    createCurrencyRate = async (data: CreateCurrencyRate): Promise<CurrencyRate> => {
        const response = await api.post<CurrencyRate>(`${this.endpoint}/currency-rates`, data);
        return response.data;
    };

    getExchangeRate = async (fromCurrency: string, toCurrency: string, date: string): Promise<number> => {
        const response = await api.get<number>(
            `${this.endpoint}/exchange-rate?fromCurrency=${fromCurrency}&toCurrency=${toCurrency}&date=${date}`
        );
        return response.data;
    };
}

export default new ConsolidationService();


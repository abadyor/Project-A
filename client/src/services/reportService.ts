import api from '../lib/axios';

// --- Types ---
export interface ReportDefinition {
    id: number;
    reportCode: string;
    reportNameAR: string;
    reportNameEN?: string;
    reportCategory: number;
    reportType: number;
    isActive: boolean;
    // Parameters omitted for brevity
}

export interface ExecuteReportRequest {
    reportCode: string;
    companyId: number;
    parameters: Record<string, string>;
}

// Result Types
export interface TrialBalanceReport {
    accountCode: string;
    accountName: string;
    openingBalance: number;
    debitAmount: number;
    creditAmount: number;
    closingBalance: number;
}

export interface AgingReport {
    entityId: number;
    entityName: string;
    currentAmount: number;
    days30: number;
    days60: number;
    days90: number;
    days90Plus: number;
    totalAmount: number;
}

export interface BudgetAnalysisReport {
    itemName: string;
    budgetAmount: number;
    actualAmount: number;
    varianceAmount: number;
    variancePercentage: number;
    status: string;
}

export interface SalesMonthlyReport {
    monthNumber: number;
    monthName: string;
    numberOfInvoices: number;
    numberOfCustomers: number;
    totalSales: number;
    totalTax: number;
    averageInvoiceValue: number;
    maxInvoiceValue: number;
    minInvoiceValue: number;
}

export interface OperatingExpensesReport {
    expenseCategory: string;
    numberOfAccounts: number;
    totalCategoryExpense: number;
    percentageOfTotal: number;
}

export interface KPIReport {
    revenue: number;
    expenses: number;
    netProfit: number;
    profitMargin: number;
    revenueGrowth: number;
    expenseGrowth: number;
    activeCustomers: number;
    monthlyInvoices: number;
    cashBalance: number;
    cashCoverageRatio: number;
    performanceRating: string;
}

export interface RevenueByProjectReport {
    projectCode: string;
    projectName: string;
    customerName: string;
    contractValue: number;
    startDate: string;
    endDate: string;
    projectStatus: number;
    numberOfInvoices: number;
    totalBilled: number;
    totalPaid: number;
    totalDue: number;
    collectionPercentage: number;
    projectStage: string;
}

export interface SlowMovingInventoryReport {
    itemCode: string;
    itemNameAR: string;
    unitOfMeasure: string;
    currentStock: number;
    stockValue: number;
    lastMovementDate?: string;
    daysSinceLastMovement: number;
    totalSoldLastYear: number;
    inventoryStatus: string;
    daysOfSupply: number;
}

// --- Service ---
class ReportService {
    endpoint = '/Reports';

    getAvailableReports = async (): Promise<ReportDefinition[]> => {
        const response = await api.get<ReportDefinition[]>(`${this.endpoint}/available`);
        return response.data;
    }

    executeReport = async (request: ExecuteReportRequest): Promise<any> => { // Returns dynamic data
        const response = await api.post<any>(`${this.endpoint}/execute`, request);
        return response.data;
    }
}

export default new ReportService();

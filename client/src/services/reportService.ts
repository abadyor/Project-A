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

// Advanced Financial Reports (21-40)
export interface CustomerProfitabilityReport {
    customerId: number;
    customerName: string;
    totalRevenue: number;
    totalCost: number;
    grossProfit: number;
    netProfit: number;
    profitMargin: number;
    orderCount: number;
    averageOrderValue: number;
    customerSince: string;
}

export interface SupplierPerformanceReport {
    supplierId: number;
    supplierName: string;
    totalOrders: number;
    onTimeDeliveryRate: number;
    qualityRating: number;
    averageDeliveryTime: number;
    totalPurchaseAmount: number;
    paymentTerms: string;
    performanceScore: number;
}

export interface ProjectCostAnalysisReport {
    projectId: number;
    projectCode: string;
    projectName: string;
    totalBudget: number;
    actualCost: number;
    budgetedCost: number;
    varianceAmount: number;
    variancePercentage: number;
    completionPercentage: number;
    costEfficiency: number;
}

export interface EmployeeCostReport {
    employeeId: number;
    employeeName: string;
    department: string;
    position: string;
    baseSalary: number;
    allowances: number;
    overtime: number;
    deductions: number;
    totalCost: number;
    costPerHour: number;
}

export interface BankReconciliationSummaryReport {
    bankAccountId: number;
    bankName: string;
    bookBalance: number;
    bankBalance: number;
    reconciledItems: number;
    unreconciledItems: number;
    varianceAmount: number;
    lastReconciliationDate: string;
}

export interface CashPositionReport {
    companyId: number;
    totalCash: number;
    cashOnHand: number;
    bankAccounts: number;
    cashInTransit: number;
    cashReserve: number;
    cashCoverageDays: number;
    liquidityRatio: number;
}

export interface WorkingCapitalAnalysisReport {
    companyId: number;
    currentAssets: number;
    currentLiabilities: number;
    workingCapital: number;
    workingCapitalRatio: number;
    inventoryTurnover: number;
    receivablesTurnover: number;
    payablesTurnover: number;
}

export interface ReturnOnAssetsReport {
    companyId: number;
    totalAssets: number;
    netIncome: number;
    returnOnAssets: number;
    assetEfficiency: number;
    industryAverage: number;
    performanceRating: string;
}

export interface ReturnOnEquityReport {
    companyId: number;
    totalEquity: number;
    netIncome: number;
    returnOnEquity: number;
    equityGrowth: number;
    industryAverage: number;
    performanceRating: string;
}

export interface DebtToEquityRatioReport {
    companyId: number;
    totalDebt: number;
    totalEquity: number;
    debtToEquityRatio: number;
    leverageRatio: number;
    interestCoverage: number;
    creditRating: string;
}

export interface GrossMarginAnalysisReport {
    companyId: number;
    totalRevenue: number;
    costOfGoodsSold: number;
    grossProfit: number;
    grossMargin: number;
    industryAverage: number;
    trendAnalysis: string;
}

export interface OperatingMarginAnalysisReport {
    companyId: number;
    totalRevenue: number;
    operatingExpenses: number;
    operatingIncome: number;
    operatingMargin: number;
    industryAverage: number;
    efficiencyRating: string;
}

export interface NetProfitMarginReport {
    companyId: number;
    totalRevenue: number;
    netIncome: number;
    netProfitMargin: number;
    taxEffect: number;
    industryAverage: number;
    profitabilityRank: number;
}

export interface AssetTurnoverRatioReport {
    companyId: number;
    totalRevenue: number;
    totalAssets: number;
    assetTurnover: number;
    assetEfficiency: number;
    industryAverage: number;
    utilizationRating: string;
}

export interface InventoryTurnoverRatioReport {
    companyId: number;
    costOfGoodsSold: number;
    averageInventory: number;
    inventoryTurnover: number;
    daysInventory: number;
    carryingCost: number;
    stockoutRisk: string;
}

export interface AccountsReceivableTurnoverReport {
    companyId: number;
    netCreditSales: number;
    averageReceivables: number;
    receivablesTurnover: number;
    daysSalesOutstanding: number;
    collectionEfficiency: number;
    badDebtRatio: number;
}

export interface AccountsPayableTurnoverReport {
    companyId: number;
    costOfGoodsSold: number;
    averagePayables: number;
    payablesTurnover: number;
    daysPayableOutstanding: number;
    paymentEfficiency: number;
    discountOpportunities: number;
}

export interface CashConversionCycleReport {
    companyId: number;
    daysInventoryOutstanding: number;
    daysSalesOutstanding: number;
    daysPayableOutstanding: number;
    cashConversionCycle: number;
    workingCapitalRequirement: number;
    liquidityImpact: string;
}

export interface CustomerAcquisitionCostReport {
    customerId: number;
    customerName: string;
    acquisitionCost: number;
    marketingCost: number;
    salesCost: number;
    timeToFirstPurchase: number;
    acquisitionChannel: string;
    lifetimeValue: number;
}

export interface CustomerLifetimeValueReport {
    customerId: number;
    customerName: string;
    lifetimeValue: number;
    averageOrderValue: number;
    purchaseFrequency: number;
    customerLifespan: number;
    retentionRate: number;
    profitabilityScore: string;
}

export interface PayrollCostAnalysisReport {
    companyId: number;
    totalPayrollCost: number;
    baseSalaries: number;
    overtimeCost: number;
    benefitsCost: number;
    taxWithholdings: number;
    netPayroll: number;
    costPerEmployee: number;
}

export interface EmployeeProductivityReport {
    employeeId: number;
    employeeName: string;
    department: string;
    tasksCompleted: number;
    hoursWorked: number;
    productivityScore: number;
    efficiencyRating: string;
    qualityScore: number;
    revenueGenerated: number;
}

export interface AttendanceAnalysisReport {
    employeeId: number;
    employeeName: string;
    department: string;
    totalDays: number;
    presentDays: number;
    absentDays: number;
    lateDays: number;
    attendanceRate: number;
    overtimeHours: number;
    productivityImpact: string;
}

export interface ProjectProfitabilityMatrixReport {
    projectId: number;
    projectCode: string;
    projectName: number;
    totalRevenue: number;
    totalCost: number;
    netProfit: number;
    profitMargin: number;
    roi: number;
    riskLevel: string;
    strategicValue: number;
}

export interface RiskAssessmentReport {
    companyId: number;
    overallRiskScore: number;
    financialRisk: number;
    operationalRisk: number;
    marketRisk: number;
    complianceRisk: number;
    riskMitigation: string;
    riskTrend: string;
}

// --- Stored Procedure Result Interfaces ---

export interface TrialBalanceSPResult {
    accountCode: string;
    accountNameAR: string;
    accountNameEN?: string;
    openingBalance: number;
    debit: number;
    credit: number;
    closingBalance: number;
}

export interface BalanceSheetSPResult {
    accountCode: string;
    accountNameAR: string;
    accountNameEN?: string;
    accountType: number;
    balance: number;
}

export interface IncomeStatementSPResult {
    accountCode: string;
    accountNameAR: string;
    accountNameEN?: string;
    accountType: number;
    periodAmount: number;
}

export interface AgingSPResult {
    entityCode: string;
    entityNameAR: string;
    entityNameEN?: string;
    period_0_30: number;
    period_31_60: number;
    period_61_90: number;
    period_Over_90: number;
    totalOutstanding: number;
}

export interface TaxReportSPResult {
    transactionType: string;
    invoiceNumber: string;
    invoiceDate: string;
    partyName: string;
    totalAmount: number;
    taxAmount: number;
}

export interface GeneralLedgerSPResult {
    journalNumber: string;
    journalDate: string;
    description?: string;
    debitAmount: number;
    creditAmount: number;
    runningBalance: number;
}

export interface SalesByCustomerSPResult {
    customerCode: string;
    customerNameAR: string;
    customerNameEN?: string;
    invoiceCount: number;
    totalSales: number;
    totalTax: number;
    netSales: number;
}

export interface InventoryMovementSPResult {
    transactionDate: string;
    transactionType: number;
    quantity: number;
    unitCost: number;
    totalCost: number;
    referenceType?: string;
    referenceId?: number;
    stockBalance: number;
}

export interface CashFlowSPResult {
    category: string;
    netAmount: number;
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


-- =============================================
-- Financial Statements & Comparative (Existing in files but verifying)
-- =============================================

-- sp_ComparativeBalanceSheet
IF OBJECT_ID('[dbo].[sp_ComparativeBalanceSheet]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ComparativeBalanceSheet];
GO
CREATE PROCEDURE [dbo].[sp_ComparativeBalanceSheet]
    @CompanyID INT,
    @CurrentDate DATETIME,
    @PreviousDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- Placeholder Logic: Actual logic requires complex Ledger Aggregation
    SELECT 
        A.AccountCode,
        A.AccountNameAR AS AccountName,
        0.0 AS CurrentAmount,
        0.0 AS PreviousAmount,
        0.0 AS ChangeAmount,
        0.0 AS ChangePercentage,
        'Asset' AS Category
    FROM ChartOfAccounts A
    WHERE A.CompanyId = @CompanyID AND 1=0; -- Return Empty for now
END
GO

-- sp_ComparativeIncomeStatement
IF OBJECT_ID('[dbo].[sp_ComparativeIncomeStatement]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ComparativeIncomeStatement];
GO
CREATE PROCEDURE [dbo].[sp_ComparativeIncomeStatement]
    @CompanyID INT,
    @CurrentStartDate DATETIME,
    @CurrentEndDate DATETIME,
    @PreviousStartDate DATETIME,
    @PreviousEndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        A.AccountCode,
        A.AccountNameAR AS AccountName,
        0.0 AS CurrentAmount,
        0.0 AS PreviousAmount,
        0.0 AS ChangeAmount,
        0.0 AS ChangePercentage,
        'Revenue' AS Category
    FROM ChartOfAccounts A
    WHERE A.CompanyId = @CompanyID AND 1=0;
END
GO

-- =============================================
-- Analysis Reports (Profitability, Liquidity, Solvency)
-- =============================================

-- sp_ProfitabilityAnalysis
IF OBJECT_ID('[dbo].[sp_ProfitabilityAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ProfitabilityAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_ProfitabilityAnalysis]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd,
        0.0 AS Revenue,
        0.0 AS CostOfGoodsSold,
        0.0 AS GrossProfit,
        0.0 AS GrossProfitMargin,
        0.0 AS OperatingExpenses,
        0.0 AS OperatingIncome,
        0.0 AS OperatingMargin,
        0.0 AS NetIncome,
        0.0 AS NetProfitMargin,
        0.0 AS ReturnOnAssets,
        0.0 AS ReturnOnEquity;
END
GO

-- sp_LiquidityAnalysis
IF OBJECT_ID('[dbo].[sp_LiquidityAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_LiquidityAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_LiquidityAnalysis]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @AsOfDate AS AsOfDate,
        0.0 AS CurrentAssets,
        0.0 AS CurrentLiabilities,
        0.0 AS QuickAssets,
        0.0 AS CashAndEquivalents,
        0.0 AS CurrentRatio,
        0.0 AS QuickRatio,
        0.0 AS CashRatio,
        0.0 AS WorkingCapital;
END
GO

-- sp_SolvencyAnalysis
IF OBJECT_ID('[dbo].[sp_SolvencyAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_SolvencyAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_SolvencyAnalysis]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @AsOfDate AS AsOfDate,
        0.0 AS TotalAssets,
        0.0 AS TotalLiabilities,
        0.0 AS TotalEquity,
        0.0 AS LongTermDebt,
        0.0 AS DebtToEquityRatio,
        0.0 AS DebtToAssetsRatio,
        0.0 AS EquityRatio,
        0.0 AS TimesInterestEarned;
END
GO

-- sp_CashFlowByActivity
IF OBJECT_ID('[dbo].[sp_CashFlowByActivity]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CashFlowByActivity];
GO
CREATE PROCEDURE [dbo].[sp_CashFlowByActivity]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        'Operating' AS ActivityType,
        'Sales' AS Description,
        0.0 AS Inflow,
        0.0 AS Outflow,
        0.0 AS NetFlow
    WHERE 1=0;
END
GO

-- =============================================
-- Consolidated Reports
-- =============================================

-- sp_ConsolidatedBalanceSheet
IF OBJECT_ID('[dbo].[sp_ConsolidatedBalanceSheet]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ConsolidatedBalanceSheet];
GO
CREATE PROCEDURE [dbo].[sp_ConsolidatedBalanceSheet]
    @CompanyID INT, -- Context Company
    @ConsolidationRunID INT
AS
BEGIN
    SET NOCOUNT ON;
    -- This would normally join with Consolidation Tables
    SELECT 
        'ACC-001' AS AccountCode,
        'Consolidated Asset' AS AccountName,
        0.0 AS ConsolidatedAmount,
        'Asset' AS Category;
END
GO

-- sp_ConsolidatedIncomeStatement
IF OBJECT_ID('[dbo].[sp_ConsolidatedIncomeStatement]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ConsolidatedIncomeStatement];
GO
CREATE PROCEDURE [dbo].[sp_ConsolidatedIncomeStatement]
    @CompanyID INT,
    @ConsolidationRunID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        'ACC-001' AS AccountCode,
        'Consolidated Rev' AS AccountName,
        0.0 AS ConsolidatedAmount,
        'Revenue' AS Category;
END
GO

-- =============================================
-- Ratios & Metrics (Many simple ones)
-- =============================================

-- sp_CustomerProfitability
IF OBJECT_ID('[dbo].[sp_CustomerProfitability]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CustomerProfitability];
GO
CREATE PROCEDURE [dbo].[sp_CustomerProfitability]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        1 AS CustomerId,
        'Customer Name' AS CustomerName,
        'C001' AS CustomerCode,
        0.0 AS TotalRevenue,
        0.0 AS TotalCost,
        0.0 AS GrossProfit,
        0.0 AS NetProfit,
        0.0 AS ProfitMargin,
        0 AS TotalOrders,
        0 AS InvoiceCount,
        0.0 AS AverageOrderValue,
        0.0 AS AverageInvoiceValue,
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd
    WHERE 1=0;
END
GO

-- sp_SupplierPerformance
IF OBJECT_ID('[dbo].[sp_SupplierPerformance]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_SupplierPerformance];
GO
CREATE PROCEDURE [dbo].[sp_SupplierPerformance]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        1 AS SupplierId,
        'Supplier Name' AS SupplierName,
        'S001' AS SupplierCode,
        0 AS TotalInvoices,
        0 AS InvoiceCount,
        0 AS TotalAmount,
        0 AS TotalPurchases,
        0 AS AveragePaymentDays,
        0 AS OnTimePayments,
        0 AS OnTimePaymentRate,
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd
    WHERE 1=0;
END
GO

-- sp_ProjectCostAnalysis
IF OBJECT_ID('[dbo].[sp_ProjectCostAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ProjectCostAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_ProjectCostAnalysis]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        1 AS ProjectId,
        'Project X' AS ProjectName,
        'P001' AS ProjectCode,
        0.0 AS DirectCosts,
        0.0 AS IndirectCosts,
        0.0 AS LaborCosts,
        0.0 AS MaterialCosts,
        0.0 AS OverheadCosts,
        0.0 AS TotalCosts,
        0.0 AS ActualCost,
        0.0 AS BudgetedCosts,
        0.0 AS BudgetedCost,
        0.0 AS CostVariance,
        0.0 AS VarianceAmount,
        0.0 AS VariancePercentage,
        0.0 AS CostEfficiency
    WHERE 1=0;
END
GO

-- sp_EmployeeCostReport
IF OBJECT_ID('[dbo].[sp_EmployeeCostReport]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_EmployeeCostReport];
GO
CREATE PROCEDURE [dbo].[sp_EmployeeCostReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        1 AS EmployeeId,
        'Emp Name' AS EmployeeName,
        0.0 AS BaseSalary,
        0.0 AS OvertimePay,
        0.0 AS Benefits,
        0.0 AS TotalCost,
        0.0 AS TotalSalaryCost,
        0.0 AS TotalBenefitsCost,
        0.0 AS TotalTrainingCost,
        0.0 AS TotalEmployeeCost,
        0.0 AS CostPerEmployee,
        0 AS EmployeeCount,
        YEAR(@StartDate) AS Year,
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd
    WHERE 1=0;
END
GO

-- sp_BankReconciliationSummary
IF OBJECT_ID('[dbo].[sp_BankReconciliationSummary]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_BankReconciliationSummary];
GO
CREATE PROCEDURE [dbo].[sp_BankReconciliationSummary]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @CompanyID AS CompanyId,
        'Company' AS CompanyName,
        'Bank X' AS BankName,
        '123' AS AccountNumber,
        0.0 AS TotalBankAccounts,
        0 AS ReconciledAccounts,
        0 AS PendingReconciliations,
        0.0 AS TotalBankBalance,
        0.0 AS BankBalance,
        0.0 AS TotalBookBalance,
        0.0 AS BookBalance,
        0.0 AS ReconciledBalance,
        0.0 AS TotalVariance,
        0.0 AS OutstandingDeposits,
        0.0 AS OutstandingChecks,
        @EndDate AS ReportDate
    WHERE 1=0;
END
GO

-- sp_CashPositionReport
IF OBJECT_ID('[dbo].[sp_CashPositionReport]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CashPositionReport];
GO
CREATE PROCEDURE [dbo].[sp_CashPositionReport]
    @CompanyID INT,
    @StartDate DATETIME, -- Maps to AsOfDate usually, or range
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @CompanyID AS CompanyId,
        'Company' AS CompanyName,
        0.0 AS TotalCashBalance,
        0.0 AS TotalCash,
        0.0 AS BankAccounts,
        0.0 AS CashOnHand,
        0.0 AS PettyCash,
        0.0 AS Receivables30Days,
        0.0 AS Payables30Days,
        0.0 AS NetCashPosition,
        0.0 AS CashRatio,
        @EndDate AS ReportDate,
        @EndDate AS AsOfDate;
END
GO

-- sp_RiskAssessmentReport
IF OBJECT_ID('[dbo].[sp_RiskAssessmentReport]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_RiskAssessmentReport];
GO
CREATE PROCEDURE [dbo].[sp_RiskAssessmentReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @CompanyID AS CompanyId,
        'Company' AS CompanyName,
        0.0 AS OverallRiskScore,
        0.0 AS RiskScore,
        'Low' AS RiskLevel,
        'Low' AS OverallRiskLevel;
END
GO

-- =============================================
-- Generic Ratio SP (Used for multiple ratio reports)
-- =============================================

IF OBJECT_ID('[dbo].[sp_GenericRatioAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_GenericRatioAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_GenericRatioAnalysis]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME,
    @RatioType NVARCHAR(50) -- 'ROA', 'ROE', 'DebtToEquity', 'GrossMargin', etc.
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @CompanyID AS CompanyId,
        'Company' AS CompanyName,
        0.0 AS RatioValue,
        0.0 AS CurrentRatio,
        0.0 AS QuickRatio,
        0.0 AS CashRatio,
        0.0 AS DebtToEquityRatio,
        0.0 AS ReturnOnAssets,
        0.0 AS ReturnOnEquity,
        0.0 AS GrossProfitMargin,
        0.0 AS NetProfitMargin,
        @EndDate AS AnalysisDate,
        'Q1' AS Period,
        0.0 AS Benchmark,
        'Stable' AS Trend,
        @RatioType AS RatioName;
END
GO

-- Map the specific Ratio SP names to call Generic logic or be standalone placeholders
-- sp_ReturnOnAssets
IF OBJECT_ID('[dbo].[sp_ReturnOnAssets]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ReturnOnAssets];
GO
CREATE PROCEDURE [dbo].[sp_ReturnOnAssets] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'ROA'; END
GO
-- sp_ReturnOnEquity
IF OBJECT_ID('[dbo].[sp_ReturnOnEquity]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ReturnOnEquity];
GO
CREATE PROCEDURE [dbo].[sp_ReturnOnEquity] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'ROE'; END
GO
-- sp_DebtToEquityRatio
IF OBJECT_ID('[dbo].[sp_DebtToEquityRatio]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_DebtToEquityRatio];
GO
CREATE PROCEDURE [dbo].[sp_DebtToEquityRatio] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'DebtToEquity'; END
GO
-- sp_GrossMarginAnalysis
IF OBJECT_ID('[dbo].[sp_GrossMarginAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_GrossMarginAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_GrossMarginAnalysis] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'GrossMargin'; END
GO
-- sp_OperatingMarginAnalysis
IF OBJECT_ID('[dbo].[sp_OperatingMarginAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_OperatingMarginAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_OperatingMarginAnalysis] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'OperatingMargin'; END
GO
-- sp_NetProfitMargin
IF OBJECT_ID('[dbo].[sp_NetProfitMargin]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_NetProfitMargin];
GO
CREATE PROCEDURE [dbo].[sp_NetProfitMargin] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'NetProfitMargin'; END
GO
-- sp_AssetTurnoverRatio
IF OBJECT_ID('[dbo].[sp_AssetTurnoverRatio]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_AssetTurnoverRatio];
GO
CREATE PROCEDURE [dbo].[sp_AssetTurnoverRatio] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'AssetTurnover'; END
GO
-- sp_InventoryTurnoverRatio
IF OBJECT_ID('[dbo].[sp_InventoryTurnoverRatio]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_InventoryTurnoverRatio];
GO
CREATE PROCEDURE [dbo].[sp_InventoryTurnoverRatio] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'InventoryTurnover'; END
GO
-- sp_AccountsReceivableTurnover
IF OBJECT_ID('[dbo].[sp_AccountsReceivableTurnover]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_AccountsReceivableTurnover];
GO
CREATE PROCEDURE [dbo].[sp_AccountsReceivableTurnover] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'ARTurnover'; END
GO
-- sp_AccountsPayableTurnover
IF OBJECT_ID('[dbo].[sp_AccountsPayableTurnover]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_AccountsPayableTurnover];
GO
CREATE PROCEDURE [dbo].[sp_AccountsPayableTurnover] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'APTurnover'; END
GO
-- sp_CashConversionCycle
IF OBJECT_ID('[dbo].[sp_CashConversionCycle]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CashConversionCycle];
GO
CREATE PROCEDURE [dbo].[sp_CashConversionCycle] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'CashConversion'; END
GO
-- sp_CustomerAcquisitionCost
IF OBJECT_ID('[dbo].[sp_CustomerAcquisitionCost]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CustomerAcquisitionCost];
GO
CREATE PROCEDURE [dbo].[sp_CustomerAcquisitionCost] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'CAC'; END
GO
-- sp_CustomerLifetimeValue
IF OBJECT_ID('[dbo].[sp_CustomerLifetimeValue]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CustomerLifetimeValue];
GO
CREATE PROCEDURE [dbo].[sp_CustomerLifetimeValue] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'LTV'; END
GO
-- sp_WorkingCapitalAnalysis
IF OBJECT_ID('[dbo].[sp_WorkingCapitalAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_WorkingCapitalAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_WorkingCapitalAnalysis] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN EXEC sp_GenericRatioAnalysis @CompanyID, @StartDate, @EndDate, 'WorkingCapital'; END
GO

-- =============================================
-- Remaining HR & Projects
-- =============================================

-- sp_PayrollCostAnalysis
IF OBJECT_ID('[dbo].[sp_PayrollCostAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_PayrollCostAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_PayrollCostAnalysis]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @CompanyID AS CompanyId,
        'Company' AS CompanyName,
        0.0 AS TotalPayrollCost,
        0.0 AS BaseSalaryCost,
        0.0 AS TotalSalaries,
        0.0 AS OvertimeCost,
        0.0 AS BenefitsCost,
        0.0 AS TotalBenefits,
        0.0 AS OtherCosts,
        0.0 AS TotalTaxes,
        0 AS TotalEmployees,
        0 AS EmployeeCount,
        0.0 AS AverageCostPerEmployee,
        0.0 AS AverageSalary,
        0.0 AS CostAsPercentageOfRevenue,
        YEAR(@StartDate) AS Year,
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd;
END
GO
-- sp_EmployeeProductivityReport (Similar to Cost but different metrics)
IF OBJECT_ID('[dbo].[sp_EmployeeProductivityReport]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_EmployeeProductivityReport];
GO
CREATE PROCEDURE [dbo].[sp_EmployeeProductivityReport] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN SELECT 1 AS EmployeeId WHERE 1=0; END
GO
-- sp_AttendanceAnalysis
IF OBJECT_ID('[dbo].[sp_AttendanceAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_AttendanceAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_AttendanceAnalysis] @CompanyID INT, @StartDate DATETIME, @EndDate DATETIME AS BEGIN SELECT 1 AS EmployeeId WHERE 1=0; END
GO
-- sp_ProjectProfitabilityMatrix
IF OBJECT_ID('[dbo].[sp_ProjectProfitabilityMatrix]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ProjectProfitabilityMatrix];
GO
CREATE PROCEDURE [dbo].[sp_ProjectProfitabilityMatrix] 
    @CompanyID INT, 
    @StartDate DATETIME, 
    @EndDate DATETIME 
AS 
BEGIN 
    SELECT 
        1 AS ProjectId,
        'P' AS ProjectName,
        'P' AS ProjectNameAR,
        0.0 AS TotalRevenue,
        0.0 AS Revenue,
        0.0 AS TotalCost,
        0.0 AS Cost,
        0.0 AS GrossProfit,
        0.0 AS Profit,
        0.0 AS ProfitMargin,
        0.0 AS BudgetVariance,
        0.0 AS ROI,
        'Low' AS RiskLevel,
        'High' AS Priority,
        @StartDate AS ProjectStartDate,
        @EndDate AS ProjectEndDate
    WHERE 1=0; 
END
GO

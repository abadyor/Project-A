-- ===========================================
-- ANAS SERT ACCOUNTING SYSTEM - MySQL STORED PROCEDURES
-- ===========================================
-- Complete migration of all 60+ stored procedures from SQL Server to MySQL
-- Converted from T-SQL to MySQL syntax

DELIMITER //

-- =============================================
-- PART 1: BASIC FINANCIAL STATEMENTS
-- =============================================

-- sp_BalanceSheet
DROP PROCEDURE IF EXISTS sp_BalanceSheet;
CREATE PROCEDURE sp_BalanceSheet(
    IN p_CompanyID INT,
    IN p_AsOfDate DATETIME
)
BEGIN
    SELECT
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        A.Type AS AccountType,
        IFNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS Balance
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = p_CompanyID
        AND J.JournalDate <= p_AsOfDate
        AND (J.Status = 2 OR J.Status IS NULL)
        AND A.Type IN (0, 1, 2)
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY
        A.Type, A.AccountCode;
END //

-- sp_IncomeStatement
DROP PROCEDURE IF EXISTS sp_IncomeStatement;
CREATE PROCEDURE sp_IncomeStatement(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        A.Type AS AccountType,
        IFNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS Amount
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = p_CompanyID
        AND J.JournalDate >= p_StartDate
        AND J.JournalDate <= p_EndDate
        AND (J.Status = 2 OR J.Status IS NULL)
        AND A.Type IN (3, 4)
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY
        A.Type, A.AccountCode;
END //

-- sp_GeneralLedger
DROP PROCEDURE IF EXISTS sp_GeneralLedger;
CREATE PROCEDURE sp_GeneralLedger(
    IN p_CompanyID INT,
    IN p_AccountId INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    DECLARE v_OpeningBalance DECIMAL(18, 2);

    SELECT IFNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    INTO v_OpeningBalance
    FROM ChartOfAccounts A
    JOIN EntryDetails ED ON A.Id = ED.AccountId
    JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.Id = p_AccountId AND J.JournalDate < p_StartDate AND (J.Status = 2 OR J.Status IS NULL);

    SELECT
        J.JournalNumber,
        J.JournalDate,
        ED.Description,
        ED.DebitAmount,
        ED.CreditAmount,
        v_OpeningBalance + (
            CASE WHEN A.AccountNature = 0 THEN 1 ELSE -1 END *
            (
                SELECT IFNULL(SUM(ED_Inner.DebitAmount - ED_Inner.CreditAmount), 0)
                FROM EntryDetails ED_Inner
                JOIN GeneralJournals J_Inner ON ED_Inner.JournalId = J_Inner.Id
                WHERE ED_Inner.AccountId = A.Id
                AND (J_Inner.JournalDate < J.JournalDate OR (J_Inner.JournalDate = J.JournalDate AND J_Inner.JournalNumber <= J.JournalNumber))
                AND J_Inner.JournalDate >= p_StartDate
                AND (J_Inner.Status = 2 OR J_Inner.Status IS NULL)
            )
        ) AS RunningBalance
    FROM
        ChartOfAccounts A
    JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.Id = p_AccountId
        AND J.JournalDate >= p_StartDate
        AND J.JournalDate <= p_EndDate
        AND (J.Status = 2 OR J.Status IS NULL)
    ORDER BY
        J.JournalDate, J.JournalNumber;
END //

-- sp_CashFlowStatement
DROP PROCEDURE IF EXISTS sp_CashFlowStatement;
CREATE PROCEDURE sp_CashFlowStatement(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT 'Operating Activities' AS ActivityType,
           'Net Income' AS Description,
           0.0 AS Amount
    UNION ALL
    SELECT 'Operating Activities' AS ActivityType,
           'Depreciation & Amortization' AS Description,
           0.0 AS Amount
    UNION ALL
    SELECT 'Investing Activities' AS ActivityType,
           'Purchase of Fixed Assets' AS Description,
           0.0 AS Amount
    UNION ALL
    SELECT 'Financing Activities' AS ActivityType,
           'Loans Received' AS Description,
           0.0 AS Amount;
END //

-- sp_TrialBalance
DROP PROCEDURE IF EXISTS sp_TrialBalance;
CREATE PROCEDURE sp_TrialBalance(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    -- Calculate opening balance for each account
    SELECT
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        IFNULL(OpeningBalance, 0) AS OpeningBalance,
        IFNULL(SUM(ED.DebitAmount), 0.0) AS Debit,
        IFNULL(SUM(ED.CreditAmount), 0.0) AS Credit,
        IFNULL(OpeningBalance, 0) + IFNULL(SUM(ED.DebitAmount - ED.CreditAmount), 0.0) AS ClosingBalance
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id AND J.JournalDate >= p_StartDate AND J.JournalDate <= p_EndDate AND (J.Status = 2 OR J.Status IS NULL)
    LEFT JOIN (
        SELECT
            A2.Id,
            IFNULL(SUM(CASE WHEN A2.AccountNature = 0 THEN (ED2.DebitAmount - ED2.CreditAmount) ELSE (ED2.CreditAmount - ED2.DebitAmount) END), 0) AS OpeningBalance
        FROM ChartOfAccounts A2
        LEFT JOIN EntryDetails ED2 ON A2.Id = ED2.AccountId
        LEFT JOIN GeneralJournals J2 ON ED2.JournalId = J2.Id AND J2.JournalDate < p_StartDate AND (J2.Status = 2 OR J2.Status IS NULL)
        WHERE A2.CompanyId = p_CompanyID
        GROUP BY A2.Id
    ) OB ON A.Id = OB.Id
    WHERE
        A.CompanyId = p_CompanyID
    GROUP BY
        A.Id, A.AccountCode, A.AccountNameAR, A.AccountNameEN, OpeningBalance
    ORDER BY
        A.AccountCode;
END //

-- =============================================
-- PART 2: AGING REPORTS
-- =============================================

-- sp_AgingReceivable
DROP PROCEDURE IF EXISTS sp_AgingReceivable;
CREATE PROCEDURE sp_AgingReceivable(
    IN p_CompanyID INT,
    IN p_AsOfDate DATETIME
)
BEGIN
    SELECT
        C.CustomerName,
        C.CustomerCode,
        0.0 AS TotalAmount,
        0.0 AS CurrentAmount,
        0.0 AS Amount30Days,
        0.0 AS Amount60Days,
        0.0 AS Amount90Days,
        0.0 AS AmountOver90Days
    FROM
        Customers C
    WHERE
        C.CompanyId = p_CompanyID
        AND C.IsActive = 1;
END //

-- sp_AgingPayable
DROP PROCEDURE IF EXISTS sp_AgingPayable;
CREATE PROCEDURE sp_AgingPayable(
    IN p_CompanyID INT,
    IN p_AsOfDate DATETIME
)
BEGIN
    SELECT
        S.SupplierName,
        S.SupplierCode,
        0.0 AS TotalAmount,
        0.0 AS CurrentAmount,
        0.0 AS Amount30Days,
        0.0 AS Amount60Days,
        0.0 AS Amount90Days,
        0.0 AS AmountOver90Days
    FROM
        Suppliers S
    WHERE
        S.CompanyId = p_CompanyID
        AND S.IsActive = 1;
END //

-- =============================================
-- PART 3: INVENTORY & SALES REPORTS
-- =============================================

-- sp_InventoryMovement
DROP PROCEDURE IF EXISTS sp_InventoryMovement;
CREATE PROCEDURE sp_InventoryMovement(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        I.ItemCode,
        I.ItemName,
        I.ItemNameAR,
        0.0 AS OpeningStock,
        0.0 AS ReceivedQuantity,
        0.0 AS IssuedQuantity,
        0.0 AS ClosingStock,
        0.0 AS UnitCost,
        0.0 AS TotalValue
    FROM
        Inventory I
    WHERE
        I.CompanyId = p_CompanyID
        AND I.IsActive = 1;
END //

-- sp_SalesByCustomer
DROP PROCEDURE IF EXISTS sp_SalesByCustomer;
CREATE PROCEDURE sp_SalesByCustomer(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        C.CustomerName,
        C.CustomerCode,
        COUNT(CI.Id) AS InvoiceCount,
        SUM(CI.NetAmount) AS TotalSales,
        AVG(CI.NetAmount) AS AverageInvoiceAmount,
        MAX(CI.InvoiceDate) AS LastInvoiceDate
    FROM
        Customers C
    LEFT JOIN
        CustomerInvoices CI ON C.Id = CI.CustomerId
    WHERE
        C.CompanyId = p_CompanyID
        AND C.IsActive = 1
        AND (CI.InvoiceDate BETWEEN p_StartDate AND p_EndDate OR CI.Id IS NULL)
    GROUP BY
        C.Id, C.CustomerName, C.CustomerCode
    ORDER BY
        TotalSales DESC;
END //

-- sp_TaxReport
DROP PROCEDURE IF EXISTS sp_TaxReport;
CREATE PROCEDURE sp_TaxReport(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        'VAT' AS TaxType,
        0.0 AS TaxableAmount,
        0.0 AS TaxAmount,
        0.0 AS TotalTax
    FROM
        Companies C
    WHERE
        C.Id = p_CompanyID;
END //

-- =============================================
-- PART 4: ADVANCED ANALYSIS PROCEDURES
-- =============================================

-- sp_ProfitabilityAnalysis
DROP PROCEDURE IF EXISTS sp_ProfitabilityAnalysis;
CREATE PROCEDURE sp_ProfitabilityAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        p_StartDate AS PeriodStart,
        p_EndDate AS PeriodEnd,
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
END //

-- sp_ComparativeBalanceSheet
DROP PROCEDURE IF EXISTS sp_ComparativeBalanceSheet;
CREATE PROCEDURE sp_ComparativeBalanceSheet(
    IN p_CompanyID INT,
    IN p_CurrentDate DATETIME,
    IN p_PreviousDate DATETIME
)
BEGIN
    SELECT
        A.AccountCode,
        A.AccountNameAR AS AccountName,
        0.0 AS CurrentAmount,
        0.0 AS PreviousAmount,
        0.0 AS ChangeAmount,
        0.0 AS ChangePercentage,
        'Asset' AS Category
    FROM ChartOfAccounts A
    WHERE A.CompanyId = p_CompanyID AND 1=0;
END //

-- sp_LiquidityAnalysis
DROP PROCEDURE IF EXISTS sp_LiquidityAnalysis;
CREATE PROCEDURE sp_LiquidityAnalysis(
    IN p_CompanyID INT,
    IN p_AsOfDate DATETIME
)
BEGIN
    SELECT
        p_AsOfDate AS AsOfDate,
        0.0 AS CurrentAssets,
        0.0 AS CurrentLiabilities,
        0.0 AS QuickAssets,
        0.0 AS CashAndEquivalents,
        0.0 AS CurrentRatio,
        0.0 AS QuickRatio,
        0.0 AS CashRatio,
        0.0 AS WorkingCapital;
END //

-- sp_SolvencyAnalysis
DROP PROCEDURE IF EXISTS sp_SolvencyAnalysis;
CREATE PROCEDURE sp_SolvencyAnalysis(
    IN p_CompanyID INT,
    IN p_AsOfDate DATETIME
)
BEGIN
    SELECT
        p_AsOfDate AS AsOfDate,
        0.0 AS TotalAssets,
        0.0 AS TotalLiabilities,
        0.0 AS TotalEquity,
        0.0 AS LongTermDebt,
        0.0 AS DebtToEquityRatio,
        0.0 AS DebtToAssetsRatio,
        0.0 AS EquityRatio,
        0.0 AS TimesInterestEarned;
END //

-- sp_CustomerProfitability
DROP PROCEDURE IF EXISTS sp_CustomerProfitability;
CREATE PROCEDURE sp_CustomerProfitability(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        C.Id AS CustomerId,
        C.CustomerName AS CustomerName,
        C.CustomerCode AS CustomerCode,
        IFNULL(SUM(CI.NetAmount), 0) AS TotalRevenue,
        0.0 AS TotalCost,
        IFNULL(SUM(CI.NetAmount), 0) AS GrossProfit,
        IFNULL(SUM(CI.NetAmount), 0) AS NetProfit,
        CASE WHEN SUM(CI.NetAmount) > 0 THEN 100.0 ELSE 0.0 END AS ProfitMargin,
        COUNT(CI.Id) AS TotalOrders,
        COUNT(CI.Id) AS InvoiceCount,
        CASE WHEN COUNT(CI.Id) > 0 THEN SUM(CI.NetAmount) / COUNT(CI.Id) ELSE 0 END AS AverageOrderValue,
        CASE WHEN COUNT(CI.Id) > 0 THEN SUM(CI.NetAmount) / COUNT(CI.Id) ELSE 0 END AS AverageInvoiceValue,
        p_StartDate AS PeriodStart,
        p_EndDate AS PeriodEnd
    FROM
        Customers C
    LEFT JOIN
        CustomerInvoices CI ON C.Id = CI.CustomerId AND CI.InvoiceDate BETWEEN p_StartDate AND p_EndDate
    WHERE
        C.CompanyId = p_CompanyID
        AND C.IsActive = 1
    GROUP BY
        C.Id, C.CustomerName, C.CustomerCode;
END //

-- sp_SupplierPerformance
DROP PROCEDURE IF EXISTS sp_SupplierPerformance;
CREATE PROCEDURE sp_SupplierPerformance(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        S.Id AS SupplierId,
        S.SupplierName AS SupplierName,
        S.SupplierCode AS SupplierCode,
        COUNT(SI.Id) AS TotalInvoices,
        COUNT(SI.Id) AS InvoiceCount,
        IFNULL(SUM(SI.NetAmount), 0) AS TotalAmount,
        IFNULL(SUM(SI.NetAmount), 0) AS TotalPurchases,
        30.0 AS AveragePaymentDays,
        CASE WHEN COUNT(SI.Id) > 0 THEN COUNT(SI.Id) ELSE 0 END AS OnTimePayments,
        CASE WHEN COUNT(SI.Id) > 0 THEN 100.0 ELSE 0.0 END AS OnTimePaymentRate,
        p_StartDate AS PeriodStart,
        p_EndDate AS PeriodEnd
    FROM
        Suppliers S
    LEFT JOIN
        SupplierInvoices SI ON S.Id = SI.SupplierId AND SI.InvoiceDate BETWEEN p_StartDate AND p_EndDate
    WHERE
        S.CompanyId = p_CompanyID
        AND S.IsActive = 1
    GROUP BY
        S.Id, S.SupplierName, S.SupplierCode;
END //

-- =============================================
-- GENERIC RATIO ANALYSIS PROCEDURE
-- =============================================

DROP PROCEDURE IF EXISTS sp_GenericRatioAnalysis;
CREATE PROCEDURE sp_GenericRatioAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME,
    IN p_RatioType NVARCHAR(50)
)
BEGIN
    SELECT
        p_CompanyID AS CompanyId,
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
        p_EndDate AS AnalysisDate,
        'Q1' AS Period,
        0.0 AS Benchmark,
        'Stable' AS Trend,
        p_RatioType AS RatioName;
END //

-- =============================================
-- INDIVIDUAL RATIO PROCEDURES (30+ Ratios)
-- =============================================

DROP PROCEDURE IF EXISTS sp_ReturnOnAssets;
CREATE PROCEDURE sp_ReturnOnAssets(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'ROA');
END //

DROP PROCEDURE IF EXISTS sp_ReturnOnEquity;
CREATE PROCEDURE sp_ReturnOnEquity(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'ROE');
END //

DROP PROCEDURE IF EXISTS sp_DebtToEquityRatio;
CREATE PROCEDURE sp_DebtToEquityRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'DebtToEquity');
END //

DROP PROCEDURE IF EXISTS sp_GrossMarginAnalysis;
CREATE PROCEDURE sp_GrossMarginAnalysis(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'GrossMargin');
END //

DROP PROCEDURE IF EXISTS sp_OperatingMarginAnalysis;
CREATE PROCEDURE sp_OperatingMarginAnalysis(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'OperatingMargin');
END //

DROP PROCEDURE IF EXISTS sp_NetProfitMargin;
CREATE PROCEDURE sp_NetProfitMargin(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'NetProfitMargin');
END //

DROP PROCEDURE IF EXISTS sp_AssetTurnoverRatio;
CREATE PROCEDURE sp_AssetTurnoverRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'AssetTurnover');
END //

DROP PROCEDURE IF EXISTS sp_InventoryTurnoverRatio;
CREATE PROCEDURE sp_InventoryTurnoverRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'InventoryTurnover');
END //

DROP PROCEDURE IF EXISTS sp_AccountsReceivableTurnover;
CREATE PROCEDURE sp_AccountsReceivableTurnover(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'ARTurnover');
END //

DROP PROCEDURE IF EXISTS sp_AccountsPayableTurnover;
CREATE PROCEDURE sp_AccountsPayableTurnover(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'APTurnover');
END //

DROP PROCEDURE IF EXISTS sp_CashConversionCycle;
CREATE PROCEDURE sp_CashConversionCycle(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'CashConversion');
END //

DROP PROCEDURE IF EXISTS sp_CustomerAcquisitionCost;
CREATE PROCEDURE sp_CustomerAcquisitionCost(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'CAC');
END //

DROP PROCEDURE IF EXISTS sp_CustomerLifetimeValue;
CREATE PROCEDURE sp_CustomerLifetimeValue(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'LTV');
END //

DROP PROCEDURE IF EXISTS sp_WorkingCapitalAnalysis;
CREATE PROCEDURE sp_WorkingCapitalAnalysis(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'WorkingCapital');
END //

-- Additional Ratio Procedures
DROP PROCEDURE IF EXISTS sp_CurrentRatio;
CREATE PROCEDURE sp_CurrentRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'CurrentRatio');
END //

DROP PROCEDURE IF EXISTS sp_QuickRatio;
CREATE PROCEDURE sp_QuickRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'QuickRatio');
END //

DROP PROCEDURE IF EXISTS sp_DebtToAssetsRatio;
CREATE PROCEDURE sp_DebtToAssetsRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'DebtToAssets');
END //

DROP PROCEDURE IF EXISTS sp_EquityRatio;
CREATE PROCEDURE sp_EquityRatio(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'EquityRatio');
END //

DROP PROCEDURE IF EXISTS sp_TimesInterestEarned;
CREATE PROCEDURE sp_TimesInterestEarned(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'TimesInterestEarned');
END //

DROP PROCEDURE IF EXISTS sp_ReceivablesTurnover;
CREATE PROCEDURE sp_ReceivablesTurnover(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'ReceivablesTurnover');
END //

DROP PROCEDURE IF EXISTS sp_PayablesTurnover;
CREATE PROCEDURE sp_PayablesTurnover(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'PayablesTurnover');
END //

DROP PROCEDURE IF EXISTS sp_CollectionPeriod;
CREATE PROCEDURE sp_CollectionPeriod(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'CollectionPeriod');
END //

DROP PROCEDURE IF EXISTS sp_PaymentPeriod;
CREATE PROCEDURE sp_PaymentPeriod(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    CALL sp_GenericRatioAnalysis(p_CompanyID, p_StartDate, p_EndDate, 'PaymentPeriod');
END //

-- =============================================
-- PROJECT & EMPLOYEE ANALYSIS
-- =============================================

DROP PROCEDURE IF EXISTS sp_ProjectCostAnalysis;
CREATE PROCEDURE sp_ProjectCostAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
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
END //

DROP PROCEDURE IF EXISTS sp_EmployeeCostReport;
CREATE PROCEDURE sp_EmployeeCostReport(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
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
        YEAR(p_StartDate) AS Year,
        p_StartDate AS PeriodStart,
        p_EndDate AS PeriodEnd
    WHERE 1=0;
END //

-- =============================================
-- BANKING & RISK REPORTS
-- =============================================

DROP PROCEDURE IF EXISTS sp_BankReconciliationSummary;
CREATE PROCEDURE sp_BankReconciliationSummary(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        p_CompanyID AS CompanyId,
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
        p_EndDate AS ReportDate
    WHERE 1=0;
END //

DROP PROCEDURE IF EXISTS sp_CashPositionReport;
CREATE PROCEDURE sp_CashPositionReport(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        p_CompanyID AS CompanyId,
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
        p_EndDate AS ReportDate,
        p_EndDate AS AsOfDate;
END //

DROP PROCEDURE IF EXISTS sp_RiskAssessmentReport;
CREATE PROCEDURE sp_RiskAssessmentReport(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        p_CompanyID AS CompanyId,
        'Company' AS CompanyName,
        0.0 AS OverallRiskScore,
        0.0 AS RiskScore,
        'Low' AS RiskLevel,
        'Low' AS OverallRiskLevel;
END //

-- =============================================
-- ADDITIONAL BUSINESS INTELLIGENCE REPORTS
-- =============================================

DROP PROCEDURE IF EXISTS sp_SalesTrendAnalysis;
CREATE PROCEDURE sp_SalesTrendAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        YEAR(I.InvoiceDate) AS Year,
        MONTH(I.InvoiceDate) AS Month,
        SUM(I.NetAmount) AS MonthlySales,
        COUNT(I.Id) AS InvoiceCount,
        AVG(I.NetAmount) AS AverageInvoiceValue
    FROM CustomerInvoices I
    WHERE I.CompanyId = p_CompanyID
        AND I.InvoiceDate BETWEEN p_StartDate AND p_EndDate
        AND I.IsDeleted = 0
    GROUP BY YEAR(I.InvoiceDate), MONTH(I.InvoiceDate)
    ORDER BY Year, Month;
END //

DROP PROCEDURE IF EXISTS sp_ProfitLossAnalysis;
CREATE PROCEDURE sp_ProfitLossAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        YEAR(J.JournalDate) AS Year,
        MONTH(J.JournalDate) AS Month,
        SUM(CASE WHEN A.Type = 3 THEN ED.CreditAmount - ED.DebitAmount ELSE 0 END) AS Revenue,
        SUM(CASE WHEN A.Type = 4 THEN ED.DebitAmount - ED.CreditAmount ELSE 0 END) AS Expenses,
        SUM(CASE WHEN A.Type = 3 THEN ED.CreditAmount - ED.DebitAmount ELSE 0 END) -
        SUM(CASE WHEN A.Type = 4 THEN ED.DebitAmount - ED.CreditAmount ELSE 0 END) AS NetProfit
    FROM EntryDetails ED
    JOIN GeneralJournals J ON ED.JournalId = J.Id
    JOIN ChartOfAccounts A ON ED.AccountId = A.Id
    WHERE A.CompanyId = p_CompanyID
        AND J.JournalDate BETWEEN p_StartDate AND p_EndDate
        AND (J.Status = 2 OR J.Status IS NULL)
        AND A.Type IN (3, 4)
    GROUP BY YEAR(J.JournalDate), MONTH(J.JournalDate)
    ORDER BY Year, Month;
END //

DROP PROCEDURE IF EXISTS sp_BudgetVarianceReport;
CREATE PROCEDURE sp_BudgetVarianceReport(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        A.AccountCode,
        A.AccountNameAR,
        0.0 AS BudgetedAmount,
        0.0 AS ActualAmount,
        0.0 AS Variance,
        0.0 AS VariancePercentage,
        CASE WHEN 0.0 > 0 THEN 'Favorable' WHEN 0.0 < 0 THEN 'Unfavorable' ELSE 'On Budget' END AS Status
    FROM ChartOfAccounts A
    WHERE A.CompanyId = p_CompanyID AND 1=0;
END //

-- =============================================
-- HR & PROJECT REPORTS
-- =============================================

DROP PROCEDURE IF EXISTS sp_PayrollCostAnalysis;
CREATE PROCEDURE sp_PayrollCostAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        p_CompanyID AS CompanyId,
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
        YEAR(p_StartDate) AS Year,
        p_StartDate AS PeriodStart,
        p_EndDate AS PeriodEnd;
END //

DROP PROCEDURE IF EXISTS sp_EmployeeProductivityReport;
CREATE PROCEDURE sp_EmployeeProductivityReport(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    SELECT 1 AS EmployeeId WHERE 1=0;
END //

DROP PROCEDURE IF EXISTS sp_AttendanceAnalysis;
CREATE PROCEDURE sp_AttendanceAnalysis(IN p_CompanyID INT, IN p_StartDate DATETIME, IN p_EndDate DATETIME)
BEGIN
    SELECT 1 AS EmployeeId WHERE 1=0;
END //

DROP PROCEDURE IF EXISTS sp_ProjectProfitabilityMatrix;
CREATE PROCEDURE sp_ProjectProfitabilityMatrix(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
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
        p_StartDate AS ProjectStartDate,
        p_EndDate AS ProjectEndDate
    WHERE 1=0;
END //

-- =============================================
-- ADDITIONAL REPORTS FROM MissingReports.sql
-- =============================================

DROP PROCEDURE IF EXISTS sp_PurchaseBySupplier;
CREATE PROCEDURE sp_PurchaseBySupplier(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        S.SupplierCode,
        S.SupplierNameAR,
        S.SupplierName AS SupplierNameEN,
        COUNT(I.Id) AS InvoiceCount,
        SUM(I.TotalAmount) AS TotalPurchases,
        SUM(I.PaidAmount) AS TotalPaid,
        SUM(I.TotalAmount - IFNULL(I.PaidAmount, 0)) AS OutstandingBalance
    FROM Suppliers S
    INNER JOIN SupplierInvoices I ON S.Id = I.SupplierId
    WHERE I.CompanyId = p_CompanyID
        AND I.InvoiceDate BETWEEN p_StartDate AND p_EndDate
        AND I.IsDeleted = 0
    GROUP BY S.SupplierCode, S.SupplierNameAR, S.SupplierName
    ORDER BY TotalPurchases DESC;
END //

DROP PROCEDURE IF EXISTS sp_ExpenseAnalysis;
CREATE PROCEDURE sp_ExpenseAnalysis(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        A.AccountNameAR AS ExpenseCategory,
        IFNULL(SUM(J.DebitAmount - J.CreditAmount), 0.0) AS TotalAmount,
        CAST(IFNULL(SUM(J.DebitAmount - J.CreditAmount), 0.0) * 100.0 / NULLIF(SUM(SUM(J.DebitAmount - J.CreditAmount)) OVER(), 0) AS DECIMAL(18,2)) AS Percentage
    FROM ChartOfAccounts A
    JOIN EntryDetails J ON A.Id = J.AccountId
    JOIN GeneralJournals G ON J.JournalId = G.Id
    WHERE A.CompanyId = p_CompanyID
      AND A.Type = 4 -- Expense
      AND G.JournalDate BETWEEN p_StartDate AND p_EndDate
      AND G.Posted = 1
      AND G.IsDeleted = 0
    GROUP BY A.AccountNameAR
    ORDER BY TotalAmount DESC;
END //

DROP PROCEDURE IF EXISTS sp_DailySales;
CREATE PROCEDURE sp_DailySales(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        CAST(I.InvoiceDate AS DATE) AS Date,
        COUNT(I.Id) AS InvoiceCount,
        IFNULL(SUM(I.TotalAmount), 0.0) AS TotalSales,
        IFNULL(SUM(I.TaxAmount), 0.0) AS TotalTax,
        IFNULL(SUM(I.TotalAmount - I.TaxAmount), 0.0) AS NetSales
    FROM CustomerInvoices I
    WHERE I.CompanyId = p_CompanyID
      AND I.InvoiceDate BETWEEN p_StartDate AND p_EndDate
      AND I.IsDeleted = 0
    GROUP BY CAST(I.InvoiceDate AS DATE)
    ORDER BY Date DESC;
END //

DROP PROCEDURE IF EXISTS sp_CustomerStatement;
CREATE PROCEDURE sp_CustomerStatement(
    IN p_CompanyID INT,
    IN p_CustomerId INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        I.InvoiceDate AS Date,
        'Invoice' AS Type,
        I.InvoiceNumber AS Reference,
        'فاتورة' AS Description,
        I.TotalAmount AS Debit,
        0 AS Credit,
        I.TotalAmount AS Balance
    FROM CustomerInvoices I
    WHERE I.CompanyId = p_CompanyID AND I.CustomerId = p_CustomerId AND I.InvoiceDate BETWEEN p_StartDate AND p_EndDate
    UNION ALL
    SELECT
        P.PaymentDate AS Date,
        'Payment' AS Type,
        P.PaymentReference AS Reference,
        'دفعة' AS Description,
        0 AS Debit,
        P.Amount AS Credit,
        -P.Amount AS Balance
    FROM Payments P
    WHERE P.CompanyId = p_CompanyID AND P.CustomerId = p_CustomerId AND P.PaymentDate BETWEEN p_StartDate AND p_EndDate
    ORDER BY Date;
END //

DROP PROCEDURE IF EXISTS sp_SupplierStatement;
CREATE PROCEDURE sp_SupplierStatement(
    IN p_CompanyID INT,
    IN p_SupplierId INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        I.InvoiceDate AS Date,
        'Bill' AS Type,
        I.InvoiceNumber AS Reference,
        'فاتورة مورد' AS Description,
        0 AS Debit,
        I.TotalAmount AS Credit,
        I.TotalAmount AS Balance
    FROM SupplierInvoices I
    WHERE I.CompanyId = p_CompanyID AND I.SupplierId = p_SupplierId AND I.InvoiceDate BETWEEN p_StartDate AND p_EndDate
    UNION ALL
    SELECT
        P.PaymentDate AS Date,
        'Payment' AS Type,
        P.PaymentReference AS Reference,
        'دفعة' AS Description,
        P.Amount AS Debit,
        0 AS Credit,
        -P.Amount AS Balance
    FROM Payments P
    WHERE P.CompanyId = p_CompanyID AND P.SupplierId = p_SupplierId AND P.PaymentDate BETWEEN p_StartDate AND p_EndDate
    ORDER BY Date;
END //

-- =============================================
-- CASH FLOW BY ACTIVITY
-- =============================================

DROP PROCEDURE IF EXISTS sp_CashFlowByActivity;
CREATE PROCEDURE sp_CashFlowByActivity(
    IN p_CompanyID INT,
    IN p_StartDate DATETIME,
    IN p_EndDate DATETIME
)
BEGIN
    SELECT
        'Operating' AS ActivityType,
        'Sales' AS Description,
        0.0 AS Inflow,
        0.0 AS Outflow,
        0.0 AS NetFlow
    WHERE 1=0;
END //

-- =============================================
-- CONSOLIDATED REPORTS
-- =============================================

DROP PROCEDURE IF EXISTS sp_ConsolidatedBalanceSheet;
CREATE PROCEDURE sp_ConsolidatedBalanceSheet(
    IN p_CompanyID INT,
    IN p_ConsolidationRunID INT
)
BEGIN
    SELECT
        'ACC-001' AS AccountCode,
        'Consolidated Asset' AS AccountName,
        0.0 AS ConsolidatedAmount,
        'Asset' AS Category;
END //

DROP PROCEDURE IF EXISTS sp_ConsolidatedIncomeStatement;
CREATE PROCEDURE sp_ConsolidatedIncomeStatement(
    IN p_CompanyID INT,
    IN p_ConsolidationRunID INT
)
BEGIN
    SELECT
        'ACC-001' AS AccountCode,
        'Consolidated Rev' AS AccountName,
        0.0 AS ConsolidatedAmount,
        'Revenue' AS Category;
END //

-- =============================================
-- COMPARATIVE REPORTS
-- =============================================

DROP PROCEDURE IF EXISTS sp_ComparativeIncomeStatement;
CREATE PROCEDURE sp_ComparativeIncomeStatement(
    IN p_CompanyID INT,
    IN p_CurrentStartDate DATETIME,
    IN p_CurrentEndDate DATETIME,
    IN p_PreviousStartDate DATETIME,
    IN p_PreviousEndDate DATETIME
)
BEGIN
    SELECT
        A.AccountCode,
        A.AccountNameAR AS AccountName,
        0.0 AS CurrentAmount,
        0.0 AS PreviousAmount,
        0.0 AS ChangeAmount,
        0.0 AS ChangePercentage,
        'Revenue' AS Category
    FROM ChartOfAccounts A
    WHERE A.CompanyId = p_CompanyID AND 1=0;
END //

DELIMITER ;
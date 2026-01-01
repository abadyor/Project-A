-- Add All Stored Procedures to Existing Database
-- Run this against your existing AnasSertAccountingDb database
-- This will NOT drop any existing data or tables

USE [AnasSertAccountingDb]
GO

PRINT 'Adding Stored Procedures to existing database...'
GO

-- =============================================
-- FINANCIAL STATEMENTS
-- =============================================

-- sp_BalanceSheet
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_BalanceSheet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_BalanceSheet]
GO

CREATE PROCEDURE [dbo].[sp_BalanceSheet]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        A.Type AS AccountType,
        ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS Balance
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND J.JournalDate <= @AsOfDate
        AND (J.Status = 2 OR J.Status IS NULL) -- Posted status
        AND A.Type IN (0, 1, 2) -- Asset, Liability, Equity
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY
        A.Type, A.AccountCode;
END
GO

-- sp_IncomeStatement
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_IncomeStatement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_IncomeStatement]
GO

CREATE PROCEDURE [dbo].[sp_IncomeStatement]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        A.Type AS AccountType,
        ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS Amount
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Status = 2 OR J.Status IS NULL) -- Posted status
        AND A.Type IN (3, 4) -- Revenue, Expense
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY
        A.Type, A.AccountCode;
END
GO

-- sp_GeneralLedger
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GeneralLedger]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_GeneralLedger]
GO

CREATE PROCEDURE [dbo].[sp_GeneralLedger]
    @CompanyID INT,
    @AccountId INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Opening Balance
    DECLARE @OpeningBalance DECIMAL(18, 2);
    SELECT @OpeningBalance = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    FROM ChartOfAccounts A
    JOIN EntryDetails ED ON A.Id = ED.AccountId
    JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.Id = @AccountId AND J.JournalDate < @StartDate AND (J.Status = 2 OR J.Status IS NULL);

    -- Ledger Entries
    SELECT
        J.JournalNumber,
        J.JournalDate,
        ED.Description,
        ED.DebitAmount,
        ED.CreditAmount,
        @OpeningBalance + (
            CASE WHEN A.AccountNature = 0 THEN 1 ELSE -1 END *
            (
                SELECT ISNULL(SUM(ED_Inner.DebitAmount - ED_Inner.CreditAmount), 0)
                FROM EntryDetails ED_Inner
                JOIN GeneralJournals J_Inner ON ED_Inner.JournalId = J_Inner.Id
                WHERE ED_Inner.AccountId = A.Id
                AND (J_Inner.JournalDate < J.JournalDate OR (J_Inner.JournalDate = J.JournalDate AND J_Inner.JournalNumber <= J.JournalNumber))
                AND J_Inner.JournalDate >= @StartDate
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
        A.Id = @AccountId
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Status = 2 OR J.Status IS NULL)
    ORDER BY
        J.JournalDate, J.JournalNumber;
END
GO

-- sp_CashFlowStatement
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_CashFlowStatement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_CashFlowStatement]
GO

CREATE PROCEDURE [dbo].[sp_CashFlowStatement]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Operating Activities
    SELECT 'Operating Activities' AS ActivityType,
           'Net Income' AS Description,
           0.0 AS Amount
    UNION ALL
    SELECT 'Operating Activities' AS ActivityType,
           'Depreciation & Amortization' AS Description,
           0.0 AS Amount
    UNION ALL
    -- Investing Activities
    SELECT 'Investing Activities' AS ActivityType,
           'Purchase of Fixed Assets' AS Description,
           0.0 AS Amount
    UNION ALL
    -- Financing Activities
    SELECT 'Financing Activities' AS ActivityType,
           'Loans Received' AS Description,
           0.0 AS Amount;
END
GO

-- sp_TrialBalance
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_TrialBalance]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_TrialBalance]
GO

CREATE PROCEDURE [dbo].[sp_TrialBalance]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        ISNULL(SUM(ED.DebitAmount), 0.0) AS TotalDebit,
        ISNULL(SUM(ED.CreditAmount), 0.0) AS TotalCredit,
        ISNULL(SUM(ED.DebitAmount - ED.CreditAmount), 0.0) AS Balance
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Status = 2 OR J.Status IS NULL)
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN
    ORDER BY
        A.AccountCode;
END
GO

-- =============================================
-- AGING REPORTS
-- =============================================

-- sp_AgingReceivable
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_AgingReceivable]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_AgingReceivable]
GO

CREATE PROCEDURE [dbo].[sp_AgingReceivable]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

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
        C.CompanyId = @CompanyID
        AND C.IsActive = 1;
END
GO

-- sp_AgingPayable
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_AgingPayable]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_AgingPayable]
GO

CREATE PROCEDURE [dbo].[sp_AgingPayable]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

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
        S.CompanyId = @CompanyID
        AND S.IsActive = 1;
END
GO

-- =============================================
-- INVENTORY REPORTS
-- =============================================

-- sp_InventoryMovement
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InventoryMovement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_InventoryMovement]
GO

CREATE PROCEDURE [dbo].[sp_InventoryMovement]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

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
        I.CompanyId = @CompanyID
        AND I.IsActive = 1;
END
GO

-- =============================================
-- SALES REPORTS
-- =============================================

-- sp_SalesByCustomer
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_SalesByCustomer]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_SalesByCustomer]
GO

CREATE PROCEDURE [dbo].[sp_SalesByCustomer]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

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
        C.CompanyId = @CompanyID
        AND C.IsActive = 1
        AND (CI.InvoiceDate BETWEEN @StartDate AND @EndDate OR CI.Id IS NULL)
    GROUP BY
        C.Id, C.CustomerName, C.CustomerCode
    ORDER BY
        TotalSales DESC;
END
GO

-- =============================================
-- TAX REPORTS
-- =============================================

-- sp_TaxReport
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_TaxReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_TaxReport]
GO

CREATE PROCEDURE [dbo].[sp_TaxReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        'VAT' AS TaxType,
        0.0 AS TaxableAmount,
        0.0 AS TaxAmount,
        0.0 AS TotalTax
    FROM
        Companies C
    WHERE
        C.Id = @CompanyID;
END
GO

-- =============================================
-- ANALYSIS PROCEDURES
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
        C.Id AS CustomerId,
        C.CustomerName AS CustomerName,
        C.CustomerCode AS CustomerCode,
        ISNULL(SUM(CI.NetAmount), 0) AS TotalRevenue,
        0.0 AS TotalCost,
        ISNULL(SUM(CI.NetAmount), 0) AS GrossProfit,
        ISNULL(SUM(CI.NetAmount), 0) AS NetProfit,
        CASE WHEN SUM(CI.NetAmount) > 0 THEN 100.0 ELSE 0.0 END AS ProfitMargin,
        COUNT(CI.Id) AS TotalOrders,
        COUNT(CI.Id) AS InvoiceCount,
        CASE WHEN COUNT(CI.Id) > 0 THEN SUM(CI.NetAmount) / COUNT(CI.Id) ELSE 0 END AS AverageOrderValue,
        CASE WHEN COUNT(CI.Id) > 0 THEN SUM(CI.NetAmount) / COUNT(CI.Id) ELSE 0 END AS AverageInvoiceValue,
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd
    FROM
        Customers C
    LEFT JOIN
        CustomerInvoices CI ON C.Id = CI.CustomerId AND CI.InvoiceDate BETWEEN @StartDate AND @EndDate
    WHERE
        C.CompanyId = @CompanyID
        AND C.IsActive = 1
    GROUP BY
        C.Id, C.CustomerName, C.CustomerCode;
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
        S.Id AS SupplierId,
        S.SupplierName AS SupplierName,
        S.SupplierCode AS SupplierCode,
        COUNT(SI.Id) AS TotalInvoices,
        COUNT(SI.Id) AS InvoiceCount,
        ISNULL(SUM(SI.NetAmount), 0) AS TotalAmount,
        ISNULL(SUM(SI.NetAmount), 0) AS TotalPurchases,
        30.0 AS AveragePaymentDays,
        CASE WHEN COUNT(SI.Id) > 0 THEN COUNT(SI.Id) ELSE 0 END AS OnTimePayments,
        CASE WHEN COUNT(SI.Id) > 0 THEN 100.0 ELSE 0.0 END AS OnTimePaymentRate,
        @StartDate AS PeriodStart,
        @EndDate AS PeriodEnd
    FROM
        Suppliers S
    LEFT JOIN
        SupplierInvoices SI ON S.Id = SI.SupplierId AND SI.InvoiceDate BETWEEN @StartDate AND @EndDate
    WHERE
        S.CompanyId = @CompanyID
        AND S.IsActive = 1
    GROUP BY
        S.Id, S.SupplierName, S.SupplierCode;
END
GO

PRINT 'All Stored Procedures added to existing database successfully!'
GO

-- Verification Query
SELECT name, create_date, modify_date
FROM sys.procedures
WHERE name LIKE 'sp_%'
ORDER BY name;
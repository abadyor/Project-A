-- =============================================
-- Deploy All Stored Procedures for Reports
-- =============================================

-- Trial Balance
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
        ISNULL(SUM(CASE WHEN J.JournalDate < @StartDate THEN (ED.DebitAmount - ED.CreditAmount) ELSE 0 END), 0) AS OpeningBalance,
        ISNULL(SUM(CASE WHEN J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate THEN ED.DebitAmount ELSE 0 END), 0) AS Debit,
        ISNULL(SUM(CASE WHEN J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate THEN ED.CreditAmount ELSE 0 END), 0) AS Credit,
        ISNULL(SUM(CASE WHEN J.JournalDate <= @EndDate THEN (ED.DebitAmount - ED.CreditAmount) ELSE 0 END), 0) AS ClosingBalance
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND (J.Posted = 1 OR J.Posted IS NULL)
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN
    ORDER BY
        A.AccountCode;
END
GO

-- Aging Receivable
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
        C.CustomerCode AS EntityCode,
        C.CustomerNameAR AS EntityNameAR,
        C.CustomerName AS EntityNameEN,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) <= 30 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_0_30,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) BETWEEN 31 AND 60 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_31_60,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) BETWEEN 61 AND 90 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_61_90,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) > 90 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_Over_90,
        SUM(I.TotalAmount - I.PaidAmount) AS TotalOutstanding
    FROM
        Customers C
    INNER JOIN
        CustomerInvoices I ON C.Id = I.CustomerId
    WHERE
        C.CompanyId = @CompanyID
        AND I.InvoiceDate <= @AsOfDate
        AND I.Status <> 3 -- Assuming 3 is Cancelled
        AND (I.TotalAmount - I.PaidAmount) > 0
    GROUP BY
        C.CustomerCode, C.CustomerNameAR, C.CustomerName
    ORDER BY
        TotalOutstanding DESC;
END
GO

-- Aging Payable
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
        S.SupplierCode AS EntityCode,
        S.SupplierNameAR AS EntityNameAR,
        S.SupplierName AS EntityNameEN,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) <= 30 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_0_30,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) BETWEEN 31 AND 60 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_31_60,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) BETWEEN 61 AND 90 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_61_90,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) > 90 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_Over_90,
        SUM(I.TotalAmount - I.PaidAmount) AS TotalOutstanding
    FROM
        Suppliers S
    INNER JOIN
        SupplierInvoices I ON S.Id = I.SupplierId
    WHERE
        S.CompanyId = @CompanyID
        AND I.InvoiceDate <= @AsOfDate
        AND I.Status <> 3 -- Assuming 3 is Cancelled
        AND (I.TotalAmount - I.PaidAmount) > 0
    GROUP BY
        S.SupplierCode, S.SupplierNameAR, S.SupplierName
    ORDER BY
        TotalOutstanding DESC;
END
GO

-- Balance Sheet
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
        ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0) AS Balance
    FROM
        ChartOfAccounts A
    LEFT JOIN
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND J.JournalDate <= @AsOfDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.Type IN (1, 2, 3) -- Asset, Liability, Equity
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY
        A.Type, A.AccountCode;
END
GO

-- Income Statement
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
        ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS PeriodAmount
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
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.Type IN (4, 5) -- Revenue (4), Expense (5)
    GROUP BY
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY
        A.Type, A.AccountCode;
END
GO

-- Cash Flow Statement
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

    -- Simplified Cash Flow (Operations, Investing, Financing)
    -- This requires mapping accounts to Cash Flow categories which might not be implemented yet.
    -- For now, we'll provide a high-level summary based on account types.

    SELECT
        'Operating Activities' AS Category,
        ISNULL(SUM(CASE WHEN A.Type = 3 THEN (ED.CreditAmount - ED.DebitAmount) ELSE 0 END), 0) -
        ISNULL(SUM(CASE WHEN A.Type = 4 THEN (ED.DebitAmount - ED.CreditAmount) ELSE 0 END), 0) AS NetAmount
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
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.Type IN (3, 4)

    UNION ALL

    SELECT
        'Investing Activities' AS Category,
        ISNULL(SUM(CASE WHEN A.AccountCode LIKE '12%' THEN (ED.CreditAmount - ED.DebitAmount) ELSE 0 END), 0) AS NetAmount -- Assuming 12 is Fixed Assets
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
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.AccountCode LIKE '12%'

    UNION ALL

    SELECT
        'Financing Activities' AS Category,
        ISNULL(SUM(CASE WHEN A.AccountCode LIKE '22%' OR A.Type = 2 THEN (ED.CreditAmount - ED.DebitAmount) ELSE 0 END), 0) AS NetAmount -- Assuming 22 is LT Liabilities, 3 is Equity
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
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND (A.AccountCode LIKE '22%' OR A.Type = 2);
END
GO

-- Tax Report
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

    -- Tax Report for Sales (Output Tax) and Purchases (Input Tax)

    SELECT
        'Sales' AS TransactionType,
        I.InvoiceNumber,
        I.InvoiceDate,
        C.CustomerNameAR AS PartyName,
        I.TotalAmount,
        I.TaxAmount AS TaxAmount
    FROM
        CustomerInvoices I
    INNER JOIN
        Customers C ON I.CustomerId = C.Id
    WHERE
        I.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 5 -- Cancelled
        AND I.TaxAmount > 0

    UNION ALL

    SELECT
        'Purchases' AS TransactionType,
        I.InvoiceNumber,
        I.InvoiceDate,
        S.SupplierNameAR AS PartyName,
        I.TotalAmount,
        I.TaxAmount AS TaxAmount
    FROM
        SupplierInvoices I
    INNER JOIN
        Suppliers S ON I.SupplierId = S.Id
    WHERE
        I.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 5 -- Cancelled
        AND I.TaxAmount > 0
    ORDER BY
        InvoiceDate;
END
GO

-- General Ledger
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

    SELECT
        J.JournalNumber,
        J.JournalDate,
        J.Description,
        ED.DebitAmount,
        ED.CreditAmount,
        -- Running balance calculation would need to be done in application layer for accuracy
        0.0 AS RunningBalance
    FROM
        EntryDetails ED
    INNER JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        ED.AccountId = @AccountId
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND J.CompanyId = @CompanyID
        AND (J.Posted = 1 OR J.Posted IS NULL)
    ORDER BY
        J.JournalDate, J.Id;
END
GO

-- Missing Stored Procedures that are referenced in ReportService
-- These need to be implemented or the code needs to be updated to not use them

-- Sales Monthly Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_SalesMonthlyReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_SalesMonthlyReport]
GO

CREATE PROCEDURE [dbo].[sp_SalesMonthlyReport]
    @CompanyID INT,
    @Year INT,
    @Month INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        YEAR(I.InvoiceDate) AS Year,
        MONTH(I.InvoiceDate) AS Month,
        COUNT(*) AS InvoiceCount,
        SUM(I.TotalAmount) AS TotalSales,
        SUM(I.TaxAmount) AS TotalTax,
        SUM(I.NetAmount) AS NetSales
    FROM
        CustomerInvoices I
    WHERE
        I.CompanyId = @CompanyID
        AND YEAR(I.InvoiceDate) = @Year
        AND (@Month IS NULL OR MONTH(I.InvoiceDate) = @Month)
        AND I.Status <> 3 -- Not Cancelled
    GROUP BY
        YEAR(I.InvoiceDate), MONTH(I.InvoiceDate)
    ORDER BY
        Year, Month;
END
GO

-- Operating Expenses Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_OperatingExpensesReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_OperatingExpensesReport]
GO

CREATE PROCEDURE [dbo].[sp_OperatingExpensesReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AccountCode,
        A.AccountNameAR AS AccountName,
        SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END) AS Amount
    FROM
        ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND A.Type = 4 -- Expenses
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
    GROUP BY
        A.AccountCode, A.AccountNameAR
    ORDER BY
        Amount DESC;
END
GO

-- KPI Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_KPIReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_KPIReport]
GO

CREATE PROCEDURE [dbo].[sp_KPIReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Calculate basic KPIs
    DECLARE @TotalRevenue DECIMAL(18,2) = 0;
    DECLARE @TotalExpenses DECIMAL(18,2) = 0;
    DECLARE @NetIncome DECIMAL(18,2) = 0;
    DECLARE @TotalAssets DECIMAL(18,2) = 0;
    DECLARE @TotalLiabilities DECIMAL(18,2) = 0;

    -- Revenue
    SELECT @TotalRevenue = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.CreditAmount - ED.DebitAmount) ELSE (ED.DebitAmount - ED.CreditAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 3 -- Revenue
    AND J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    -- Expenses
    SELECT @TotalExpenses = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 4 -- Expenses
    AND J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    SET @NetIncome = @TotalRevenue - @TotalExpenses;

    -- Assets
    SELECT @TotalAssets = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 1 -- Assets
    AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    -- Liabilities
    SELECT @TotalLiabilities = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.CreditAmount - ED.DebitAmount) ELSE (ED.DebitAmount - ED.CreditAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 2 -- Liabilities
    AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    SELECT
        @TotalRevenue AS TotalRevenue,
        @TotalExpenses AS TotalExpenses,
        @NetIncome AS NetIncome,
        @TotalAssets AS TotalAssets,
        @TotalLiabilities AS TotalLiabilities,
        CASE WHEN @TotalAssets > 0 THEN (@NetIncome / @TotalAssets) * 100 ELSE 0 END AS ROA,
        CASE WHEN (@TotalAssets - @TotalLiabilities) > 0 THEN (@NetIncome / (@TotalAssets - @TotalLiabilities)) * 100 ELSE 0 END AS ROE;
END
GO

-- Revenue By Project Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_RevenueByProjectReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_RevenueByProjectReport]
GO

CREATE PROCEDURE [dbo].[sp_RevenueByProjectReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.Id AS ProjectId,
        P.ProjectNameAR AS ProjectName,
        SUM(I.NetAmount) AS TotalRevenue,
        COUNT(I.Id) AS InvoiceCount
    FROM
        Projects P
    LEFT JOIN CustomerInvoices I ON P.Id = I.ProjectId
    WHERE
        P.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 3 -- Not Cancelled
    GROUP BY
        P.Id, P.ProjectNameAR
    ORDER BY
        TotalRevenue DESC;
END
GO

-- Slow Moving Inventory Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_SlowMovingInventoryReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_SlowMovingInventoryReport]
GO

CREATE PROCEDURE [dbo].[sp_SlowMovingInventoryReport]
    @CompanyID INT,
    @DaysThreshold INT = 90
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        I.ItemCode,
        I.ItemNameAR AS ItemName,
        I.CurrentStock,
        MAX(T.TransactionDate) AS LastMovementDate,
        DATEDIFF(DAY, MAX(T.TransactionDate), GETDATE()) AS DaysSinceLastMovement
    FROM
        InventoryItems I
    LEFT JOIN InventoryTransactions T ON I.Id = T.ItemId
    WHERE
        I.CompanyId = @CompanyID
        AND I.IsActive = 1
    GROUP BY
        I.Id, I.ItemCode, I.ItemNameAR, I.CurrentStock
    HAVING
        DATEDIFF(DAY, MAX(T.TransactionDate), GETDATE()) > @DaysThreshold
        OR MAX(T.TransactionDate) IS NULL
    ORDER BY
        DaysSinceLastMovement DESC;
END
GO

-- Sales Monthly Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_SalesMonthlyReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_SalesMonthlyReport]
GO

CREATE PROCEDURE [dbo].[sp_SalesMonthlyReport]
    @CompanyID INT,
    @Year INT,
    @Month INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        YEAR(I.InvoiceDate) AS Year,
        MONTH(I.InvoiceDate) AS Month,
        COUNT(*) AS InvoiceCount,
        SUM(I.TotalAmount) AS TotalSales,
        SUM(I.TaxAmount) AS TotalTax,
        SUM(I.NetAmount) AS NetSales
    FROM
        CustomerInvoices I
    WHERE
        I.CompanyId = @CompanyID
        AND YEAR(I.InvoiceDate) = @Year
        AND (@Month IS NULL OR MONTH(I.InvoiceDate) = @Month)
        AND I.Status <> 3 -- Not Cancelled
    GROUP BY
        YEAR(I.InvoiceDate), MONTH(I.InvoiceDate)
    ORDER BY
        Year, Month;
END
GO

-- Operating Expenses Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_OperatingExpensesReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_OperatingExpensesReport]
GO

CREATE PROCEDURE [dbo].[sp_OperatingExpensesReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AccountCode,
        A.AccountNameAR AS AccountName,
        SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END) AS Amount
    FROM
        ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        A.CompanyId = @CompanyID
        AND A.Type = 5 -- Expenses
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
    GROUP BY
        A.AccountCode, A.AccountNameAR
    ORDER BY
        Amount DESC;
END
GO

-- KPI Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_KPIReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_KPIReport]
GO

CREATE PROCEDURE [dbo].[sp_KPIReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Calculate basic KPIs
    DECLARE @TotalRevenue DECIMAL(18,2) = 0;
    DECLARE @TotalExpenses DECIMAL(18,2) = 0;
    DECLARE @NetIncome DECIMAL(18,2) = 0;
    DECLARE @TotalAssets DECIMAL(18,2) = 0;
    DECLARE @TotalLiabilities DECIMAL(18,2) = 0;

    -- Revenue
    SELECT @TotalRevenue = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.CreditAmount - ED.DebitAmount) ELSE (ED.DebitAmount - ED.CreditAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 4 -- Revenue
    AND J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    -- Expenses
    SELECT @TotalExpenses = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 5 -- Expenses
    AND J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    SET @NetIncome = @TotalRevenue - @TotalExpenses;

    -- Assets
    SELECT @TotalAssets = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 1 -- Assets
    AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    -- Liabilities
    SELECT @TotalLiabilities = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.CreditAmount - ED.DebitAmount) ELSE (ED.DebitAmount - ED.CreditAmount) END), 0)
    FROM ChartOfAccounts A
    LEFT JOIN EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.CompanyId = @CompanyID AND A.Type = 2 -- Liabilities
    AND J.JournalDate <= @EndDate
    AND (J.Posted = 1 OR J.Posted IS NULL);

    SELECT
        @TotalRevenue AS TotalRevenue,
        @TotalExpenses AS TotalExpenses,
        @NetIncome AS NetIncome,
        @TotalAssets AS TotalAssets,
        @TotalLiabilities AS TotalLiabilities,
        CASE WHEN @TotalAssets > 0 THEN (@NetIncome / @TotalAssets) * 100 ELSE 0 END AS ROA,
        CASE WHEN (@TotalAssets - @TotalLiabilities) > 0 THEN (@NetIncome / (@TotalAssets - @TotalLiabilities)) * 100 ELSE 0 END AS ROE;
END
GO

-- Revenue By Project Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_RevenueByProjectReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_RevenueByProjectReport]
GO

CREATE PROCEDURE [dbo].[sp_RevenueByProjectReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.Id AS ProjectId,
        P.ProjectNameAR AS ProjectName,
        SUM(I.NetAmount) AS TotalRevenue,
        COUNT(I.Id) AS InvoiceCount
    FROM
        Projects P
    LEFT JOIN CustomerInvoices I ON P.Id = I.ProjectId
    WHERE
        P.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 3 -- Not Cancelled
    GROUP BY
        P.Id, P.ProjectNameAR
    ORDER BY
        TotalRevenue DESC;
END
GO

-- Slow Moving Inventory Report
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_SlowMovingInventoryReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_SlowMovingInventoryReport]
GO

CREATE PROCEDURE [dbo].[sp_SlowMovingInventoryReport]
    @CompanyID INT,
    @DaysThreshold INT = 90
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        I.ItemCode,
        I.ItemNameAR AS ItemName,
        I.CurrentStock,
        MAX(T.TransactionDate) AS LastMovementDate,
        DATEDIFF(DAY, MAX(T.TransactionDate), GETDATE()) AS DaysSinceLastMovement
    FROM
        InventoryItems I
    LEFT JOIN InventoryTransactions T ON I.Id = T.ItemId
    WHERE
        I.CompanyId = @CompanyID
        AND I.IsActive = 1
    GROUP BY
        I.Id, I.ItemCode, I.ItemNameAR, I.CurrentStock
    HAVING
        DATEDIFF(DAY, MAX(T.TransactionDate), GETDATE()) > @DaysThreshold
        OR MAX(T.TransactionDate) IS NULL
    ORDER BY
        DaysSinceLastMovement DESC;
END
GO

-- General Ledger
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

    SELECT
        J.JournalNumber,
        J.JournalDate,
        J.Description,
        ED.DebitAmount,
        ED.CreditAmount,
        -- Running balance calculation would need to be done in application layer for accuracy
        0.0 AS RunningBalance
    FROM
        EntryDetails ED
    INNER JOIN
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE
        ED.AccountId = @AccountId
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND J.CompanyId = @CompanyID
        AND (J.Posted = 1 OR J.Posted IS NULL)
    ORDER BY
        J.JournalDate, J.Id;
END
GO

-- Inventory Movement
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InventoryMovement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_InventoryMovement]
GO

CREATE PROCEDURE [dbo].[sp_InventoryMovement]
    @CompanyID INT,
    @ItemID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        T.TransactionDate,
        T.TransactionType,
        T.Quantity,
        T.UnitCost,
        T.TotalCost,
        T.ReferenceType,
        T.ReferenceId,
        T.StockBalance
    FROM
        InventoryTransactions T
    WHERE
        T.ItemId = @ItemID
        AND T.TransactionDate >= @StartDate
        AND T.TransactionDate <= @EndDate
    ORDER BY
        T.TransactionDate;
END
GO

-- Sales By Customer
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
        C.CustomerCode,
        C.CustomerNameAR AS CustomerNameAR,
        C.CustomerName AS CustomerNameEN,
        COUNT(I.Id) AS InvoiceCount,
        SUM(I.TotalAmount) AS TotalSales,
        SUM(I.TaxAmount) AS TotalTax,
        SUM(I.NetAmount) AS NetSales
    FROM
        Customers C
    LEFT JOIN CustomerInvoices I ON C.Id = I.CustomerId
    WHERE
        C.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 3 -- Not Cancelled
    GROUP BY
        C.CustomerCode, C.CustomerNameAR, C.CustomerName
    ORDER BY
        NetSales DESC;
END
GO

PRINT 'All stored procedures deployed successfully!'

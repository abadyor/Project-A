
IF OBJECT_ID('[dbo].[sp_PurchaseBySupplier]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_PurchaseBySupplier];
GO
CREATE PROCEDURE [dbo].[sp_PurchaseBySupplier]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        S.SupplierCode,
        S.SupplierNameAR,
        S.SupplierName AS SupplierNameEN,
        COUNT(I.Id) AS InvoiceCount,
        SUM(I.TotalAmount) AS TotalPurchases,
        SUM(I.PaidAmount) AS TotalPaid,
        SUM(I.TotalAmount - I.PaidAmount) AS OutstandingBalance
    FROM Suppliers S
    INNER JOIN SupplierInvoices I ON S.Id = I.SupplierId
    WHERE S.CompanyId = @CompanyID
      AND I.InvoiceDate BETWEEN @StartDate AND @EndDate
      AND I.IsDeleted = 0
    GROUP BY S.SupplierCode, S.SupplierNameAR, S.SupplierName
    ORDER BY TotalPurchases DESC;
END
GO

IF OBJECT_ID('[dbo].[sp_ExpenseAnalysis]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_ExpenseAnalysis];
GO
CREATE PROCEDURE [dbo].[sp_ExpenseAnalysis]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- Assuming Expenses table exists or using JournalEntries for expenses
    -- If explicit Expenses table:
    /*
    SELECT 
        E.ExpenseCategory,
        SUM(E.Amount) AS TotalAmount
    FROM Expenses E
    WHERE E.CompanyId = @CompanyID AND E.Date BETWEEN @StartDate AND @EndDate
    GROUP BY E.ExpenseCategory
    */
    -- Using General Ledger for Accounts of Type Expense (4)
    SELECT 
        A.AccountNameAR AS ExpenseCategory,
        ISNULL(SUM(J.DebitAmount - J.CreditAmount), 0.0) AS TotalAmount,
        CAST(ISNULL(SUM(J.DebitAmount - J.CreditAmount), 0.0) * 100.0 / NULLIF(SUM(SUM(J.DebitAmount - J.CreditAmount)) OVER(), 0) AS DECIMAL(18,2)) AS Percentage
    FROM ChartOfAccounts A
    JOIN EntryDetails J ON A.Id = J.AccountId
    JOIN GeneralJournals G ON J.JournalId = G.Id
    WHERE A.CompanyId = @CompanyID
      AND A.Type = 4 -- Expense
      AND G.JournalDate BETWEEN @StartDate AND @EndDate
      AND G.Posted = 1
      AND G.IsDeleted = 0
    GROUP BY A.AccountNameAR
    ORDER BY TotalAmount DESC;
END
GO

IF OBJECT_ID('[dbo].[sp_SlowMovingInventory]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_SlowMovingInventory];
GO
CREATE PROCEDURE [dbo].[sp_SlowMovingInventory]
    @CompanyID INT,
    @DaysThreshold INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ThresholdDate DATETIME = DATEADD(DAY, -@DaysThreshold, GETDATE());

    SELECT 
        I.ItemCode,
        I.ItemNameAR,
        I.ItemNameEN,
        I.CurrentStock,
        I.UnitCost,
        (I.CurrentStock * I.UnitCost) AS StockValue,
        MAX(T.TransactionDate) AS LastMovementDate,
        DATEDIFF(DAY, MAX(T.TransactionDate), GETDATE()) AS DaysSinceLastMove
    FROM InventoryItems I
    LEFT JOIN InventoryTransactions T ON I.Id = T.ItemId
    WHERE I.CompanyId = @CompanyID
      AND I.IsDeleted = 0
    GROUP BY I.ItemCode, I.ItemNameAR, I.ItemNameEN, I.CurrentStock, I.UnitCost
    HAVING MAX(T.TransactionDate) < @ThresholdDate OR MAX(T.TransactionDate) IS NULL
    ORDER BY DaysSinceLastMove DESC;
END
GO

IF OBJECT_ID('[dbo].[sp_CustomerStatement]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_CustomerStatement];
GO
CREATE PROCEDURE [dbo].[sp_CustomerStatement]
    @CompanyID INT,
    @CustomerId INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        I.InvoiceDate AS TransactionDate,
        'Invoice' AS TransactionType,
        I.InvoiceNumber AS Reference,
        I.TotalAmount AS Debit,
        0 AS Credit,
        I.TotalAmount AS Balance
    FROM CustomerInvoices I
    WHERE I.CompanyId = @CompanyID AND I.CustomerId = @CustomerId AND I.InvoiceDate BETWEEN @StartDate AND @EndDate
    UNION ALL
    SELECT 
        P.PaymentDate AS TransactionDate,
        'Payment' AS TransactionType,
        P.PaymentReference AS Reference,
        0 AS Debit,
        P.Amount AS Credit,
        -P.Amount AS Balance
    FROM Payments P
    WHERE P.CompanyId = @CompanyID AND P.CustomerId = @CustomerId AND P.PaymentDate BETWEEN @StartDate AND @EndDate
    ORDER BY TransactionDate;
END
GO

IF OBJECT_ID('[dbo].[sp_SupplierStatement]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_SupplierStatement];
GO
CREATE PROCEDURE [dbo].[sp_SupplierStatement]
    @CompanyID INT,
    @SupplierId INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        I.InvoiceDate AS TransactionDate,
        'Bill' AS TransactionType,
        I.InvoiceNumber AS Reference,
        0 AS Debit,
        I.TotalAmount AS Credit,
        I.TotalAmount AS Balance
    FROM SupplierInvoices I
    WHERE I.CompanyId = @CompanyID AND I.SupplierId = @SupplierId AND I.InvoiceDate BETWEEN @StartDate AND @EndDate
    UNION ALL
    SELECT 
        P.PaymentDate AS TransactionDate,
        'Payment' AS TransactionType,
        P.PaymentReference AS Reference,
        P.Amount AS Debit,
        0 AS Credit,
        -P.Amount AS Balance
    FROM Payments P
    WHERE P.CompanyId = @CompanyID AND P.SupplierId = @SupplierId AND P.PaymentDate BETWEEN @StartDate AND @EndDate
    ORDER BY TransactionDate;
END
GO

IF OBJECT_ID('[dbo].[sp_DailySales]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_DailySales];
GO
CREATE PROCEDURE [dbo].[sp_DailySales]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        CAST(I.InvoiceDate AS DATE) AS [Date],
        COUNT(I.Id) AS InvoiceCount,
        ISNULL(SUM(I.TotalAmount), 0.0) AS TotalSales,
        ISNULL(SUM(I.TaxAmount), 0.0) AS TotalTax,
        ISNULL(SUM(I.TotalAmount - I.TaxAmount), 0.0) AS NetSales
    FROM CustomerInvoices I
    WHERE I.CompanyId = @CompanyID 
      AND I.InvoiceDate BETWEEN @StartDate AND @EndDate
      AND I.IsDeleted = 0
    GROUP BY CAST(I.InvoiceDate AS DATE)
    ORDER BY [Date] DESC;
END
GO

IF OBJECT_ID('[dbo].[sp_TopSellingItems]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_TopSellingItems];
GO
CREATE PROCEDURE [dbo].[sp_TopSellingItems]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- Placeholder returning columns expected by TopItemResultDto
    SELECT 
        'ITEM-001' AS ItemCode,
        N'منتج تجريبي' AS ItemNameAR,
        'Demo Item' AS ItemNameEN,
        0.0 AS QuantitySold,
        0.0 AS TotalSales,
        0.0 AS ProfitMargin
    WHERE 1 = 0;
END
GO

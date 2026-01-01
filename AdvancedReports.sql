-- =============================================
-- Advanced Accounting Reports - Stored Procedures
-- نظام التقارير المحاسبية المتقدمة
-- =============================================
-- تأكد من تشغيل هذا السكريبت على قاعدة البيانات AnasSertAccountingDb

USE AnasSertAccountingDb;
GO

-- ============================================
-- 1. تقرير المبيعات الشهرية
-- ============================================
IF OBJECT_ID('sp_SalesMonthlyReport', 'P') IS NOT NULL DROP PROCEDURE sp_SalesMonthlyReport;
GO
CREATE PROCEDURE sp_SalesMonthlyReport
    @CompanyID INT,
    @Year INT,
    @Month INT = NULL
AS
BEGIN
    SELECT 
        MONTH(ci.InvoiceDate) AS MonthNumber,
        DATENAME(MONTH, ci.InvoiceDate) AS MonthName,
        COUNT(DISTINCT ci.Id) AS NumberOfInvoices,
        COUNT(DISTINCT ci.CustomerId) AS NumberOfCustomers,
        SUM(ci.NetAmount) AS TotalSales,
        SUM(ci.TaxAmount) AS TotalTax,
        AVG(ci.NetAmount) AS AverageInvoiceValue,
        MAX(ci.NetAmount) AS MaxInvoiceValue,
        MIN(ci.NetAmount) AS MinInvoiceValue
    FROM CustomerInvoices ci
    WHERE ci.CompanyId = @CompanyID
        AND YEAR(ci.InvoiceDate) = @Year
        AND (@Month IS NULL OR MONTH(ci.InvoiceDate) = @Month)
        AND ci.Status IN (1, 2, 3) -- Paid, PartiallyPaid, Issued
    GROUP BY MONTH(ci.InvoiceDate), DATENAME(MONTH, ci.InvoiceDate)
    ORDER BY MonthNumber;
END
GO

-- ============================================
-- 2. تقرير المصروفات التشغيلية
-- ============================================
IF OBJECT_ID('sp_OperatingExpensesReport', 'P') IS NOT NULL DROP PROCEDURE sp_OperatingExpensesReport;
GO
CREATE PROCEDURE sp_OperatingExpensesReport
    @CompanyID INT,
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    WITH ExpenseCategories AS (
        SELECT 
            a.AccountCode,
            a.AccountNameAR,
            CASE 
                WHEN a.AccountNameAR LIKE N'%رواتب%' OR a.AccountNameAR LIKE N'%أجور%' THEN N'الرواتب والمزايا'
                WHEN a.AccountNameAR LIKE N'%إيجار%' OR a.AccountNameAR LIKE N'%استئجار%' THEN N'الإيجارات'
                WHEN a.AccountNameAR LIKE N'%كهرباء%' OR a.AccountNameAR LIKE N'%ماء%' OR a.AccountNameAR LIKE N'%هاتف%' THEN N'المرافق'
                WHEN a.AccountNameAR LIKE N'%صيانة%' OR a.AccountNameAR LIKE N'%إصلاح%' THEN N'الصيانة والإصلاح'
                WHEN a.AccountNameAR LIKE N'%نقل%' OR a.AccountNameAR LIKE N'%سفر%' THEN N'النقل والسفر'
                WHEN a.AccountNameAR LIKE N'%إعلان%' OR a.AccountNameAR LIKE N'%تسويق%' THEN N'التسويق والإعلان'
                WHEN a.AccountNameAR LIKE N'%قرطاسية%' OR a.AccountNameAR LIKE N'%مكتب%' THEN N'المصاريف المكتبية'
                ELSE N'مصاريف أخرى'
            END AS ExpenseCategory,
            SUM(ed.DebitAmount) AS TotalExpense
        FROM EntryDetails ed
        JOIN ChartOfAccounts a ON ed.AccountId = a.Id
        JOIN GeneralJournals gj ON ed.JournalId = gj.Id
        WHERE a.CompanyId = @CompanyID
            AND a.Type = 4 -- Expense
            AND gj.JournalDate BETWEEN @StartDate AND @EndDate
            AND gj.Posted = 1
        GROUP BY a.Id, a.AccountCode, a.AccountNameAR
    )
    SELECT 
        ExpenseCategory,
        COUNT(*) AS NumberOfAccounts,
        SUM(TotalExpense) AS TotalCategoryExpense,
        ROUND((SUM(TotalExpense) * 100.0 / NULLIF(SUM(SUM(TotalExpense)) OVER(), 0)), 2) AS PercentageOfTotal
    FROM ExpenseCategories
    GROUP BY ExpenseCategory
    ORDER BY SUM(TotalExpense) DESC;
END
GO

-- ============================================
-- 3. تقرير مؤشرات الأداء الرئيسية (KPI)
-- ============================================
IF OBJECT_ID('sp_KPIReport', 'P') IS NOT NULL DROP PROCEDURE sp_KPIReport;
GO
CREATE PROCEDURE sp_KPIReport
    @CompanyID INT,
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    DECLARE @PreviousStartDate DATE = DATEADD(MONTH, -1, @StartDate);
    DECLARE @PreviousEndDate DATE = DATEADD(MONTH, -1, @EndDate);
    
    WITH CurrentPeriod AS (
        SELECT 
            ISNULL(SUM(CASE WHEN a.Type = 3 THEN ed.CreditAmount ELSE 0 END), 0.0) AS CurrentRevenue,
            ISNULL(SUM(CASE WHEN a.Type = 4 THEN ed.DebitAmount ELSE 0 END), 0.0) AS CurrentExpenses,
            ISNULL(SUM(CASE WHEN a.Type = 0 AND a.AccountNameAR LIKE N'%نقد%' 
                     THEN ed.DebitAmount - ed.CreditAmount ELSE 0 END), 0.0) AS CurrentCash,
            COUNT(DISTINCT ci.Id) AS CurrentInvoices,
            COUNT(DISTINCT c.Id) AS CurrentActiveCustomers
        FROM EntryDetails ed
        JOIN ChartOfAccounts a ON ed.AccountId = a.Id
        JOIN GeneralJournals gj ON ed.JournalId = gj.Id
        LEFT JOIN CustomerInvoices ci ON ci.CompanyId = @CompanyID
            AND ci.InvoiceDate BETWEEN @StartDate AND @EndDate
        LEFT JOIN Customers c ON ci.CustomerId = c.Id
        WHERE a.CompanyId = @CompanyID
            AND gj.JournalDate BETWEEN @StartDate AND @EndDate
            AND gj.Posted = 1
    ),
    PreviousPeriod AS (
        SELECT 
            ISNULL(SUM(CASE WHEN a.Type = 3 THEN ed.CreditAmount ELSE 0 END), 0.0) AS PreviousRevenue,
            ISNULL(SUM(CASE WHEN a.Type = 4 THEN ed.DebitAmount ELSE 0 END), 0.0) AS PreviousExpenses
        FROM EntryDetails ed
        JOIN ChartOfAccounts a ON ed.AccountId = a.Id
        JOIN GeneralJournals gj ON ed.JournalId = gj.Id
        WHERE a.CompanyId = @CompanyID
            AND gj.JournalDate BETWEEN @PreviousStartDate AND @PreviousEndDate
            AND gj.Posted = 1
    )
    SELECT 
        ISNULL(cp.CurrentRevenue, 0.0) AS Revenue,
        ISNULL(cp.CurrentExpenses, 0.0) AS Expenses,
        ISNULL(cp.CurrentRevenue - cp.CurrentExpenses, 0.0) AS NetProfit,
        ROUND(ISNULL((cp.CurrentRevenue - cp.CurrentExpenses) * 100.0 / NULLIF(cp.CurrentRevenue, 0), 0.0), 2) AS ProfitMargin,
        ROUND(ISNULL((cp.CurrentRevenue - pp.PreviousRevenue) * 100.0 / NULLIF(pp.PreviousRevenue, 0), 0.0), 2) AS RevenueGrowth,
        ROUND(ISNULL((cp.CurrentExpenses - pp.PreviousExpenses) * 100.0 / NULLIF(pp.PreviousExpenses, 0), 0.0), 2) AS ExpenseGrowth,
        ISNULL(cp.CurrentActiveCustomers, 0) AS ActiveCustomers,
        ISNULL(cp.CurrentInvoices, 0) AS MonthlyInvoices,
        ISNULL(cp.CurrentCash, 0.0) AS CashBalance,
        ROUND(ISNULL(cp.CurrentCash * 100.0 / NULLIF(cp.CurrentExpenses, 0), 0.0), 2) AS CashCoverageRatio,
        CASE 
            WHEN (ISNULL(cp.CurrentRevenue, 0) - ISNULL(cp.CurrentExpenses, 0)) > (ISNULL(pp.PreviousRevenue, 0) - ISNULL(pp.PreviousExpenses, 0)) 
            THEN N'ممتاز'
            WHEN (ISNULL(cp.CurrentRevenue, 0) - ISNULL(cp.CurrentExpenses, 0)) > 0 
            THEN N'جيد'
            ELSE N'بحاجة لتحسين'
        END AS PerformanceRating
    FROM CurrentPeriod cp
    LEFT JOIN PreviousPeriod pp ON 1=1;
END
GO

-- ============================================
-- 4. تقرير الإيرادات حسب المشروع
-- ============================================
IF OBJECT_ID('sp_RevenueByProjectReport', 'P') IS NOT NULL DROP PROCEDURE sp_RevenueByProjectReport;
GO
CREATE PROCEDURE sp_RevenueByProjectReport
    @CompanyID INT,
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SELECT 
        p.ProjectCode,
        p.ProjectName,
        c.CustomerName,
        p.ContractValue,
        p.StartDate,
        p.EndDate,
        p.Status,
        COUNT(DISTINCT ci.Id) AS NumberOfInvoices,
        ISNULL(SUM(ci.NetAmount), 0) AS TotalBilled,
        ISNULL(SUM(ci.PaidAmount), 0) AS TotalPaid,
        ISNULL(SUM(ci.BalanceAmount), 0) AS TotalDue,
        ROUND(ISNULL(SUM(ci.PaidAmount), 0) * 100.0 / NULLIF(SUM(ci.NetAmount), 0), 2) AS CollectionPercentage,
        CASE 
            WHEN p.Status = 2 AND ISNULL(SUM(ci.BalanceAmount), 0) = 0 THEN N'مكتمل ومسدد'
            WHEN p.Status = 2 AND ISNULL(SUM(ci.BalanceAmount), 0) > 0 THEN N'مكتمل وغير مسدد'
            WHEN p.Status = 1 AND ISNULL(SUM(ci.NetAmount), 0) < p.ContractValue * 0.5 THEN N'في بدايته'
            WHEN p.Status = 1 AND ISNULL(SUM(ci.NetAmount), 0) >= p.ContractValue * 0.5 THEN N'متقدم'
            ELSE N'قيد التنفيذ'
        END AS ProjectStage
    FROM Projects p
    LEFT JOIN Customers c ON p.CustomerId = c.Id
    LEFT JOIN CustomerInvoices ci ON p.Id = ci.ProjectId
        AND ci.InvoiceDate BETWEEN @StartDate AND @EndDate
    WHERE p.CompanyId = @CompanyID
    GROUP BY p.Id, p.ProjectCode, p.ProjectName, c.CustomerName, 
             p.ContractValue, p.StartDate, p.EndDate, p.Status
    HAVING ISNULL(SUM(ci.NetAmount), 0) > 0
    ORDER BY ISNULL(SUM(ci.NetAmount), 0) DESC;
END
GO

-- ============================================
-- 5. تقرير المخزون الراكد
-- ============================================
IF OBJECT_ID('sp_SlowMovingInventoryReport', 'P') IS NOT NULL DROP PROCEDURE sp_SlowMovingInventoryReport;
GO
CREATE PROCEDURE sp_SlowMovingInventoryReport
    @CompanyID INT,
    @DaysThreshold INT = 90
AS
BEGIN
    WITH InventoryMovement AS (
        SELECT 
            ii.Id AS ItemID,
            ii.ItemCode,
            ii.ItemNameAR,
            ii.UnitOfMeasure,
            ii.CurrentStock,
            ii.UnitCost,
            ii.CurrentStock * ii.UnitCost AS StockValue,
            MAX(it.TransactionDate) AS LastMovementDate,
            DATEDIFF(DAY, MAX(it.TransactionDate), GETDATE()) AS DaysSinceLastMovement,
            SUM(CASE WHEN it.TransactionType IN (1, 3) -- Sale, Consumption
                     THEN it.Quantity ELSE 0 END) AS TotalSoldLastYear
        FROM InventoryItems ii
        LEFT JOIN InventoryTransactions it ON ii.Id = it.ItemId
            AND it.TransactionDate >= DATEADD(YEAR, -1, GETDATE())
        WHERE ii.CompanyId = @CompanyID
            AND ii.IsActive = 1
        GROUP BY ii.Id, ii.ItemCode, ii.ItemNameAR, ii.UnitOfMeasure, 
                 ii.CurrentStock, ii.UnitCost
    )
    SELECT 
        ItemCode,
        ItemNameAR,
        UnitOfMeasure,
        CurrentStock,
        StockValue,
        LastMovementDate,
        DaysSinceLastMovement,
        TotalSoldLastYear,
        CASE 
            WHEN DaysSinceLastMovement > 180 THEN N'راكد جداً (أكثر من 6 أشهر)'
            WHEN DaysSinceLastMovement > @DaysThreshold THEN N'راكد'
            ELSE N'طبيعي'
        END AS InventoryStatus,
        CASE 
            WHEN TotalSoldLastYear > 0 
            THEN ROUND(CurrentStock * 365.0 / TotalSoldLastYear, 1)
            ELSE 999
        END AS DaysOfSupply
    FROM InventoryMovement
    WHERE DaysSinceLastMovement > @DaysThreshold
        AND CurrentStock > 0
    ORDER BY DaysSinceLastMovement DESC, StockValue DESC;
END
GO

-- ============================================
-- إنشاء فهارس لتحسين أداء التقارير
-- ============================================

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CustomerInvoices_Date_Status')
CREATE INDEX IX_CustomerInvoices_Date_Status 
ON CustomerInvoices(InvoiceDate, InvoiceStatus) 
INCLUDE (NetAmount, PaidAmount, BalanceAmount, CustomerId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EntryDetails_Account_Journal')
CREATE INDEX IX_EntryDetails_Account_Journal 
ON EntryDetails(AccountId, JournalId) 
INCLUDE (DebitAmount, CreditAmount, ProjectId, CustomerId, SupplierId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_InventoryTransactions_Date_Type')
CREATE INDEX IX_InventoryTransactions_Date_Type 
ON InventoryTransactions(TransactionDate, TransactionType) 
INCLUDE (ItemId, Quantity, UnitCost, TotalCost);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Projects_Company_Status')
CREATE INDEX IX_Projects_Company_Status 
ON Projects(CompanyId, ProjectStatus) 
INCLUDE (ContractValue, CustomerId);

PRINT N'تم إنشاء جميع التقارير المتقدمة بنجاح!';
PRINT N'عدد التقارير المضافة: 5 تقارير';
PRINT N'تم إنشاء الفهارس لتحسين الأداء';

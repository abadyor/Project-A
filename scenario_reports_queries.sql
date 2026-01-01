-- استعلامات التقارير لسيناريو تشغيل المشروع

USE [AnasSertAccountingDb];
GO

-- ===========================================
-- تقارير أساسية للمشروع
-- ===========================================

-- 1. تقرير ملخص المشروع
PRINT '=== تقرير ملخص مشروع مجمع الزهور السكني ===';

SELECT
    p.ProjectCode,
    p.ProjectName,
    c.CompanyName AS CompanyName,
    cus.CustomerName AS CustomerName,
    p.ContractValue,
    p.TotalBudget,
    p.ActualCost,
    (p.ContractValue - p.ActualCost) AS EstimatedProfit,
    p.StartDate,
    p.EndDate,
    p.Status,
    p.ProjectManager
FROM Projects p
JOIN Companies c ON p.CompanyId = c.Id
JOIN Customers cus ON p.CustomerId = cus.Id
WHERE p.ProjectCode = 'PROJ001';

-- 2. تقرير الإيرادات المحققة للمشروع
PRINT '=== إيرادات المشروع ===';

SELECT
    ci.InvoiceNumber,
    ci.InvoiceDate,
    ci.TotalAmount,
    ci.NetAmount,
    ci.BalanceAmount,
    ci.Status,
    cus.CustomerName
FROM CustomerInvoices ci
JOIN Projects p ON ci.ProjectId = p.Id
JOIN Customers cus ON ci.CustomerId = cus.Id
WHERE p.ProjectCode = 'PROJ001'
ORDER BY ci.InvoiceDate;

-- 3. تقرير المصروفات على المشروع
PRINT '=== مصروفات المشروع ===';

SELECT
    si.InvoiceNumber,
    si.InvoiceDate,
    si.TotalAmount,
    si.NetAmount,
    si.BalanceAmount,
    si.Status,
    s.SupplierName
FROM SupplierInvoices si
JOIN Companies c ON si.CompanyId = c.Id
JOIN Suppliers s ON si.SupplierId = s.Id
WHERE c.TaxNumber = '987654321' -- شركة المقاولات
ORDER BY si.InvoiceDate;

-- ===========================================
-- تقارير المجموعة والمعاملات البينية
-- ===========================================

-- 4. تقرير المعاملات البينية بين الشركات
PRINT '=== معاملات بينية بين الشركات الشقيقة ===';

SELECT
    ci.InvoiceNumber,
    ci.InvoiceDate,
    c.CompanyName AS SellerCompany,
    cus.CustomerName AS BuyerCompany,
    ci.TotalAmount,
    ci.NetAmount,
    p.ProjectName
FROM CustomerInvoices ci
JOIN Companies c ON ci.CompanyId = c.Id
JOIN Customers cus ON ci.CustomerId = cus.Id
LEFT JOIN Projects p ON ci.ProjectId = p.Id
WHERE c.ParentCompanyId IS NOT NULL -- شركات تابعة تبيع
ORDER BY ci.InvoiceDate;

-- 5. تقرير الميزانية العمومية المبسطة
PRINT '=== ميزانية عمومية مبسطة للمجموعة ===';

-- الأصول
SELECT
    'الأصول' AS Category,
    SUM(CASE WHEN AccountNature = 0 THEN DebitAmount - CreditAmount ELSE 0 END) AS TotalAssets
FROM EntryDetails ed
JOIN ChartOfAccounts ca ON ed.AccountId = ca.Id
JOIN GeneralJournals gj ON ed.JournalId = gj.Id
WHERE ca.Type = 0 -- أصول
AND gj.Status = 3; -- مرحلة

-- الخصوم
SELECT
    'الخصوم' AS Category,
    SUM(CASE WHEN AccountNature = 1 THEN CreditAmount - DebitAmount ELSE 0 END) AS TotalLiabilities
FROM EntryDetails ed
JOIN ChartOfAccounts ca ON ed.AccountId = ca.Id
JOIN GeneralJournals gj ON ed.JournalId = gj.Id
WHERE ca.Type = 1 -- خصوم
AND gj.Status = 3;

-- رأس المال
SELECT
    'رأس المال' AS Category,
    SUM(CASE WHEN AccountNature = 1 THEN CreditAmount - DebitAmount ELSE 0 END) AS TotalEquity
FROM EntryDetails ed
JOIN ChartOfAccounts ca ON ed.AccountId = ca.Id
JOIN GeneralJournals gj ON ed.JournalId = gj.Id
WHERE ca.Type = 2 -- حقوق ملكية
AND gj.Status = 3;

-- 6. تقرير الإيرادات والمصروفات
PRINT '=== قائمة الدخل المبسطة ===';

-- الإيرادات
SELECT
    'الإيرادات' AS Category,
    SUM(CASE WHEN AccountNature = 1 THEN CreditAmount - DebitAmount ELSE 0 END) AS TotalRevenue
FROM EntryDetails ed
JOIN ChartOfAccounts ca ON ed.AccountId = ca.Id
JOIN GeneralJournals gj ON ed.JournalId = gj.Id
WHERE ca.Type = 3 -- إيرادات
AND gj.Status = 3;

-- المصروفات
SELECT
    'المصروفات' AS Category,
    SUM(CASE WHEN AccountNature = 0 THEN DebitAmount - CreditAmount ELSE 0 END) AS TotalExpenses
FROM EntryDetails ed
JOIN ChartOfAccounts ca ON ed.AccountId = ca.Id
JOIN GeneralJournals gj ON ed.JournalId = gj.Id
WHERE ca.Type = 4 -- مصروفات
AND gj.Status = 3;

-- ===========================================
-- تقارير تفصيلية
-- ===========================================

-- 7. تقرير حركة القيود المحاسبية
PRINT '=== حركة القيود المحاسبية ===';

SELECT
    gj.JournalNumber,
    gj.JournalDate,
    gj.Description,
    gj.TotalDebit,
    gj.TotalCredit,
    c.CompanyName,
    gj.Status
FROM GeneralJournals gj
JOIN Companies c ON gj.CompanyId = c.Id
ORDER BY gj.JournalDate DESC, gj.JournalNumber DESC;

-- 8. تقرير تفصيلي للقيود
PRINT '=== تفاصيل القيود المحاسبية ===';

SELECT
    gj.JournalNumber,
    gj.JournalDate,
    ca.AccountNameAR AS AccountName,
    ed.DebitAmount,
    ed.CreditAmount,
    ed.Description AS EntryDescription,
    c.CompanyName
FROM EntryDetails ed
JOIN GeneralJournals gj ON ed.JournalId = gj.Id
JOIN ChartOfAccounts ca ON ed.AccountId = ca.Id
JOIN Companies c ON gj.CompanyId = c.Id
ORDER BY gj.JournalDate DESC, gj.JournalNumber DESC, ed.DebitAmount DESC;

-- 9. تقرير الموردين والعملاء
PRINT '=== قائمة الموردين ===';

SELECT
    SupplierCode,
    SupplierName,
    SupplierType,
    CurrentBalance,
    PaymentTerms,
    IsActive
FROM Suppliers
ORDER BY CurrentBalance DESC;

PRINT '=== قائمة العملاء ===';

SELECT
    CustomerCode,
    CustomerName,
    CustomerType,
    CurrentBalance,
    CreditLimit,
    PaymentTerms,
    IsActive
FROM Customers
ORDER BY CurrentBalance DESC;

-- 10. تقرير الموظفين والرواتب
PRINT '=== قائمة الموظفين ===';

SELECT
    e.EmployeeCode,
    e.EmployeeNameAR,
    e.Position,
    e.Department,
    e.BasicSalary,
    c.CompanyName,
    e.IsActive
FROM Employees e
JOIN Companies c ON e.CompanyId = c.Id
ORDER BY e.BasicSalary DESC;

-- ===========================================
-- مؤشرات الأداء الرئيسية
-- ===========================================

-- 11. مؤشرات الأداء المالي
PRINT '=== مؤشرات الأداء المالي ===';

-- إجمالي الإيرادات
SELECT 'إجمالي الإيرادات' AS KPI, SUM(ci.NetAmount) AS Value
FROM CustomerInvoices ci
WHERE ci.Status IN (1, 2); -- مصدرة أو مدفوعة

-- إجمالي المصروفات
SELECT 'إجمالي المصروفات' AS KPI, SUM(si.NetAmount) AS Value
FROM SupplierInvoices si
WHERE si.Status IN (1, 2); -- مستلمة أو مدفوعة

-- إجمالي الأرباح (تقديري)
SELECT 'إجمالي الأرباح التقديري' AS KPI,
       (SELECT SUM(ci.NetAmount) FROM CustomerInvoices ci WHERE ci.Status IN (1, 2)) -
       (SELECT SUM(si.NetAmount) FROM SupplierInvoices si WHERE si.Status IN (1, 2)) AS Value;

-- متوسط وقت الدفع للموردين
SELECT 'متوسط أيام الدفع للموردين' AS KPI,
       AVG(DATEDIFF(DAY, si.InvoiceDate,
           CASE WHEN si.Status = 2 THEN GETDATE() ELSE si.InvoiceDate END)) AS Value
FROM SupplierInvoices si;

-- متوسط وقت التحصيل من العملاء
SELECT 'متوسط أيام التحصيل من العملاء' AS KPI,
       AVG(DATEDIFF(DAY, ci.InvoiceDate,
           CASE WHEN ci.Status = 2 THEN GETDATE() ELSE ci.InvoiceDate END)) AS Value
FROM CustomerInvoices ci;

PRINT 'تم إنشاء جميع التقارير بنجاح!';
PRINT 'يمكن استخدام هذه الاستعلامات لإنشاء تقارير دورية وتحليلات مالية.';

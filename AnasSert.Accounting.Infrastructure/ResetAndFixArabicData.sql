-- إعادة تعيين قاعدة البيانات وإدخال بيانات عربية صحيحة
-- هذا السكريبت يحذف جميع البيانات ويعيد إدخال بيانات عربية صحيحة

-- تعطيل القيود المرجعية مؤقتاً
EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'
GO

-- حذف جميع البيانات
DELETE FROM AssetDepreciations;
DELETE FROM BankStatements;
DELETE FROM BankAccounts;
DELETE FROM ClosingEntries;
DELETE FROM Companies;
DELETE FROM ConsolidationCompanies;
DELETE FROM ConsolidationEntries;
DELETE FROM ConsolidationRuns;
DELETE FROM CostAllocationDetails;
DELETE FROM CostAllocations;
DELETE FROM Currencies;
DELETE FROM CustomerInvoices;
DELETE FROM Customers;
DELETE FROM EntryDetails;
DELETE FROM EntryRelationships;
DELETE FROM FinancialPeriods;
DELETE FROM FixedAssets;
DELETE FROM GeneralJournals;
DELETE FROM IntercompanyEliminations;
DELETE FROM IntercompanyInvoices;
DELETE FROM IntercompanySettlements;
DELETE FROM InventoryItems;
DELETE FROM InventoryTransactions;
DELETE FROM InvoiceTaxes;
DELETE FROM PaymentOrders;
DELETE FROM Payrolls;
DELETE FROM Projects;
DELETE FROM ProjectBudgets;
DELETE FROM ProjectProvisions;
DELETE FROM ReportHistories;
DELETE FROM RolePermissions;
DELETE FROM Roles;
DELETE FROM SupplierInvoices;
DELETE FROM Suppliers;
DELETE FROM TaxRates;
DELETE FROM UserCompanies;
DELETE FROM UserRoles;
DELETE FROM Users;
DELETE FROM Employees;
DELETE FROM AuditLogs;
DELETE FROM Permissions;

-- إعادة تعيين هوية الجداول
DBCC CHECKIDENT ('AssetDepreciations', RESEED, 0);
DBCC CHECKIDENT ('BankStatements', RESEED, 0);
DBCC CHECKIDENT ('BankAccounts', RESEED, 0);
DBCC CHECKIDENT ('ClosingEntries', RESEED, 0);
DBCC CHECKIDENT ('Companies', RESEED, 0);
DBCC CHECKIDENT ('ConsolidationCompanies', RESEED, 0);
DBCC CHECKIDENT ('ConsolidationEntries', RESEED, 0);
DBCC CHECKIDENT ('ConsolidationRuns', RESEED, 0);
DBCC CHECKIDENT ('CostAllocationDetails', RESEED, 0);
DBCC CHECKIDENT ('CostAllocations', RESEED, 0);
DBCC CHECKIDENT ('Currencies', RESEED, 0);
DBCC CHECKIDENT ('CustomerInvoices', RESEED, 0);
DBCC CHECKIDENT ('Customers', RESEED, 0);
DBCC CHECKIDENT ('EntryDetails', RESEED, 0);
DBCC CHECKIDENT ('EntryRelationships', RESEED, 0);
DBCC CHECKIDENT ('FinancialPeriods', RESEED, 0);
DBCC CHECKIDENT ('FixedAssets', RESEED, 0);
DBCC CHECKIDENT ('GeneralJournals', RESEED, 0);
DBCC CHECKIDENT ('IntercompanyEliminations', RESEED, 0);
DBCC CHECKIDENT ('IntercompanyInvoices', RESEED, 0);
DBCC CHECKIDENT ('IntercompanySettlements', RESEED, 0);
DBCC CHECKIDENT ('InventoryItems', RESEED, 0);
DBCC CHECKIDENT ('InventoryTransactions', RESEED, 0);
DBCC CHECKIDENT ('InvoiceTaxes', RESEED, 0);
DBCC CHECKIDENT ('PaymentOrders', RESEED, 0);
DBCC CHECKIDENT ('Payrolls', RESEED, 0);
DBCC CHECKIDENT ('Projects', RESEED, 0);
DBCC CHECKIDENT ('ProjectBudgets', RESEED, 0);
DBCC CHECKIDENT ('ProjectProvisions', RESEED, 0);
DBCC CHECKIDENT ('ReportHistories', RESEED, 0);
DBCC CHECKIDENT ('RolePermissions', RESEED, 0);
DBCC CHECKIDENT ('Roles', RESEED, 0);
DBCC CHECKIDENT ('SupplierInvoices', RESEED, 0);
DBCC CHECKIDENT ('Suppliers', RESEED, 0);
DBCC CHECKIDENT ('TaxRates', RESEED, 0);
DBCC CHECKIDENT ('UserCompanies', RESEED, 0);
DBCC CHECKIDENT ('UserRoles', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);
DBCC CHECKIDENT ('Employees', RESEED, 0);
DBCC CHECKIDENT ('AuditLogs', RESEED, 0);
DBCC CHECKIDENT ('Permission', RESEED, 0);

-- تفعيل القيود المرجعية مرة أخرى
EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT ALL'
GO

-- إدخال البيانات الأساسية
SET NOCOUNT ON;

-- العملات
INSERT INTO Currencies (CurrencyCode, CurrencyName, ExchangeRate, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'LYD', N'الدينار الليبي', 1.00, 1, GETDATE(), N'System', 0, GETDATE()),
(N'USD', N'الدولار الأمريكي', 4.85, 1, GETDATE(), N'System', 0, GETDATE()),
(N'EUR', N'اليورو', 5.25, 1, GETDATE(), N'System', 0, GETDATE());

-- الشركات
INSERT INTO Companies (CompanyName, TaxNumber, Address, Phone, Email, CurrencyCode, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'شركة أناس التقنية', N'123456789', N'طرابلس، ليبيا', N'+218911234567', N'info@anas-tech.com', N'LYD', DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'شركة البناء الحديث', N'987654321', N'بنغازي، ليبيا', N'+218922345678', N'info@modern-construction.com', N'LYD', DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'مؤسسة الخدمات المالية', N'555666777', N'مصراتة، ليبيا', N'+218933456789', N'info@finance-services.com', N'LYD', DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'شركة التجارة الدولية', N'444555666', N'الزاوية، ليبيا', N'+218944567890', N'info@international-trade.com', N'LYD', DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE()));

-- العملاء
INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, City, Phone, PaymentTerms, CompanyId, CreditLimit, CurrentBalance, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'CUST001', N'شركة التجارة العامة', 0, N'111111111', N'طرابلس', N'+218913333444', 30, 1, 50000.00, 0.00, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'CUST002', N'مؤسسة الإنشاءات المتطورة', 0, N'222222222', N'بنغازي', N'+218914444555', 30, 1, 75000.00, 0.00, 1, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'CUST003', N'شركة المقاولات المتحدة', 0, N'333333333', N'مصراتة', N'+218915555666', 30, 2, 100000.00, 0.00, 1, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'CUST004', N'مؤسسة التطوير العقاري', 0, N'444444444', N'الزاوية', N'+218916666777', 30, 3, 80000.00, 0.00, 1, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE()));

-- الموردين
INSERT INTO Suppliers (SupplierCode, SupplierName, SupplierType, TaxNumber, PaymentTerms, CompanyId, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'SUPP001', N'شركة المواد الإنشائية', 0, N'555555555', 30, 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'SUPP002', N'مؤسسة التجارة الدولية', 0, N'666666666', 30, 1, 1, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'SUPP003', N'شركة الأدوات الكهربائية', 0, N'777777777', 30, 2, 1, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'SUPP004', N'مؤسسة المعدات الثقيلة', 0, N'888888888', 30, 3, 1, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE()));

-- الموظفين
INSERT INTO Employees (EmployeeCode, EmployeeNameAR, NationalId, Department, Position, BasicSalary, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'EMP001', N'أحمد محمد العلي', N'1234567890123', N'الهندسة', N'مهندس مدني', 1500.00, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'EMP002', N'فاطمة سالم الزوي', N'2345678901234', N'المحاسبة', N'محاسب', 1200.00, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'EMP003', N'محمد علي البرعصي', N'3456789012345', N'تقنية المعلومات', N'مطور برمجيات', 1800.00, 1, 0, DATEADD(MONTH, -8, GETDATE()), N'System', 0, DATEADD(MONTH, -8, GETDATE())),
(N'EMP004', N'عائشة أحمد المبروك', N'4567890123456', N'المبيعات', N'مدير مبيعات', 1400.00, 1, 0, DATEADD(MONTH, -6, GETDATE()), N'System', 0, DATEADD(MONTH, -6, GETDATE())),
(N'EMP005', N'علي سالم الفرجاني', N'5678901234567', N'العمليات', N'مشرف', 1100.00, 1, 0, DATEADD(MONTH, -4, GETDATE()), N'System', 0, DATEADD(MONTH, -4, GETDATE()));

-- المخزون
INSERT INTO InventoryItems (ItemCode, ItemNameAR, ItemType, UnitOfMeasure, UnitCost, SellingPrice, MinStockLevel, MaxStockLevel, CurrentStock, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'ITEM001', N'أسمنت عادي', 0, N'كيس', 15.00, 18.00, 50, 500, 150, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'ITEM002', N'حديد التسليح', 0, N'طن', 1200.00, 1350.00, 5, 50, 25, 1, 0, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'ITEM003', N'رمل الناعم', 0, N'متر مكعب', 25.00, 30.00, 20, 200, 80, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'ITEM004', N'بلاط سيراميك', 0, N'متر مربع', 45.00, 55.00, 100, 1000, 300, 1, 0, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE())),
(N'ITEM005', N'دهان داخلي', 1, N'جالون', 35.00, 42.00, 30, 300, 120, 1, 0, DATEADD(MONTH, -8, GETDATE()), N'System', 0, DATEADD(MONTH, -8, GETDATE()));

-- المشاريع
INSERT INTO Projects (ProjectCode, ProjectName, ContractNumber, ContractValue, ContractDate, StartDate, EndDate, TotalBudget, RetentionPercentage, CustomerId, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'PROJ001', N'مشروع بناء مجمع سكني', N'CONT001/2023', 500000.00, DATEADD(MONTH, -12, GETDATE()), DATEADD(MONTH, -11, GETDATE()), DATEADD(MONTH, 1, GETDATE()), 450000.00, 10.00, 1, 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'PROJ002', N'مشروع تطوير برمجيات', N'CONT002/2023', 150000.00, DATEADD(MONTH, -10, GETDATE()), DATEADD(MONTH, -9, GETDATE()), DATEADD(MONTH, 3, GETDATE()), 120000.00, 5.00, 2, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'PROJ003', N'مشروع صيانة مباني', N'CONT003/2024', 80000.00, DATEADD(MONTH, -6, GETDATE()), DATEADD(MONTH, -5, GETDATE()), DATEADD(MONTH, 2, GETDATE()), 70000.00, 10.00, 1, 1, 0, DATEADD(MONTH, -6, GETDATE()), N'System', 0, DATEADD(MONTH, -6, GETDATE())),
(N'PROJ004', N'مشروع استشارات هندسية', N'CONT004/2024', 30000.00, DATEADD(MONTH, -3, GETDATE()), DATEADD(MONTH, -2, GETDATE()), DATEADD(MONTH, 4, GETDATE()), 25000.00, 5.00, 2, 1, 0, DATEADD(MONTH, -3, GETDATE()), N'System', 0, DATEADD(MONTH, -3, GETDATE())),
(N'PROJ005', N'مشروع ديكور داخلي', N'CONT005/2024', 45000.00, DATEADD(MONTH, -1, GETDATE()), DATEADD(WEEK, -2, GETDATE()), DATEADD(MONTH, 2, GETDATE()), 40000.00, 10.00, 1, 1, 0, DATEADD(MONTH, -1, GETDATE()), N'System', 0, DATEADD(MONTH, -1, GETDATE()));

-- فواتير العملاء
INSERT INTO CustomerInvoices (InvoiceNumber, CustomerId, CompanyId, InvoiceDate, DueDate, TotalAmount, TaxAmount, DiscountAmount, NetAmount, PaidAmount, BalanceAmount, Status, Type, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'INV001/2023', 1, 1, DATEADD(MONTH, -12, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -12, GETDATE())), 25000.00, 1250.00, 0.00, 26250.00, 26250.00, 0.00, 4, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'INV002/2023', 2, 1, DATEADD(MONTH, -11, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -11, GETDATE())), 18000.00, 900.00, 0.00, 18900.00, 18900.00, 0.00, 4, 0, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'INV003/2024', 1, 1, DATEADD(MONTH, -6, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -6, GETDATE())), 35000.00, 1750.00, 0.00, 36750.00, 22050.00, 14700.00, 3, 0, DATEADD(MONTH, -6, GETDATE()), N'System', 0, DATEADD(MONTH, -6, GETDATE())),
(N'INV004/2024', 2, 1, DATEADD(MONTH, -3, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -3, GETDATE())), 12000.00, 600.00, 0.00, 12600.00, 0.00, 12600.00, 1, 0, DATEADD(MONTH, -3, GETDATE()), N'System', 0, DATEADD(MONTH, -3, GETDATE())),
(N'INV005/2024', 1, 1, DATEADD(MONTH, -1, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -1, GETDATE())), 22000.00, 1100.00, 0.00, 23100.00, 11550.00, 11550.00, 2, 0, DATEADD(MONTH, -1, GETDATE()), N'System', 0, DATEADD(MONTH, -1, GETDATE()));

-- فواتير الموردين
INSERT INTO SupplierInvoices (InvoiceNumber, SupplierId, CompanyId, InvoiceDate, DueDate, TotalAmount, TaxAmount, DiscountAmount, NetAmount, PaidAmount, BalanceAmount, Status, Type, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'SUPINV001/2023', 1, 1, DATEADD(MONTH, -12, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -12, GETDATE())), 15000.00, 750.00, 0.00, 15750.00, 15000.00, 750.00, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'SUPINV002/2023', 2, 1, DATEADD(MONTH, -10, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -10, GETDATE())), 22000.00, 1100.00, 0.00, 23100.00, 22000.00, 1100.00, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'SUPINV003/2024', 1, 1, DATEADD(MONTH, -5, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -5, GETDATE())), 18000.00, 900.00, 0.00, 18900.00, 18000.00, 900.00, 1, 0, DATEADD(MONTH, -5, GETDATE()), N'System', 0, DATEADD(MONTH, -5, GETDATE())),
(N'SUPINV004/2024', 2, 1, DATEADD(MONTH, -2, GETDATE()), DATEADD(DAY, 30, DATEADD(MONTH, -2, GETDATE())), 28000.00, 1400.00, 0.00, 29400.00, 14000.00, 15400.00, 0, 0, DATEADD(MONTH, -2, GETDATE()), N'System', 0, DATEADD(MONTH, -2, GETDATE()));

-- الرواتب
INSERT INTO Payrolls (EmployeeId, PayrollDate, BasicSalary, Allowances, Deductions, NetSalary, PaymentStatus, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(1, DATEADD(MONTH, -12, GETDATE()), 1500.00, 200.00, 50.00, 1650.00, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(2, DATEADD(MONTH, -11, GETDATE()), 1200.00, 150.00, 40.00, 1310.00, 1, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(3, DATEADD(MONTH, -10, GETDATE()), 1800.00, 250.00, 60.00, 1990.00, 1, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(4, DATEADD(MONTH, -9, GETDATE()), 1400.00, 180.00, 45.00, 1535.00, 1, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE())),
(5, DATEADD(MONTH, -8, GETDATE()), 1100.00, 120.00, 35.00, 1185.00, 1, DATEADD(MONTH, -8, GETDATE()), N'System', 0, DATEADD(MONTH, -8, GETDATE()));

-- الحسابات البنكية
INSERT INTO BankAccounts (AccountNumber, BankName, AccountType, OpeningBalance, CurrentBalance, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'123456789', N'البنك التجاري الوطني', 0, 50000.00, 75000.00, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'987654321', N'البنك الإسلامي الليبي', 0, 25000.00, 35000.00, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE()));

-- الأصول الثابتة
INSERT INTO FixedAssets (AssetCode, AssetNameAR, AssetType, PurchaseDate, PurchaseCost, SalvageValue, UsefulLife, CurrentBookValue, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'ASSET001', N'سيارة نقل', 0, DATEADD(MONTH, -12, GETDATE()), 50000.00, 5000.00, 5, 40000.00, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'ASSET002', N'حاسوب مكتبي', 1, DATEADD(MONTH, -8, GETDATE()), 2500.00, 250.00, 3, 1750.00, 1, 0, DATEADD(MONTH, -8, GETDATE()), N'System', 0, DATEADD(MONTH, -8, GETDATE())),
(N'ASSET003', N'مكتب خشبي', 2, DATEADD(MONTH, -6, GETDATE()), 1200.00, 120.00, 5, 960.00, 1, 0, DATEADD(MONTH, -6, GETDATE()), N'System', 0, DATEADD(MONTH, -6, GETDATE()));

-- إهلاك الأصول
INSERT INTO AssetDepreciations (AssetId, DepreciationDate, DepreciationAmount, AccumulatedDepreciation, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(1, DATEADD(MONTH, -11, GETDATE()), 833.33, 833.33, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(1, DATEADD(MONTH, -10, GETDATE()), 833.33, 1666.66, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(2, DATEADD(MONTH, -7, GETDATE()), 69.44, 69.44, DATEADD(MONTH, -7, GETDATE()), N'System', 0, DATEADD(MONTH, -7, GETDATE())),
(3, DATEADD(MONTH, -5, GETDATE()), 20.00, 20.00, DATEADD(MONTH, -5, GETDATE()), N'System', 0, DATEADD(MONTH, -5, GETDATE()));

-- معدلات الضرائب
INSERT INTO TaxRates (TaxCode, TaxNameAR, TaxRateValue, TaxType, EffectiveDate, CompanyId, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'VAT17', N'ضريبة القيمة المضافة 17%', 17.00, 0, DATEADD(MONTH, -12, GETDATE()), 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'VAT0', N'معفى من الضريبة', 0.00, 1, DATEADD(MONTH, -12, GETDATE()), 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE()));

PRINT N'تم حذف جميع البيانات القديمة وإدخال البيانات العربية الصحيحة بنجاح!'
PRINT N'الآن جميع النصوص العربية ستظهر بشكل صحيح في قاعدة البيانات.'
PRINT N'يمكنك البدء في اختبار النظام والتقارير مع البيانات الصحيحة.'

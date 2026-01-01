-- تنظيف قاعدة البيانات وإنشاء سيناريو تشغيل المشروع من جديد

USE [AnasSertAccountingDb];
GO

-- تنظيف جميع البيانات
DELETE FROM EntryDetails;
DELETE FROM GeneralJournals;
DELETE FROM SupplierInvoices;
DELETE FROM CustomerInvoices;
DELETE FROM PaymentOrders;
DELETE FROM InventoryItems;
DELETE FROM FixedAssets;
DELETE FROM Employees;
DELETE FROM CostCenters;
DELETE FROM Projects;
DELETE FROM Suppliers;
DELETE FROM Customers;
DELETE FROM ChartOfAccounts;
DELETE FROM Companies;

PRINT 'تم تنظيف جميع البيانات بنجاح!';

-- إنشاء السيناريو الأساسي
-- 1. الشركة الأم
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES (N'مجموعة أنس سيرت القابضة', 'Anas Sert Holding Group', '123456789', 'CR123456', N'طرابلس', N'طرابلس', '021234567', 'info@anassert.com', NULL, 0, 'LYD', '2024-01-01', 1, 0, GETDATE());

-- 2. الشركات التابعة
DECLARE @HoldingId INT = (SELECT Id FROM Companies WHERE TaxNumber = '123456789');

INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES
(N'أنس سيرت للمقاولات', 'Anas Sert Construction', '987654321', 'CR987654', N'طرابلس', N'طرابلس', '021112233', 'construction@anassert.com', @HoldingId, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
(N'أنس سيرت للمواد', 'Anas Sert Materials', '555666777', 'CR555666', N'طرابلس', N'طرابلس', '021445566', 'materials@anassert.com', @HoldingId, 1, 'LYD', '2024-01-01', 1, 0, GETDATE());

-- 3. دليل الحسابات الأساسي
DECLARE @ConstructionId INT = (SELECT Id FROM Companies WHERE TaxNumber = '987654321');
DECLARE @MaterialsId INT = (SELECT Id FROM Companies WHERE TaxNumber = '555666777');

INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, ParentAccountID, CompanyID, IsActive, Level, Taxable, IsDeleted, CreatedAt)
VALUES
-- شركة المقاولات
('1001', N'الصندوق', 'Cash', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('1101', N'البنك', 'Bank', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('2001', N'الدائنون', 'Accounts Payable', 1, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('4001', N'إيرادات المقاولات', 'Construction Revenue', 3, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5001', N'تكاليف المقاولات', 'Construction Costs', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),

-- شركة المواد
('1001', N'الصندوق', 'Cash', 0, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('1401', N'المخزون', 'Inventory', 0, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('2001', N'الدائنون', 'Accounts Payable', 1, 1, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('4001', N'مبيعات المواد', 'Materials Sales', 3, 1, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('5001', N'تكلفة البضاعة', 'Cost of Goods', 4, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE());

-- 4. العملاء والموردين
INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, CommercialRegister, Address, City, Phone, Email, CompanyId, CreditLimit, CurrentBalance, PaymentTerms, IsActive, IsDeleted, CreatedAt)
VALUES ('CUS001', N'وزارة الإسكان', 0, '999999999', 'CR999999', N'طرابلس', N'طرابلس', '021999999', 'housing@gov.ly', @ConstructionId, 25000000, 0, 90, 1, 0, GETDATE());

INSERT INTO Suppliers (SupplierCode, SupplierName, SupplierType, TaxNumber, CommercialRegister, Address, City, Phone, Email, CompanyId, PaymentTerms, CurrentBalance, IsActive, IsDeleted, CreatedAt)
VALUES ('SUP001', N'مورد الأسمنت', 0, '111111111', 'CR111111', N'طرابلس', N'طرابلس', '021111111', 'cement@supplier.com', @ConstructionId, 30, 0, 1, 0, GETDATE());

-- 5. المشاريع
INSERT INTO Projects (ProjectCode, ProjectName, CustomerId, CompanyId, ContractNumber, ContractValue, ContractDate, StartDate, EndDate, Status, ProjectManager, ProjectLocation, TotalBudget, ActualCost, RetentionPercentage, WarrantyPeriod, CreatedAt)
VALUES ('PROJ001', N'مجمع الزهور السكني', 1, @ConstructionId, 'CONT/2024/001', 25000000.00, '2024-01-15', '2024-02-01', '2025-12-31', 0, N'أحمد محمد', N'طرابلس', 25000000.00, 0, 5, 24, GETDATE());

-- 6. فواتير تجريبية
INSERT INTO CustomerInvoices (InvoiceNumber, CustomerId, CompanyId, ProjectId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES ('INV001', 1, @ConstructionId, 1, '2024-02-01', '2024-05-01', 1000000.00, 100000.00, 1100000.00, 1100000.00, 1, 0, 'System', GETDATE());

INSERT INTO SupplierInvoices (InvoiceNumber, SupplierId, CompanyId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES ('SUP-INV001', 1, @ConstructionId, '2024-01-20', '2024-02-19', 50000.00, 5000.00, 55000.00, 55000.00, 1, 0, 'System', GETDATE());

-- 7. قيود محاسبية أساسية
INSERT INTO GeneralJournals (JournalNumber, JournalDate, CompanyId, Description, Type, ReferenceNumber, Status, TotalDebit, TotalCredit, CreatedBy, CreatedAt)
VALUES ('JV001', '2024-02-01', @ConstructionId, N'إيرادات المشروع', 0, 'INV001', 3, 1100000.00, 1100000.00, 'System', GETDATE());

INSERT INTO EntryDetails (JournalId, AccountId, DebitAmount, CreditAmount, Description)
VALUES
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1001' AND CompanyID = @ConstructionId), 1100000.00, 0, N'مدين الصندوق'),
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4001' AND CompanyID = @ConstructionId), 0, 1000000.00, N'دائن الإيرادات'),
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = @ConstructionId), 0, 100000.00, N'دائن ضريبة');

PRINT 'تم إنشاء سيناريو تشغيل المشروع بنجاح!';
PRINT 'السيناريو يتضمن:';
PRINT '- مجموعة أنس سيرت القابضة';
PRINT '- شركة مقاولات وشركة مواد تابعتان';
PRINT '- مشروع مجمع الزهور السكني';
PRINT '- فواتير وعقود أساسية';
PRINT '- قيود محاسبية مبدئية';

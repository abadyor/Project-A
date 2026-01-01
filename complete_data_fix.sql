-- إصلاح شامل للبيانات العربية - الطريقة الصحيحة

USE [AnasSertAccountingDb];
GO

-- تنظيف شامل لجميع البيانات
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

PRINT 'تم تنظيف جميع البيانات';

-- ===========================================
-- إدراج البيانات بالترتيب الصحيح
-- ===========================================

-- 1. إدراج الشركة الأم أولاً
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES (N'مجموعة أنس سيرت القابضة', 'Anas Sert Holding Group', '123456789', 'CR123456', N'طرابلس - وسط المدينة', N'طرابلس', '021234567', 'info@anassert.com', NULL, 0, 'LYD', '2024-01-01', 1, 0, GETDATE());

-- الحصول على ID الشركة الأم
DECLARE @HoldingId INT = (SELECT Id FROM Companies WHERE TaxNumber = '123456789');

PRINT 'تم إدراج الشركة الأم بنجاح';

-- 2. إدراج الشركات التابعة
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES
(N'أنس سيرت للمقاولات والإنشاءات', 'Anas Sert Construction & Building', '987654321', 'CR987654', N'طرابلس - منطقة الصناعية', N'طرابلس', '021112233', 'construction@anassert.com', @HoldingId, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
(N'أنس سيرت لتجارة مواد البناء', 'Anas Sert Building Materials', '555666777', 'CR555666', N'طرابلس - سوق مواد البناء', N'طرابلس', '021445566', 'materials@anassert.com', @HoldingId, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
(N'أنس سيرت للخدمات الهندسية', 'Anas Sert Engineering Services', '111222333', 'CR111222', N'طرابلس - منطقة المهن', N'طرابلس', '021778899', 'engineering@anassert.com', @HoldingId, 1, 'LYD', '2024-01-01', 1, 0, GETDATE());

-- الحصول على IDs الشركات التابعة
DECLARE @ConstructionId INT = (SELECT Id FROM Companies WHERE TaxNumber = '987654321');
DECLARE @MaterialsId INT = (SELECT Id FROM Companies WHERE TaxNumber = '555666777');
DECLARE @ServicesId INT = (SELECT Id FROM Companies WHERE TaxNumber = '111222333');

PRINT 'تم إدراج الشركات التابعة بنجاح';

-- 3. إدراج دليل الحسابات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, ParentAccountID, CompanyID, IsActive, Level, Taxable, IsDeleted, CreatedAt)
VALUES
-- حسابات شركة المقاولات
('1001', N'الصندوق', 'Cash', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('1101', N'البنك - حساب جاري', 'Bank - Current Account', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('1201', N'الأصول الثابتة', 'Fixed Assets', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('1401', N'المخزون - مواد البناء', 'Inventory - Building Materials', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('1501', N'ضريبة القيمة المضافة المدخلة', 'VAT Input', 0, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('2001', N'الدائنون التجاريون', 'Accounts Payable', 1, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('2101', N'الرواتب المستحقة', 'Salaries Payable', 1, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('2201', N'ضريبة القيمة المضافة المستحقة', 'VAT Payable', 1, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('3001', N'رأس المال', 'Capital', 2, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('4001', N'إيرادات المقاولات', 'Construction Revenue', 3, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('4101', N'إيرادات أخرى', 'Other Revenue', 3, 1, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5001', N'تكلفة البضاعة المباعة', 'Cost of Goods Sold', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5101', N'مصروف الرواتب والأجور', 'Salaries & Wages Expense', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5201', N'مصروف الإيجارات', 'Rent Expense', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5301', N'مصروف الكهرباء والمياه', 'Utilities Expense', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5401', N'مصروف النقل والمواصلات', 'Transportation Expense', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),
('5501', N'مصروف الصيانة والإصلاح', 'Maintenance Expense', 4, 0, NULL, @ConstructionId, 1, 1, 0, 0, GETDATE()),

-- حسابات شركة المواد
('1001', N'الصندوق', 'Cash', 0, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('1101', N'البنك - حساب جاري', 'Bank - Current Account', 0, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('1401', N'المخزون - مواد البناء', 'Inventory - Building Materials', 0, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('1501', N'ضريبة القيمة المضافة المدخلة', 'VAT Input', 0, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('2001', N'الدائنون التجاريون', 'Accounts Payable', 1, 1, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('2201', N'ضريبة القيمة المضافة المستحقة', 'VAT Payable', 1, 1, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('3001', N'رأس المال', 'Capital', 2, 1, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('4001', N'مبيعات مواد البناء', 'Building Materials Sales', 3, 1, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE()),
('5001', N'تكلفة البضاعة المباعة', 'Cost of Goods Sold', 4, 0, NULL, @MaterialsId, 1, 1, 0, 0, GETDATE());

PRINT 'تم إدراج دليل الحسابات بنجاح';

-- 4. إدراج الموردين والعملاء
INSERT INTO Suppliers (SupplierCode, SupplierName, SupplierType, TaxNumber, CommercialRegister, Address, City, Phone, Email, CompanyId, PaymentTerms, CurrentBalance, IsActive, IsDeleted, CreatedAt)
VALUES
('SUP001', N'شركة الأسمنت الوطنية', 0, '111111111', 'CR111111', N'طرابلس - مصنع الأسمنت', N'طرابلس', '021111111', 'cement@national.com', @ConstructionId, 30, 0, 1, 0, GETDATE()),
('SUP002', N'مؤسسة الحديد والصلب', 0, '222222222', 'CR222222', N'طرابلس - منطقة الصناعة', N'طرابلس', '021222222', 'steel@iron.com', @ConstructionId, 45, 0, 1, 0, GETDATE()),
('SUP003', N'شركة الكهرباء والمياه', 2, '333333333', 'CR333333', N'طرابلس - مركز الخدمات', N'طرابلس', '021333333', 'electric@gov.ly', @ConstructionId, 15, 0, 1, 0, GETDATE()),
('SUP004', N'أنس سيرت لتجارة مواد البناء', 0, '555666777', 'CR555666', N'طرابلس - سوق مواد البناء', N'طرابلس', '021445566', 'materials@anassert.com', @ConstructionId, 30, 0, 1, 0, GETDATE());

INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, CommercialRegister, Address, City, Phone, Email, CompanyId, CreditLimit, CurrentBalance, PaymentTerms, IsActive, IsDeleted, CreatedAt)
VALUES
('CUS001', N'وزارة الإسكان والتعمير', 2, '999999999', 'CR999999', N'طرابلس - مبنى الوزارة', N'طرابلس', '021999999', 'housing@gov.ly', @ConstructionId, 10000000, 0, 90, 1, 0, GETDATE()),
('CUS002', N'أنس سيرت للمقاولات والإنشاءات', 1, '987654321', 'CR987654', N'طرابلس - منطقة الصناعية', N'طرابلس', '021112233', 'construction@anassert.com', @MaterialsId, 5000000, 0, 60, 1, 0, GETDATE()),
('CUS003', N'أنس سيرت للخدمات الهندسية', 1, '111222333', 'CR111222', N'طرابلس - منطقة المهن', N'طرابلس', '021778899', 'engineering@anassert.com', @MaterialsId, 2000000, 0, 45, 1, 0, GETDATE());

PRINT 'تم إدراج الموردين والعملاء بنجاح';

-- 5. إدراج المشاريع
INSERT INTO Projects (ProjectCode, ProjectName, CustomerId, CompanyId, ContractNumber, ContractValue, ContractDate, StartDate, EndDate, Status, ProjectManager, ProjectLocation, TotalBudget, ActualCost, RetentionPercentage, WarrantyPeriod, IsDeleted, CreatedAt)
VALUES
('PROJ-HOUSING-001', N'مشروع مجمع الزهور السكني', 1, @ConstructionId, 'CONT/HOUSING/2024/001', 25000000.00, '2024-01-15', '2024-02-01', '2025-12-31', 0, N'أحمد محمد علي', N'طرابلس - منطقة الزهور', 25000000.00, 0, 5, 24, 0, GETDATE()),
('PROJ-INTER-001', N'توريد مواد بناء لمشروع مجمع الزهور', 2, @MaterialsId, 'INT/SUPPLY/2024/001', 5000000.00, '2024-02-01', '2024-02-01', '2025-12-31', 0, N'فاطمة أحمد سالم', N'موقع المشروع - طرابلس', 5000000.00, 0, 0, 12, 0, GETDATE()),
('PROJ-SERV-001', N'خدمات استشارية هندسية للمشروع', 3, @ServicesId, 'INT/CONSULT/2024/001', 1000000.00, '2024-02-01', '2024-02-01', '2025-12-31', 0, N'محمد سالم عبدالله', N'موقع المشروع - طرابلس', 1000000.00, 0, 0, 12, 0, GETDATE());

PRINT 'تم إدراج المشاريع بنجاح';

-- 6. إدراج مراكز التكلفة
INSERT INTO CostCenters (CostCenterCode, CostCenterName, Type, ParentCostCenterID, CompanyId, ManagerID, Budget, IsActive, CreatedAt)
VALUES
('CC-CONST-001', N'مركز تكلفة مجمع الزهور', 0, NULL, @ConstructionId, NULL, 25000000.00, 1, GETDATE()),
('CC-MAT-001', N'مركز تكلفة توريد المواد', 0, NULL, @MaterialsId, NULL, 5000000.00, 1, GETDATE()),
('CC-SERV-001', N'مركز تكلفة الخدمات الهندسية', 0, NULL, @ServicesId, NULL, 1000000.00, 1, GETDATE());

-- الحصول على IDs مراكز التكلفة
DECLARE @ConstructionCC INT = (SELECT Id FROM CostCenters WHERE CostCenterCode = 'CC-CONST-001');
DECLARE @MaterialsCC INT = (SELECT Id FROM CostCenters WHERE CostCenterCode = 'CC-MAT-001');
DECLARE @ServicesCC INT = (SELECT Id FROM CostCenters WHERE CostCenterCode = 'CC-SERV-001');

PRINT 'تم إدراج مراكز التكلفة بنجاح';

-- 7. إدراج الموظفين
INSERT INTO Employees (EmployeeCode, EmployeeNameAR, NationalId, Position, Department, BasicSalary, BankAccountNumber, CompanyId, CostCenterId, IsActive, CreatedBy, CreatedAt)
VALUES
('EMP-CONST-001', N'أحمد محمد علي', '1234567890123', N'مدير مشاريع', N'إدارة المشاريع', 5000.00, '1234567890123456', @ConstructionId, @ConstructionCC, 1, 'System', GETDATE()),
('EMP-CONST-002', N'علي سالم حسن', '2345678901234', N'مهندس مدني', N'الهندسة المدنية', 3500.00, '2345678901234567', @ConstructionId, @ConstructionCC, 1, 'System', GETDATE()),
('EMP-CONST-003', N'فاطمة أحمد سالم', '3456789012345', N'مدير مبيعات', N'المبيعات', 2800.00, '3456789012345678', @MaterialsId, @MaterialsCC, 1, 'System', GETDATE()),
('EMP-SERV-001', N'محمد سالم عبدالله', '4567890123456', N'مهندس استشاري', N'الاستشارات الهندسية', 4200.00, '4567890123456789', @ServicesId, @ServicesCC, 1, 'System', GETDATE());

PRINT 'تم إدراج الموظفين بنجاح';

-- 8. إدراج الأصول الثابتة
INSERT INTO FixedAssets (AssetCode, AssetNameAR, AssetNameEN, AssetType, PurchaseDate, PurchaseCost, SalvageValue, UsefulLife, DepreciationMethod, CurrentBookValue, CompanyId, CostCenterId, ProjectId, Location, IsActive, CreatedBy, CreatedAt)
VALUES
('FA-CONST-001', N'حفارة كاتربيلر', 'Caterpillar Excavator', 1, '2024-01-01', 150000.00, 15000.00, 8, 0, 150000.00, @ConstructionId, @ConstructionCC, 1, N'موقع المشروع', 1, 'System', GETDATE()),
('FA-CONST-002', N'شاحنة نقل مواد', 'Material Transport Truck', 1, '2024-01-01', 80000.00, 8000.00, 6, 0, 80000.00, @ConstructionId, @ConstructionCC, 1, N'موقع المشروع', 1, 'System', GETDATE()),
('FA-CONST-003', N'مولد كهربائي', 'Electric Generator', 2, '2024-01-01', 25000.00, 2500.00, 5, 0, 25000.00, @ConstructionId, @ConstructionCC, 1, N'موقع المشروع', 1, 'System', GETDATE());

PRINT 'تم إدراج الأصول الثابتة بنجاح';

-- 9. إدراج المخزون
INSERT INTO InventoryItems (ItemCode, ItemNameAR, ItemNameEN, ItemType, UnitOfMeasure, UnitCost, SellingPrice, MinStockLevel, MaxStockLevel, CurrentStock, CompanyId, IsActive, CreatedBy, CreatedAt)
VALUES
('MAT001', N'أسمنت بورتلاندي', 'Portland Cement', 0, N'طن', 450.00, 500.00, 50, 200, 150, @MaterialsId, 1, 'System', GETDATE()),
('MAT002', N'حديد تسليح 12 مم', 'Rebar 12mm', 0, N'طن', 2800.00, 3000.00, 20, 100, 75, @MaterialsId, 1, 'System', GETDATE()),
('MAT003', N'رمل بناء', 'Building Sand', 0, N'م³', 80.00, 100.00, 100, 500, 300, @MaterialsId, 1, 'System', GETDATE()),
('MAT004', N'حصمة بناء', 'Building Gravel', 0, N'م³', 120.00, 140.00, 80, 400, 250, @MaterialsId, 1, 'System', GETDATE());

PRINT 'تم إدراج المخزون بنجاح';

-- 10. إدراج أوامر الدفع
INSERT INTO PaymentOrders (OrderNumber, SupplierId, CustomerId, CompanyId, PaymentDate, PaymentMethod, BankAccount, TotalAmount, Description, PaymentStatus, CreatedBy, CreatedAt)
VALUES
('PAY-INIT-001', 1, NULL, @ConstructionId, '2024-01-15', 1, '123456789', 50000.00, N'دفعة أولى للأسمنت', 0, 'System', GETDATE()),
('PAY-INIT-002', 2, NULL, @ConstructionId, '2024-01-20', 1, '123456789', 75000.00, N'دفعة أولى للحديد', 0, 'System', GETDATE());

PRINT 'تم إدراج أوامر الدفع بنجاح';

-- 11. إدراج الفواتير
INSERT INTO SupplierInvoices (InvoiceNumber, SupplierId, CompanyId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('SUP-INV-2024-001', 1, @ConstructionId, '2024-01-10', '2024-02-09', 50000.00, 5000.00, 55000.00, 55000.00, 1, 0, 'System', GETDATE()),
('SUP-INV-2024-002', 2, @ConstructionId, '2024-01-15', '2024-02-14', 75000.00, 7500.00, 82500.00, 82500.00, 1, 0, 'System', GETDATE()),
('SUP-INV-2024-003', 3, @ConstructionId, '2024-02-01', '2024-02-16', 15000.00, 1500.00, 16500.00, 16500.00, 1, 0, 'System', GETDATE());

INSERT INTO CustomerInvoices (InvoiceNumber, CustomerId, CompanyId, ProjectId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('INT-INV-2024-001', 2, @MaterialsId, 2, '2024-01-25', '2024-03-25', 150000.00, 15000.00, 165000.00, 165000.00, 1, 0, 'System', GETDATE()),
('INT-SERV-2024-001', 3, @ConstructionId, 3, '2024-02-01', '2024-03-03', 25000.00, 2500.00, 27500.00, 27500.00, 1, 0, 'System', GETDATE());

PRINT 'تم إدراج الفواتير بنجاح';

-- 12. إدراج القيود المحاسبية
INSERT INTO GeneralJournals (JournalNumber, JournalDate, CompanyId, Description, Type, ReferenceNumber, Status, TotalDebit, TotalCredit, CreatedBy, CreatedAt)
VALUES
('JV-2024-001', '2024-01-10', @ConstructionId, N'قيد شراء أسمنت من المورد المحلي', 0, 'SUP-INV-2024-001', 3, 55000.00, 55000.00, 'System', GETDATE()),
('JV-2024-002', '2024-01-15', @ConstructionId, N'قيد شراء حديد من المورد المحلي', 0, 'SUP-INV-2024-002', 3, 82500.00, 82500.00, 'System', GETDATE()),
('JV-2024-003', '2024-02-01', @ConstructionId, N'قيد فاتورة كهرباء ومياه', 0, 'SUP-INV-2024-003', 3, 16500.00, 16500.00, 'System', GETDATE()),
('JV-2024-004', '2024-01-25', @MaterialsId, N'قيد بيع مواد بناء لشركة المقاولات', 0, 'INT-INV-2024-001', 3, 165000.00, 165000.00, 'System', GETDATE()),
('JV-2024-005', '2024-02-01', @ConstructionId, N'قيد خدمات استشارية هندسية', 0, 'INT-SERV-2024-001', 3, 27500.00, 27500.00, 'System', GETDATE());

-- تفاصيل القيود
INSERT INTO EntryDetails (JournalId, AccountId, DebitAmount, CreditAmount, Description)
VALUES
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1401' AND CompanyID = @ConstructionId), 50000.00, 0, N'مدين مخزون أسمنت'),
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = @ConstructionId), 5000.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = @ConstructionId), 0, 55000.00, N'دائن دائنون تجاريون'),

(2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1401' AND CompanyID = @ConstructionId), 75000.00, 0, N'مدين مخزون حديد'),
(2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = @ConstructionId), 7500.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = @ConstructionId), 0, 82500.00, N'دائن دائنون تجاريون'),

(3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5301' AND CompanyID = @ConstructionId), 15000.00, 0, N'مدين مصروف كهرباء ومياه'),
(3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = @ConstructionId), 1500.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = @ConstructionId), 0, 16500.00, N'دائن دائنون تجاريون'),

(4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1001' AND CompanyID = @MaterialsId), 165000.00, 0, N'مدين الصندوق'),
(4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4001' AND CompanyID = @MaterialsId), 0, 150000.00, N'دائن إيرادات مبيعات'),
(4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2201' AND CompanyID = @MaterialsId), 0, 15000.00, N'دائن ضريبة القيمة المضافة المستحقة'),

(5, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5201' AND CompanyID = @ConstructionId), 25000.00, 0, N'مدين مصروف استشارات'),
(5, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = @ConstructionId), 2500.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(5, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = @ConstructionId), 0, 27500.00, N'دائن دائنون تجاريون');

-- ربط الفواتير بالقيود
UPDATE SupplierInvoices SET JournalID = 1 WHERE InvoiceNumber = 'SUP-INV-2024-001';
UPDATE SupplierInvoices SET JournalID = 2 WHERE InvoiceNumber = 'SUP-INV-2024-002';
UPDATE SupplierInvoices SET JournalID = 3 WHERE InvoiceNumber = 'SUP-INV-2024-003';
UPDATE CustomerInvoices SET JournalID = 4 WHERE InvoiceNumber = 'INT-INV-2024-001';
UPDATE CustomerInvoices SET JournalID = 5 WHERE InvoiceNumber = 'INT-SERV-2024-001';

PRINT 'تم إدراج القيود المحاسبية والتفاصيل بنجاح';

-- التحقق من صحة البيانات
PRINT '===================================================';
PRINT 'التحقق من البيانات المُدخلة:';
PRINT '===================================================';

SELECT 'الشركات' AS TableName, COUNT(*) AS Count FROM Companies
UNION ALL
SELECT 'الحسابات', COUNT(*) FROM ChartOfAccounts
UNION ALL
SELECT 'العملاء', COUNT(*) FROM Customers
UNION ALL
SELECT 'الموردين', COUNT(*) FROM Suppliers
UNION ALL
SELECT 'المشاريع', COUNT(*) FROM Projects
UNION ALL
SELECT 'الموظفين', COUNT(*) FROM Employees
UNION ALL
SELECT 'الأصول', COUNT(*) FROM FixedAssets
UNION ALL
SELECT 'المخزون', COUNT(*) FROM InventoryItems
UNION ALL
SELECT 'الفواتير', COUNT(*) FROM CustomerInvoices
UNION ALL
SELECT 'فواتير الموردين', COUNT(*) FROM SupplierInvoices
UNION ALL
SELECT 'القيود', COUNT(*) FROM GeneralJournals
UNION ALL
SELECT 'تفاصيل القيود', COUNT(*) FROM EntryDetails;

PRINT '';
PRINT '===================================================';
PRINT 'تم إصلاح جميع البيانات العربية المشوهة بنجاح! ✅';
PRINT '===================================================';
PRINT '';
PRINT 'البيانات الصحيحة الآن:';
PRINT '- ✅ الشركات والأسماء العربية سليمة';
PRINT '- ✅ الموردين والعملاء باللغة العربية';
PRINT '- ✅ المشاريع والمدراء بالعربية';
PRINT '- ✅ الموظفين والمواقع الصحيحة';
PRINT '- ✅ الأصول والمخزون كاملاً';
PRINT '- ✅ الفواتير والقيود محاسبية';
PRINT '';
PRINT 'السيناريو جاهز للاختبار والاستخدام! 🎉';

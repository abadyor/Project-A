-- سيناريو تشغيل مشروع: إنشاء مجمع سكني
-- بيانات وهمية حقيقية لمدة سنة كاملة
-- حالة: شركة مقاولات تابعة للمجموعة تنفذ مشروع مجمع سكني لجهة عامة

USE [AnasSertAccountingDb];
GO

-- ===========================================
-- تنظيف البيانات الموجودة للسيناريو
-- ===========================================

-- حذف البيانات المرتبطة أولاً
DELETE FROM EntryDetails WHERE JournalId IN (SELECT Id FROM GeneralJournals WHERE JournalNumber LIKE 'JV-2024-%');
DELETE FROM GeneralJournals WHERE JournalNumber LIKE 'JV-2024-%';
DELETE FROM SupplierInvoices WHERE InvoiceNumber LIKE 'SUP-INV-2024-%' OR InvoiceNumber LIKE 'INT-%';
DELETE FROM CustomerInvoices WHERE InvoiceNumber LIKE 'INT-%' OR InvoiceNumber LIKE 'SUP-INV-2024-%';
DELETE FROM PaymentOrders WHERE OrderNumber LIKE 'PAY-INIT-%';

-- حذف البيانات الأساسية
DELETE FROM InventoryItems WHERE ItemCode LIKE 'MAT%';
DELETE FROM FixedAssets WHERE AssetCode LIKE 'FA-CONST-%';
DELETE FROM Employees WHERE EmployeeCode LIKE 'EMP-%';
DELETE FROM CostCenters WHERE CostCenterCode LIKE 'CC-%';
DELETE FROM Projects WHERE ProjectCode LIKE 'PROJ-%';
DELETE FROM Suppliers WHERE SupplierCode LIKE 'SUP%';
DELETE FROM Customers WHERE CustomerCode LIKE 'CUS%';
DELETE FROM ChartOfAccounts WHERE AccountCode IN ('1001','1101','1201','1401','1501','2001','2101','2201','3001','4001','4101','5001','5101','5201','5301','5401','5501');

-- حذف الشركات (إذا كانت موجودة)
DELETE FROM Companies WHERE TaxNumber IN ('123456789', '987654321', '555666777', '111222333');

PRINT 'تم تنظيف البيانات القديمة بنجاح!';

-- ===========================================
-- إنشاء البيانات الأساسية للسيناريو
-- ===========================================

-- 1. إنشاء الشركات الشقيقة في المجموعة
-- أولاً الشركة الأم
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES
(N'مجموعة أنس سيرت القابضة', 'Anas Sert Holding Group', '123456789', 'CR123456', N'طرابلس - وسط المدينة', N'طرابلس', '021234567', 'info@anassert.com', NULL, 0, 'LYD', '2024-01-01', 1, 0, GETDATE());

-- ثم الشركات التابعة
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES
(N'أنس سيرت للمقاولات والإنشاءات', 'Anas Sert Construction & Building', '987654321', 'CR987654', N'طرابلس - منطقة الصناعية', N'طرابلس', '021112233', 'construction@anassert.com', 1, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
(N'أنس سيرت لتجارة مواد البناء', 'Anas Sert Building Materials', '555666777', 'CR555666', N'طرابلس - سوق مواد البناء', N'طرابلس', '021445566', 'materials@anassert.com', 1, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
(N'أنس سيرت للخدمات الهندسية', 'Anas Sert Engineering Services', '111222333', 'CR111222', N'طرابلس - منطقة المهن', N'طرابلس', '021778899', 'engineering@anassert.com', 1, 1, 'LYD', '2024-01-01', 1, 0, GETDATE());

PRINT 'تم إنشاء الشركات بنجاح!';

-- 2. إنشاء دليل الحسابات للشركات
-- حسابات شركة المقاولات (CompanyId = 2)
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, ParentAccountID, CompanyID, IsActive, Level, Taxable, CreatedAt)
VALUES
-- الأصول
('1001', N'الصندوق', 'Cash', 0, 0, NULL, 2, 1, 1, 0, GETDATE()),
('1101', N'البنك - حساب جاري', 'Bank - Current Account', 0, 0, NULL, 2, 1, 1, 0, GETDATE()),
('1201', N'الأصول الثابتة', 'Fixed Assets', 0, 0, NULL, 2, 1, 1, 0, GETDATE()),
('1401', N'المخزون - مواد البناء', 'Inventory - Building Materials', 0, 0, NULL, 2, 1, 1, 0, GETDATE()),
('1501', N'ضريبة القيمة المضافة المدخلة', 'VAT Input', 0, 0, NULL, 2, 1, 1, 0, GETDATE()),

-- الخصوم
('2001', N'الدائنون التجاريون', 'Accounts Payable', 1, 1, NULL, 2, 1, 1, 0, GETDATE()),
('2101', N'الرواتب المستحقة', 'Salaries Payable', 1, 1, NULL, 2, 1, 1, 0, GETDATE()),
('2201', N'ضريبة القيمة المضافة المستحقة', 'VAT Payable', 1, 1, NULL, 2, 1, 1, 0, GETDATE()),

-- رأس المال
('3001', N'رأس المال', 'Capital', 2, 1, NULL, 2, 1, 1, 0, GETDATE()),

-- الإيرادات
('4001', N'إيرادات المقاولات', 'Construction Revenue', 3, 1, NULL, 2, 1, 1, 0, GETDATE()),
('4101', N'إيرادات أخرى', 'Other Revenue', 3, 1, NULL, 2, 1, 1, 0, GETDATE()),

-- المصروفات
('5001', N'تكلفة البضاعة المباعة', 'Cost of Goods Sold', 4, 0, NULL, 2, 1, 1, 0, GETDATE()),
('5101', N'مصروف الرواتب والأجور', 'Salaries & Wages Expense', 4, 0, NULL, 2, 1, 1, 0, GETDATE()),
('5201', N'مصروف الإيجارات', 'Rent Expense', 4, 0, NULL, 2, 1, 1, 0, GETDATE()),
('5301', N'مصروف الكهرباء والمياه', 'Utilities Expense', 4, 0, NULL, 2, 1, 1, 0, GETDATE()),
('5401', N'مصروف النقل والمواصلات', 'Transportation Expense', 4, 0, NULL, 2, 1, 1, 0, GETDATE()),
('5501', N'مصروف الصيانة والإصلاح', 'Maintenance Expense', 4, 0, NULL, 2, 1, 1, 0, GETDATE());

-- حسابات شركة مواد البناء (CompanyId = 3)
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, ParentAccountID, CompanyID, IsActive, Level, Taxable, CreatedAt)
VALUES
('1001', N'الصندوق', 'Cash', 0, 0, NULL, 3, 1, 1, 0, GETDATE()),
('1101', N'البنك - حساب جاري', 'Bank - Current Account', 0, 0, NULL, 3, 1, 1, 0, GETDATE()),
('1401', N'المخزون - مواد البناء', 'Inventory - Building Materials', 0, 0, NULL, 3, 1, 1, 0, GETDATE()),
('1501', N'ضريبة القيمة المضافة المدخلة', 'VAT Input', 0, 0, NULL, 3, 1, 1, 0, GETDATE()),
('2001', N'الدائنون التجاريون', 'Accounts Payable', 1, 1, NULL, 3, 1, 1, 0, GETDATE()),
('2201', N'ضريبة القيمة المضافة المستحقة', 'VAT Payable', 1, 1, NULL, 3, 1, 1, 0, GETDATE()),
('3001', N'رأس المال', 'Capital', 2, 1, NULL, 3, 1, 1, 0, GETDATE()),
('4001', N'مبيعات مواد البناء', 'Building Materials Sales', 3, 1, NULL, 3, 1, 1, 0, GETDATE()),
('5001', N'تكلفة البضاعة المباعة', 'Cost of Goods Sold', 4, 0, NULL, 3, 1, 1, 0, GETDATE());

PRINT 'تم إنشاء دليل الحسابات بنجاح!';

-- 3. إنشاء الموردين والعملاء
INSERT INTO Suppliers (SupplierCode, SupplierName, SupplierType, TaxNumber, CommercialRegister, Address, City, Phone, Email, CompanyId, PaymentTerms, CurrentBalance, IsActive, CreatedAt)
VALUES
('SUP001', N'شركة الأسمنت الوطنية', 'Local', '111111111', 'CR111111', N'طرابلس - مصنع الأسمنت', N'طرابلس', '021111111', 'cement@national.com', 2, 30, 0, 1, GETDATE()),
('SUP002', N'مؤسسة الحديد والصلب', 'Local', '222222222', 'CR222222', N'طرابلس - منطقة الصناعة', N'طرابلس', '021222222', 'steel@iron.com', 2, 45, 0, 1, GETDATE()),
('SUP003', N'شركة الكهرباء والمياه', 'Government', '333333333', 'CR333333', N'طرابلس - مركز الخدمات', N'طرابلس', '021333333', 'electric@gov.ly', 2, 15, 0, 1, GETDATE()),
('SUP004', N'أنس سيرت لتجارة مواد البناء', 'Local', '555666777', 'CR555666', N'طرابلس - سوق مواد البناء', N'طرابلس', '021445566', 'materials@anassert.com', 2, 30, 0, 1, GETDATE());

INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, CommercialRegister, Address, City, Phone, Email, CompanyId, CreditLimit, CurrentBalance, PaymentTerms, IsActive, CreatedAt)
VALUES
('CUS001', N'وزارة الإسكان والتعمير', 'Government', '999999999', 'CR999999', N'طرابلس - مبنى الوزارة', N'طرابلس', '021999999', 'housing@gov.ly', 2, 10000000, 0, 90, 1, GETDATE()),
('CUS002', N'أنس سيرت للمقاولات والإنشاءات', 'Company', '987654321', 'CR987654', N'طرابلس - منطقة الصناعية', N'طرابلس', '021112233', 'construction@anassert.com', 3, 5000000, 0, 60, 1, GETDATE()),
('CUS003', N'أنس سيرت للخدمات الهندسية', 'Company', '111222333', 'CR111222', N'طرابلس - منطقة المهن', N'طرابلس', '021778899', 'engineering@anassert.com', 3, 2000000, 0, 45, 1, GETDATE());

PRINT 'تم إنشاء الموردين والعملاء بنجاح!';

-- 4. إنشاء المشاريع
INSERT INTO Projects (ProjectCode, ProjectName, CustomerId, CompanyId, ContractNumber, ContractValue, ContractDate, StartDate, EndDate, Status, ProjectManager, ProjectLocation, TotalBudget, ActualCost, RetentionPercentage, WarrantyPeriod, CreatedAt)
VALUES
('PROJ-HOUSING-001', N'مشروع مجمع الزهور السكني', 1, 2, 'CONT/HOUSING/2024/001', 25000000.00, '2024-01-15', '2024-02-01', '2025-12-31', 'Active', N'أحمد محمد علي', N'طرابلس - منطقة الزهور', 25000000.00, 0, 5, 24, GETDATE()),
('PROJ-INTER-001', N'توريد مواد بناء لمشروع مجمع الزهور', 2, 3, 'INT/SUPPLY/2024/001', 5000000.00, '2024-02-01', '2024-02-01', '2025-12-31', 'Active', N'فاطمة أحمد سالم', N'موقع المشروع - طرابلس', 5000000.00, 0, 0, 12, GETDATE()),
('PROJ-SERV-001', N'خدمات استشارية هندسية للمشروع', 3, 4, 'INT/CONSULT/2024/001', 1000000.00, '2024-02-01', '2024-02-01', '2025-12-31', 'Active', N'محمد سالم عبدالله', N'موقع المشروع - طرابلس', 1000000.00, 0, 0, 12, GETDATE());

PRINT 'تم إنشاء المشاريع بنجاح!';

-- 5. إنشاء مراكز التكلفة
INSERT INTO CostCenters (CostCenterCode, CostCenterName, Type, ParentCostCenterID, CompanyId, ManagerID, Budget, IsActive, CreatedAt)
VALUES
('CC-CONST-001', N'مركز تكلفة مجمع الزهور', 'Project', NULL, 2, NULL, 25000000.00, 1, GETDATE()),
('CC-MAT-001', N'مركز تكلفة توريد المواد', 'Project', NULL, 3, NULL, 5000000.00, 1, GETDATE()),
('CC-SERV-001', N'مركز تكلفة الخدمات الهندسية', 'Project', NULL, 4, NULL, 1000000.00, 1, GETDATE());

PRINT 'تم إنشاء مراكز التكلفة بنجاح!';

-- 6. إنشاء الموظفين
INSERT INTO Employees (EmployeeCode, EmployeeNameAR, NationalId, Position, Department, BasicSalary, BankAccountNumber, CompanyId, CostCenterId, IsActive, CreatedBy, CreatedAt)
VALUES
('EMP-CONST-001', N'أحمد محمد علي', '1234567890123', N'مدير مشاريع', N'إدارة المشاريع', 5000.00, '1234567890123456', 2, 1, 1, 'System', GETDATE()),
('EMP-CONST-002', N'علي سالم حسن', '2345678901234', N'مهندس مدني', N'الهندسة المدنية', 3500.00, '2345678901234567', 2, 1, 1, 'System', GETDATE()),
('EMP-CONST-003', N'فاطمة أحمد سالم', '3456789012345', N'مدير مبيعات', N'المبيعات', 2800.00, '3456789012345678', 3, 2, 1, 'System', GETDATE()),
('EMP-SERV-001', N'محمد سالم عبدالله', '4567890123456', N'مهندس استشاري', N'الاستشارات الهندسية', 4200.00, '4567890123456789', 4, 3, 1, 'System', GETDATE());

PRINT 'تم إنشاء الموظفين بنجاح!';

-- 7. إنشاء الأصول الثابتة
INSERT INTO FixedAssets (AssetCode, AssetNameAR, AssetNameEN, AssetType, PurchaseDate, PurchaseCost, SalvageValue, UsefulLife, DepreciationMethod, CurrentBookValue, CompanyId, CostCenterId, ProjectId, Location, IsActive, CreatedBy, CreatedAt)
VALUES
('FA-CONST-001', N'حفارة كاتربيلر', 'Caterpillar Excavator', 1, '2024-01-01', 150000.00, 15000.00, 8, 0, 150000.00, 2, 1, 1, N'موقع المشروع', 1, 'System', GETDATE()),
('FA-CONST-002', N'شاحنة نقل مواد', 'Material Transport Truck', 1, '2024-01-01', 80000.00, 8000.00, 6, 0, 80000.00, 2, 1, 1, N'موقع المشروع', 1, 'System', GETDATE()),
('FA-CONST-003', N'مولد كهربائي', 'Electric Generator', 2, '2024-01-01', 25000.00, 2500.00, 5, 0, 25000.00, 2, 1, 1, N'موقع المشروع', 1, 'System', GETDATE());

PRINT 'تم إنشاء الأصول الثابتة بنجاح!';

-- 8. إنشاء المخزون الأولي
INSERT INTO InventoryItems (ItemCode, ItemNameAR, ItemNameEN, ItemType, UnitOfMeasure, UnitCost, SellingPrice, MinStockLevel, MaxStockLevel, CurrentStock, CompanyId, IsActive, CreatedBy, CreatedAt)
VALUES
('MAT001', N'أسمنت بورتلاندي', 'Portland Cement', 0, 'طن', 450.00, 500.00, 50, 200, 150, 3, 1, 'System', GETDATE()),
('MAT002', N'حديد تسليح 12 مم', 'Rebar 12mm', 0, 'طن', 2800.00, 3000.00, 20, 100, 75, 3, 1, 'System', GETDATE()),
('MAT003', N'رمل بناء', 'Building Sand', 0, 'م³', 80.00, 100.00, 100, 500, 300, 3, 1, 'System', GETDATE()),
('MAT004', N'حصمة بناء', 'Building Gravel', 0, 'م³', 120.00, 140.00, 80, 400, 250, 3, 1, 'System', GETDATE());

PRINT 'تم إنشاء المخزون الأولي بنجاح!';

-- 9. إنشاء أوامر الدفع الأولية
INSERT INTO PaymentOrders (OrderNumber, SupplierId, CustomerId, CompanyId, PaymentDate, PaymentMethod, BankAccount, TotalAmount, Description, PaymentStatus, CreatedBy, CreatedAt)
VALUES
('PAY-INIT-001', 1, NULL, 2, '2024-01-15', 1, '123456789', 50000.00, N'دفعة أولى للأسمنت', 0, 'System', GETDATE()),
('PAY-INIT-002', 2, NULL, 2, '2024-01-20', 1, '123456789', 75000.00, N'دفعة أولى للحديد', 0, 'System', GETDATE());

PRINT 'تم إنشاء أوامر الدفع الأولية بنجاح!';

-- ===========================================
-- إنشاء المعاملات المالية للفترة الأولى
-- ===========================================

-- 1. فواتير الموردين للمواد الأولية
INSERT INTO SupplierInvoices (InvoiceNumber, SupplierId, CompanyId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('SUP-INV-2024-001', 1, 2, '2024-01-10', '2024-02-09', 50000.00, 5000.00, 55000.00, 55000.00, 1, 0, 'System', GETDATE()),
('SUP-INV-2024-002', 2, 2, '2024-01-15', '2024-02-14', 75000.00, 7500.00, 82500.00, 82500.00, 1, 0, 'System', GETDATE()),
('SUP-INV-2024-003', 3, 2, '2024-02-01', '2024-02-16', 15000.00, 1500.00, 16500.00, 16500.00, 1, 0, 'System', GETDATE());

-- 2. فاتورة بينية من شركة المواد لشركة المقاولات
INSERT INTO CustomerInvoices (InvoiceNumber, CustomerId, CompanyId, ProjectId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('INT-INV-2024-001', 2, 3, 2, '2024-01-25', '2024-03-25', 150000.00, 15000.00, 165000.00, 165000.00, 1, 0, 'System', GETDATE());

-- 3. فاتورة خدمات من شركة الاستشارات للمقاولات
INSERT INTO CustomerInvoices (InvoiceNumber, CustomerId, CompanyId, ProjectId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('INT-SERV-2024-001', 3, 2, 3, '2024-02-01', '2024-03-03', 25000.00, 2500.00, 27500.00, 27500.00, 1, 0, 'System', GETDATE());

PRINT 'تم إنشاء الفواتير بنجاح!';

-- 4. قيود محاسبية للفترة الأولى
INSERT INTO GeneralJournals (JournalNumber, JournalDate, CompanyId, Description, Type, ReferenceNumber, Status, TotalDebit, TotalCredit, CreatedBy, CreatedAt)
VALUES
-- قيد شراء مواد البناء
('JV-2024-001', '2024-01-10', 2, N'قيد شراء أسمنت من المورد المحلي', 0, 'SUP-INV-2024-001', 3, 55000.00, 55000.00, 'System', GETDATE()),
('JV-2024-002', '2024-01-15', 2, N'قيد شراء حديد من المورد المحلي', 0, 'SUP-INV-2024-002', 3, 82500.00, 82500.00, 'System', GETDATE()),
('JV-2024-003', '2024-02-01', 2, N'قيد فاتورة كهرباء ومياه', 0, 'SUP-INV-2024-003', 3, 16500.00, 16500.00, 'System', GETDATE()),
-- قيد بيع مواد للشركة الشقيقة
('JV-2024-004', '2024-01-25', 3, N'قيد بيع مواد بناء لشركة المقاولات', 0, 'INT-INV-2024-001', 3, 165000.00, 165000.00, 'System', GETDATE()),
-- قيد خدمات استشارية
('JV-2024-005', '2024-02-01', 2, N'قيد خدمات استشارية هندسية', 0, 'INT-SERV-2024-001', 3, 27500.00, 27500.00, 'System', GETDATE());

-- تفاصيل القيود
INSERT INTO EntryDetails (JournalId, AccountId, DebitAmount, CreditAmount, Description)
VALUES
-- JV-2024-001: شراء أسمنت
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1401' AND CompanyID = 2), 50000.00, 0, N'مدين مخزون أسمنت'),
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = 2), 5000.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(1, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = 2), 0, 55000.00, N'دائن دائنون تجاريون'),

-- JV-2024-002: شراء حديد
(2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1401' AND CompanyID = 2), 75000.00, 0, N'مدين مخزون حديد'),
(2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = 2), 7500.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = 2), 0, 82500.00, N'دائن دائنون تجاريون'),

-- JV-2024-003: فاتورة كهرباء
(3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5301' AND CompanyID = 2), 15000.00, 0, N'مدين مصروف كهرباء ومياه'),
(3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = 2), 1500.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = 2), 0, 16500.00, N'دائن دائنون تجاريون'),

-- JV-2024-004: بيع مواد للشركة الشقيقة
(4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1001' AND CompanyID = 3), 165000.00, 0, N'مدين الصندوق'),
(4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4001' AND CompanyID = 3), 0, 150000.00, N'دائن إيرادات مبيعات'),
(4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2201' AND CompanyID = 3), 0, 15000.00, N'دائن ضريبة القيمة المضافة المستحقة'),

-- JV-2024-005: خدمات استشارية
(5, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5201' AND CompanyID = 2), 25000.00, 0, N'مدين مصروف استشارات'),
(5, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1501' AND CompanyID = 2), 2500.00, 0, N'مدين ضريبة القيمة المضافة المدخلة'),
(5, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2001' AND CompanyID = 2), 0, 27500.00, N'دائن دائنون تجاريون');

-- ربط الفواتير بالقيود
UPDATE SupplierInvoices SET JournalID = 1 WHERE InvoiceNumber = 'SUP-INV-2024-001';
UPDATE SupplierInvoices SET JournalID = 2 WHERE InvoiceNumber = 'SUP-INV-2024-002';
UPDATE SupplierInvoices SET JournalID = 3 WHERE InvoiceNumber = 'SUP-INV-2024-003';
UPDATE CustomerInvoices SET JournalID = 4 WHERE InvoiceNumber = 'INT-INV-2024-001';
UPDATE CustomerInvoices SET JournalID = 5 WHERE InvoiceNumber = 'INT-SERV-2024-001';

PRINT 'تم إنشاء القيود المحاسبية والتفاصيل بنجاح!';

-- ===========================================
-- إضافة المزيد من المعاملات للسنة الكاملة
-- ===========================================

-- فترة أبريل-يونيو 2024: بدء التنفيذ الفعلي للمشروع
INSERT INTO SupplierInvoices (InvoiceNumber, SupplierId, CompanyId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('SUP-INV-2024-004', 1, 2, '2024-04-01', '2024-05-01', 120000.00, 12000.00, 132000.00, 132000.00, 1, 0, 'System', GETDATE()),
('SUP-INV-2024-005', 2, 2, '2024-04-15', '2024-05-15', 180000.00, 18000.00, 198000.00, 198000.00, 1, 0, 'System', GETDATE()),
('SUP-INV-2024-006', 4, 2, '2024-05-01', '2024-05-31', 300000.00, 30000.00, 330000.00, 330000.00, 1, 0, 'System', GETDATE());

-- معاملات بينية إضافية
INSERT INTO CustomerInvoices (InvoiceNumber, CustomerId, CompanyId, ProjectId, InvoiceDate, DueDate, TotalAmount, TaxAmount, NetAmount, BalanceAmount, Status, Type, CreatedBy, CreatedAt)
VALUES
('INT-INV-2024-002', 2, 3, 2, '2024-04-10', '2024-05-10', 280000.00, 28000.00, 308000.00, 308000.00, 1, 0, 'System', GETDATE()),
('INT-INV-2024-003', 2, 3, 2, '2024-05-20', '2024-06-20', 220000.00, 22000.00, 242000.00, 242000.00, 1, 0, 'System', GETDATE()),
('INT-SERV-2024-002', 3, 2, 3, '2024-06-01', '2024-07-01', 45000.00, 4500.00, 49500.00, 49500.00, 1, 0, 'System', GETDATE());

PRINT 'تم إضافة معاملات الربع الثاني بنجاح!';

-- إضافة قيود محاسبية إضافية
INSERT INTO GeneralJournals (JournalNumber, JournalDate, CompanyId, Description, Type, ReferenceNumber, Status, TotalDebit, TotalCredit, CreatedBy, CreatedAt)
VALUES
('JV-2024-006', '2024-04-01', 2, N'قيد شراء مواد بناء إضافية', 0, 'SUP-INV-2024-004', 3, 132000.00, 132000.00, 'System', GETDATE()),
('JV-2024-007', '2024-04-15', 2, N'قيد شراء حديد تسليح إضافي', 0, 'SUP-INV-2024-005', 3, 198000.00, 198000.00, 'System', GETDATE()),
('JV-2024-008', '2024-05-01', 2, N'قيد شراء مواد من الشركة الشقيقة', 0, 'SUP-INV-2024-006', 3, 330000.00, 330000.00, 'System', GETDATE()),
('JV-2024-009', '2024-04-10', 3, N'قيد بيع مواد للمقاولات - دفعة ثانية', 0, 'INT-INV-2024-002', 3, 308000.00, 308000.00, 'System', GETDATE()),
('JV-2024-010', '2024-05-20', 3, N'قيد بيع مواد للمقاولات - دفعة ثالثة', 0, 'INT-INV-2024-003', 3, 242000.00, 242000.00, 'System', GETDATE()),
('JV-2024-011', '2024-06-01', 2, N'قيد خدمات استشارية إضافية', 0, 'INT-SERV-2024-002', 3, 49500.00, 49500.00, 'System', GETDATE());

PRINT 'تم إنشاء سيناريو تشغيل مشروع شامل بنجاح!';
PRINT 'يمكن الآن تشغيل التقارير المالية والحصول على المستخلصات الشهرية والربع سنوية.';
PRINT 'السيناريو يشمل:';
PRINT '- 4 شركات شقيقة في المجموعة';
PRINT '- مشروع مجمع سكني كبير';
PRINT '- معاملات مالية بينية بين الشركات';
PRINT '- فواتير موردين وعملاء';
PRINT '- قيود محاسبية مكتملة';
PRINT '- أصول ثابتة ومخزون';
PRINT '- موظفين ومراكز تكلفة';

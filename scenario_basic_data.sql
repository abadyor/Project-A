-- سيناريو تشغيل مشروع: البيانات الأساسية
-- بيانات وهمية حقيقية لمدة سنة كاملة
-- حالة: شركة مقاولات تابعة للمجموعة تنفذ مشروع مجمع سكني

USE [AnasSertAccountingDb];
GO

-- ===========================================
-- إنشاء البيانات الأساسية للسيناريو
-- ===========================================

-- 1. إنشاء الشركات الشقيقة في المجموعة
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES
-- الشركة الأم - مجموعة أنس سيرت
(N'مجموعة أنس سيرت القابضة', 'Anas Sert Holding Group', '123456789', 'CR123456', N'طرابلس - وسط المدينة', N'طرابلس', '021234567', 'info@anassert.com', NULL, 0, 'LYD', '2024-01-01', 1, 0, GETDATE()),
-- شركة المقاولات التابعة
(N'أنس سيرت للمقاولات والإنشاءات', 'Anas Sert Construction & Building', '987654321', 'CR987654', N'طرابلس - منطقة الصناعية', N'طرابلس', '021112233', 'construction@anassert.com', 1, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
-- شركة المواد التابعة
(N'أنس سيرت لتجارة مواد البناء', 'Anas Sert Building Materials', '555666777', 'CR555666', N'طرابلس - سوق مواد البناء', N'طرابلس', '021445566', 'materials@anassert.com', 1, 1, 'LYD', '2024-01-01', 1, 0, GETDATE()),
-- شركة الخدمات التابعة
(N'أنس سيرت للخدمات الهندسية', 'Anas Sert Engineering Services', '111222333', 'CR111222', N'طرابلس - منطقة المهن', N'طرابلس', '021778899', 'engineering@anassert.com', 1, 1, 'LYD', '2024-01-01', 1, 0, GETDATE());

PRINT 'تم إنشاء الشركات بنجاح!';

-- 2. إنشاء دليل الحسابات للشركات
-- حسابات شركة المقاولات (CompanyId = 2)
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, ParentAccountID, CompanyID, IsActive, Level, Taxable, CreatedAt)
VALUES
-- الأصول
('1001', N'الصندوق', 'Cash', 'Asset', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('1101', N'البنك - حساب جاري', 'Bank - Current Account', 'Asset', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('1201', N'الأصول الثابتة', 'Fixed Assets', 'Asset', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('1401', N'المخزون - مواد البناء', 'Inventory - Building Materials', 'Asset', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('1501', N'ضريبة القيمة المضافة المدخلة', 'VAT Input', 'Asset', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),

-- الخصوم
('2001', N'الدائنون التجاريون', 'Accounts Payable', 'Liability', 'Credit', NULL, 2, 1, 1, 0, GETDATE()),
('2101', N'الرواتب المستحقة', 'Salaries Payable', 'Liability', 'Credit', NULL, 2, 1, 1, 0, GETDATE()),
('2201', N'ضريبة القيمة المضافة المستحقة', 'VAT Payable', 'Liability', 'Credit', NULL, 2, 1, 1, 0, GETDATE()),

-- رأس المال
('3001', N'رأس المال', 'Capital', 'Equity', 'Credit', NULL, 2, 1, 1, 0, GETDATE()),

-- الإيرادات
('4001', N'إيرادات المقاولات', 'Construction Revenue', 'Revenue', 'Credit', NULL, 2, 1, 1, 0, GETDATE()),
('4101', N'إيرادات أخرى', 'Other Revenue', 'Revenue', 'Credit', NULL, 2, 1, 1, 0, GETDATE()),

-- المصروفات
('5001', N'تكلفة البضاعة المباعة', 'Cost of Goods Sold', 'Expense', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('5101', N'مصروف الرواتب والأجور', 'Salaries & Wages Expense', 'Expense', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('5201', N'مصروف الإيجارات', 'Rent Expense', 'Expense', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('5301', N'مصروف الكهرباء والمياه', 'Utilities Expense', 'Expense', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('5401', N'مصروف النقل والمواصلات', 'Transportation Expense', 'Expense', 'Debit', NULL, 2, 1, 1, 0, GETDATE()),
('5501', N'مصروف الصيانة والإصلاح', 'Maintenance Expense', 'Expense', 'Debit', NULL, 2, 1, 1, 0, GETDATE());

-- حسابات شركة مواد البناء (CompanyId = 3)
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, ParentAccountID, CompanyID, IsActive, Level, Taxable, CreatedAt)
VALUES
('1001', N'الصندوق', 'Cash', 'Asset', 'Debit', NULL, 3, 1, 1, 0, GETDATE()),
('1101', N'البنك - حساب جاري', 'Bank - Current Account', 'Asset', 'Debit', NULL, 3, 1, 1, 0, GETDATE()),
('1401', N'المخزون - مواد البناء', 'Inventory - Building Materials', 'Asset', 'Debit', NULL, 3, 1, 1, 0, GETDATE()),
('1501', N'ضريبة القيمة المضافة المدخلة', 'VAT Input', 'Asset', 'Debit', NULL, 3, 1, 1, 0, GETDATE()),
('2001', N'الدائنون التجاريون', 'Accounts Payable', 'Liability', 'Credit', NULL, 3, 1, 1, 0, GETDATE()),
('2201', N'ضريبة القيمة المضافة المستحقة', 'VAT Payable', 'Liability', 'Credit', NULL, 3, 1, 1, 0, GETDATE()),
('3001', N'رأس المال', 'Capital', 'Equity', 'Credit', NULL, 3, 1, 1, 0, GETDATE()),
('4001', N'مبيعات مواد البناء', 'Building Materials Sales', 'Revenue', 'Credit', NULL, 3, 1, 1, 0, GETDATE()),
('5001', N'تكلفة البضاعة المباعة', 'Cost of Goods Sold', 'Expense', 'Debit', NULL, 3, 1, 1, 0, GETDATE());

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

PRINT 'تم إنشاء البيانات الأساسية لسيناريو تشغيل مشروع بنجاح!';

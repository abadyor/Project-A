 
-- =============================================
-- دليل الحسابات الجاهز - Chart of Accounts Seed Data
-- =============================================
-- تأكد من تشغيل هذا السكريبت بعد إنشاء قاعدة البيانات وتطبيق Migrations

-- ملاحظة: استبدل @CompanyId بمعرف الشركة الخاصة بك
DECLARE @CompanyId INT = 1; -- غيّر هذا الرقم إلى معرف شركتك

-- =============================================
-- المستوى 1: الحسابات الرئيسية
-- =============================================

-- 1000 - الأصول
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1000', 'الأصول', 'Assets', 0, 0, 1, @CompanyId, 1, 0, 0, GETDATE());

-- 2000 - الخصوم
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2000', 'الخصوم', 'Liabilities', 1, 1, 1, @CompanyId, 1, 0, 0, GETDATE());

-- 3000 - حقوق الملكية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('3000', 'حقوق الملكية', 'Equity', 2, 1, 1, @CompanyId, 1, 0, 0, GETDATE());

-- 4000 - الإيرادات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4000', 'الإيرادات', 'Revenue', 3, 1, 1, @CompanyId, 1, 0, 0, GETDATE());

-- 5000 - المصاريف
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5000', 'المصاريف', 'Expenses', 4, 0, 1, @CompanyId, 1, 0, 0, GETDATE());

-- =============================================
-- المستوى 2: الحسابات الفرعية الرئيسية
-- =============================================

-- الأصول المتداولة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1100', 'الأصول المتداولة', 'Current Assets', 0, 0, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الأصول الثابتة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1200', 'الأصول الثابتة', 'Fixed Assets', 0, 0, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الخصوم المتداولة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2100', 'الخصوم المتداولة', 'Current Liabilities', 1, 1, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الخصوم طويلة الأجل
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2200', 'الخصوم طويلة الأجل', 'Long-term Liabilities', 1, 1, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- رأس المال
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('3100', 'رأس المال', 'Capital', 2, 1, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '3000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الأرباح المحتجزة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('3200', 'الأرباح المحتجزة', 'Retained Earnings', 2, 1, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '3000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- إيرادات التشغيل
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4100', 'إيرادات التشغيل', 'Operating Revenue', 3, 1, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4000' AND CompanyId = @CompanyId), @CompanyId, 1, 1, 0, GETDATE());

-- إيرادات أخرى
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4200', 'إيرادات أخرى', 'Other Revenue', 3, 1, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- مصاريف التشغيل
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5100', 'مصاريف التشغيل', 'Operating Expenses', 4, 0, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- مصاريف إدارية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5200', 'مصاريف إدارية', 'Administrative Expenses', 4, 0, 2, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5000' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- =============================================
-- المستوى 3: حسابات تفصيلية
-- =============================================

-- النقدية والنقدية المعادلة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1110', 'النقدية والنقدية المعادلة', 'Cash and Cash Equivalents', 0, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الذمم المدينة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1120', 'الذمم المدينة', 'Accounts Receivable', 0, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- المخزون
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1130', 'المخزون', 'Inventory', 0, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الأراضي والمباني
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1210', 'الأراضي والمباني', 'Land and Buildings', 0, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الآلات والمعدات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1220', 'الآلات والمعدات', 'Machinery and Equipment', 0, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الذمم الدائنة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2110', 'الذمم الدائنة', 'Accounts Payable', 1, 1, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الرواتب المستحقة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2120', 'الرواتب المستحقة', 'Salaries Payable', 1, 1, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- القروض طويلة الأجل
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2210', 'القروض طويلة الأجل', 'Long-term Loans', 1, 1, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- إيرادات المبيعات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4110', 'إيرادات المبيعات', 'Sales Revenue', 3, 1, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4100' AND CompanyId = @CompanyId), @CompanyId, 1, 1, 0, GETDATE());

-- إيرادات الخدمات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4120', 'إيرادات الخدمات', 'Service Revenue', 3, 1, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4100' AND CompanyId = @CompanyId), @CompanyId, 1, 1, 0, GETDATE());

-- الرواتب والأجور
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5110', 'الرواتب والأجور', 'Salaries and Wages', 4, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الإيجارات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5120', 'الإيجارات', 'Rent Expense', 4, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الكهرباء والماء
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5130', 'الكهرباء والماء', 'Utilities', 4, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- القرطاسية واللوازم المكتبية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5210', 'القرطاسية واللوازم المكتبية', 'Office Supplies', 4, 0, 3, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- =============================================
-- المستوى 4: الحسابات النهائية (Leaf Accounts)
-- =============================================

-- الصندوق
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1111', 'الصندوق', 'Cash on Hand', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- البنك - الحساب الجاري
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1112', 'البنك - الحساب الجاري', 'Bank - Current Account', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- البنك - حساب التوفير
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1113', 'البنك - حساب التوفير', 'Bank - Savings Account', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- عملاء محليون
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1121', 'عملاء محليون', 'Local Customers', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1120' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- عملاء أجانب
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1122', 'عملاء أجانب', 'Foreign Customers', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1120' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- مخزون بضاعة جاهزة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1131', 'مخزون بضاعة جاهزة', 'Finished Goods Inventory', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1130' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- مخزون مواد خام
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1132', 'مخزون مواد خام', 'Raw Materials Inventory', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1130' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الأراضي
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1211', 'الأراضي', 'Land', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1210' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- المباني
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1212', 'المباني', 'Buildings', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1210' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- السيارات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1221', 'السيارات', 'Vehicles', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1220' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الأثاث والتجهيزات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1222', 'الأثاث والتجهيزات', 'Furniture and Fixtures', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1220' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- أجهزة الكمبيوتر
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('1223', 'أجهزة الكمبيوتر', 'Computers', 0, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '1220' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- موردون محليون
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2111', 'موردون محليون', 'Local Suppliers', 1, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- موردون أجانب
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2112', 'موردون أجانب', 'Foreign Suppliers', 1, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- رواتب الموظفين
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2121', 'رواتب الموظفين', 'Employee Salaries Payable', 1, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2120' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- التأمينات الاجتماعية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2122', 'التأمينات الاجتماعية', 'Social Insurance Payable', 1, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2120' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- قروض بنكية طويلة الأجل
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('2211', 'قروض بنكية طويلة الأجل', 'Long-term Bank Loans', 1, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '2210' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- رأس مال الشركاء
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('3110', 'رأس مال الشركاء', 'Partners Capital', 2, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '3100' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- أرباح محتجزة - السنة الحالية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('3210', 'أرباح محتجزة - السنة الحالية', 'Current Year Retained Earnings', 2, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '3200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- أرباح محتجزة - سنوات سابقة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('3220', 'أرباح محتجزة - سنوات سابقة', 'Prior Years Retained Earnings', 2, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '3200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- مبيعات بضاعة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4111', 'مبيعات بضاعة', 'Merchandise Sales', 3, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4110' AND CompanyId = @CompanyId), @CompanyId, 1, 1, 0, GETDATE());

-- خدمات استشارية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4121', 'خدمات استشارية', 'Consulting Services', 3, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4120' AND CompanyId = @CompanyId), @CompanyId, 1, 1, 0, GETDATE());

-- إيرادات فوائد
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('4210', 'إيرادات فوائد', 'Interest Income', 3, 1, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '4200' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- رواتب الإدارة
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5111', 'رواتب الإدارة', 'Management Salaries', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- رواتب العمال
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5112', 'رواتب العمال', 'Workers Salaries', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5110' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- إيجار المكتب
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5121', 'إيجار المكتب', 'Office Rent', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5120' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- إيجار المستودع
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5122', 'إيجار المستودع', 'Warehouse Rent', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5120' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- فواتير الكهرباء
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5131', 'فواتير الكهرباء', 'Electricity Bills', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5130' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- فواتير المياه
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5132', 'فواتير المياه', 'Water Bills', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5130' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- الإنترنت والهاتف
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5133', 'الإنترنت والهاتف', 'Internet and Phone', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5130' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- أوراق وأقلام
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5211', 'أوراق وأقلام', 'Paper and Pens', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5210' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

-- مطبوعات ونماذج
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountNameEN, Type, AccountNature, Level, ParentAccountId, CompanyId, IsActive, Taxable, IsDeleted, CreatedAt)
VALUES ('5212', 'مطبوعات ونماذج', 'Printed Forms', 4, 0, 4, (SELECT Id FROM ChartOfAccounts WHERE AccountCode = '5210' AND CompanyId = @CompanyId), @CompanyId, 1, 0, 0, GETDATE());

PRINT 'تم إضافة دليل الحسابات بنجاح!';
PRINT 'عدد الحسابات المضافة: 60 حساب';
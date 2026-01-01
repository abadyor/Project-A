-- حذف جميع البيانات من قاعدة البيانات
-- هذا السكريبت يحذف جميع البيانات مع الحفاظ على هيكل الجداول

-- تعطيل القيود المرجعية مؤقتاً
EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'
GO

-- حذف البيانات بالترتيب الصحيح (من الأوراق إلى الجذور)
DELETE FROM AssetDepreciations;
DELETE FROM BankStatements;
DELETE FROM BankAccounts;
DELETE FROM ClosingEntries;
DELETE FROM ConsolidationEntries;
DELETE FROM ConsolidationCompanies;
DELETE FROM ConsolidationRuns;
DELETE FROM CostAllocationDetails;
DELETE FROM CostAllocations;
DELETE FROM CostCenters;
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
DELETE FROM InventoryTransactions;
DELETE FROM InventoryItems;
DELETE FROM InvoiceTaxes;
DELETE FROM PaymentOrders;
DELETE FROM Payrolls;
DELETE FROM ProjectBudgets;
DELETE FROM ProjectProvisions;
DELETE FROM Projects;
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
DELETE FROM Companies;

-- إعادة تعيين هوية الجداول
DBCC CHECKIDENT ('AssetDepreciations', RESEED, 0);
DBCC CHECKIDENT ('BankStatements', RESEED, 0);
DBCC CHECKIDENT ('BankAccounts', RESEED, 0);
DBCC CHECKIDENT ('ClosingEntries', RESEED, 0);
DBCC CHECKIDENT ('ConsolidationEntries', RESEED, 0);
DBCC CHECKIDENT ('ConsolidationCompanies', RESEED, 0);
DBCC CHECKIDENT ('ConsolidationRuns', RESEED, 0);
DBCC CHECKIDENT ('CostAllocationDetails', RESEED, 0);
DBCC CHECKIDENT ('CostAllocations', RESEED, 0);
DBCC CHECKIDENT ('CostCenters', RESEED, 0);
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
DBCC CHECKIDENT ('InventoryTransactions', RESEED, 0);
DBCC CHECKIDENT ('InventoryItems', RESEED, 0);
DBCC CHECKIDENT ('InvoiceTaxes', RESEED, 0);
DBCC CHECKIDENT ('PaymentOrders', RESEED, 0);
DBCC CHECKIDENT ('Payrolls', RESEED, 0);
DBCC CHECKIDENT ('ProjectBudgets', RESEED, 0);
DBCC CHECKIDENT ('ProjectProvisions', RESEED, 0);
DBCC CHECKIDENT ('Projects', RESEED, 0);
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
DBCC CHECKIDENT ('Permissions', RESEED, 0);
DBCC CHECKIDENT ('Companies', RESEED, 0);

-- تفعيل القيود المرجعية مرة أخرى
EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT ALL'
GO

PRINT N'تم حذف جميع البيانات من قاعدة البيانات بنجاح!'
PRINT N'جميع الجداول فارغة الآن وجاهزة لإدخال بيانات جديدة.'






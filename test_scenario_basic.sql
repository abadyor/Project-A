-- اختبار بسيط للبيانات الأساسية للسيناريو

USE [AnasSertAccountingDb];
GO

-- إنشاء شركة واحدة فقط للاختبار
INSERT INTO Companies (CompanyName, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, ParentCompanyId, Type, CurrencyCode, FiscalYearStart, IsActive, IsDeleted, CreatedAt)
VALUES
(N'مجموعة أنس سيرت القابضة', 'Anas Sert Holding Group', '123456789', 'CR123456', N'طرابلس - وسط المدينة', N'طرابلس', '021234567', 'info@anassert.com', NULL, 0, 'LYD', '2024-01-01', 1, 0, GETDATE());

PRINT 'تم إنشاء بيانات الاختبار بنجاح!';

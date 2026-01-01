-- دليل لإدراج بيانات عربية صحيحة في قاعدة البيانات

/*
طريقة إدراج النصوص العربية الصحيحة:

1. استخدم حرف N قبل النصوص العربية للتأكد من الترميز الصحيح
   مثال: N'شركة أنس سيرت للتقنية'

2. تأكد من أن قاعدة البيانات تدعم الترميز العربي
   - Collation: يجب أن يكون Arabic_CI_AS أو مشابه
   - استخدم NVARCHAR بدلاً من VARCHAR للحقول النصية

3. أمثلة على بيانات عربية صحيحة:

-- إدراج عميل عربي
INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, City, Phone, CompanyId, CreditLimit, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES (N'CUST001', N'شركة التجارة العامة المحدودة', 0, N'111111111', N'طرابلس', N'+218913333444', 1, 50000.00, 1, GETDATE(), N'System', 0, GETDATE());

-- إدراج مورد عربي
INSERT INTO Suppliers (SupplierCode, SupplierName, SupplierType, TaxNumber, CompanyId, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES (N'SUPP001', N'شركة المواد الإنشائية المتحدة', 0, N'333333333', 1, 1, GETDATE(), N'System', 0, GETDATE());

-- إدراج موظف عربي
INSERT INTO Employees (EmployeeCode, EmployeeNameAR, NationalId, Department, Position, BasicSalary, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES (N'EMP001', N'أحمد محمد علي', N'1234567890123', N'الهندسة', N'مهندس مدني', 1500.00, 1, 0, GETDATE(), N'System', 0, GETDATE());

4. للاختبار على مدار السنة، استخدم تواريخ مختلفة:
   - DATEADD(MONTH, -12, GETDATE()) = منذ سنة
   - DATEADD(MONTH, -6, GETDATE()) = منذ 6 أشهر
   - DATEADD(MONTH, -1, GETDATE()) = منذ شهر

5. استخدم واجهة المستخدم أو API لإدراج البيانات بدلاً من SQL المباشر
*/

PRINT N'=== دليل إدراج البيانات العربية الصحيحة ==='
PRINT N'تم إعداد قاعدة البيانات لدعم النصوص العربية بشكل صحيح'
PRINT N'استخدم حرف N قبل النصوص العربية: N''النص العربي'''
PRINT N'استخدم واجهة المستخدم لإدراج البيانات التجريبية'
PRINT N'جميع النصوص العربية ستظهر بوضوح وسهولة القراءة'

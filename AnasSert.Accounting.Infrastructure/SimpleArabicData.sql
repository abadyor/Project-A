-- إدخال بيانات عربية أساسية صحيحة للاختبار
-- هذا السكريبت يضيف بيانات عربية صحيحة للجداول الأساسية فقط

-- إضافة بيانات للعملات
INSERT INTO Currencies (CurrencyCode, CurrencyName, ExchangeRate, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'LYD', N'الدينار الليبي', 1.00, 1, GETDATE(), N'System', 0, GETDATE()),
(N'USD', N'الدولار الأمريكي', 4.85, 1, GETDATE(), N'System', 0, GETDATE()),
(N'EUR', N'اليورو', 5.25, 1, GETDATE(), N'System', 0, GETDATE());

-- إضافة بيانات للشركات
INSERT INTO Companies (CompanyName, TaxNumber, Address, Phone, Email, CurrencyCode, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'شركة أناس التقنية', N'123456789', N'طرابلس، ليبيا', N'+218911234567', N'info@anas-tech.com', N'LYD', DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'شركة البناء الحديث', N'987654321', N'بنغازي، ليبيا', N'+218922345678', N'info@modern-construction.com', N'LYD', DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'مؤسسة الخدمات المالية', N'555666777', N'مصراتة، ليبيا', N'+218933456789', N'info@finance-services.com', N'LYD', DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'شركة التجارة الدولية', N'444555666', N'الزاوية، ليبيا', N'+218944567890', N'info@international-trade.com', N'LYD', DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE()));

-- إضافة بيانات للعملاء
INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, City, Phone, PaymentTerms, CompanyId, CreditLimit, CurrentBalance, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'CUST001', N'شركة التجارة العامة', 0, N'111111111', N'طرابلس', N'+218913333444', 30, 1, 50000.00, 0.00, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'CUST002', N'مؤسسة الإنشاءات المتطورة', 0, N'222222222', N'بنغازي', N'+218914444555', 30, 1, 75000.00, 0.00, 1, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'CUST003', N'شركة المقاولات المتحدة', 0, N'333333333', N'مصراتة', N'+218915555666', 30, 2, 100000.00, 0.00, 1, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'CUST004', N'مؤسسة التطوير العقاري', 0, N'444444444', N'الزاوية', N'+218916666777', 30, 3, 80000.00, 0.00, 1, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE()));

-- إضافة بيانات للموردين
INSERT INTO Suppliers (SupplierCode, SupplierName, SupplierType, TaxNumber, PaymentTerms, CompanyId, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'SUPP001', N'شركة المواد الإنشائية', 0, N'555555555', 30, 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'SUPP002', N'مؤسسة التجارة الدولية', 0, N'666666666', 30, 1, 1, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'SUPP003', N'شركة الأدوات الكهربائية', 0, N'777777777', 30, 2, 1, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'SUPP004', N'مؤسسة المعدات الثقيلة', 0, N'888888888', 30, 3, 1, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE()));

-- إضافة بيانات للموظفين
INSERT INTO Employees (EmployeeCode, EmployeeNameAR, NationalId, Department, Position, BasicSalary, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'EMP001', N'أحمد محمد العلي', N'1234567890123', N'الهندسة', N'مهندس مدني', 1500.00, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'EMP002', N'فاطمة سالم الزوي', N'2345678901234', N'المحاسبة', N'محاسب', 1200.00, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'EMP003', N'محمد علي البرعصي', N'3456789012345', N'تقنية المعلومات', N'مطور برمجيات', 1800.00, 1, 0, DATEADD(MONTH, -8, GETDATE()), N'System', 0, DATEADD(MONTH, -8, GETDATE())),
(N'EMP004', N'عائشة أحمد المبروك', N'4567890123456', N'المبيعات', N'مدير مبيعات', 1400.00, 1, 0, DATEADD(MONTH, -6, GETDATE()), N'System', 0, DATEADD(MONTH, -6, GETDATE())),
(N'EMP005', N'علي سالم الفرجاني', N'5678901234567', N'العمليات', N'مشرف', 1100.00, 1, 0, DATEADD(MONTH, -4, GETDATE()), N'System', 0, DATEADD(MONTH, -4, GETDATE()));

-- إضافة بيانات للمخزون
INSERT INTO InventoryItems (ItemCode, ItemNameAR, ItemType, UnitOfMeasure, UnitCost, SellingPrice, MinStockLevel, MaxStockLevel, CurrentStock, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'ITEM001', N'أسمنت عادي', 0, N'كيس', 15.00, 18.00, 50, 500, 150, 1, 0, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'ITEM002', N'حديد التسليح', 0, N'طن', 1200.00, 1350.00, 5, 50, 25, 1, 0, DATEADD(MONTH, -11, GETDATE()), N'System', 0, DATEADD(MONTH, -11, GETDATE())),
(N'ITEM003', N'رمل الناعم', 0, N'متر مكعب', 25.00, 30.00, 20, 200, 80, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'ITEM004', N'بلاط سيراميك', 0, N'متر مربع', 45.00, 55.00, 100, 1000, 300, 1, 0, DATEADD(MONTH, -9, GETDATE()), N'System', 0, DATEADD(MONTH, -9, GETDATE())),
(N'ITEM005', N'دهان داخلي', 1, N'جالون', 35.00, 42.00, 30, 300, 120, 1, 0, DATEADD(MONTH, -8, GETDATE()), N'System', 0, DATEADD(MONTH, -8, GETDATE()));

-- إضافة بيانات للمشاريع
INSERT INTO Projects (ProjectCode, ProjectName, ContractNumber, ContractValue, ContractDate, StartDate, EndDate, TotalBudget, RetentionPercentage, CustomerId, CompanyId, Status, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'PROJ001', N'مشروع بناء مجمع سكني', N'CONT001/2023', 500000.00, DATEADD(MONTH, -12, GETDATE()), DATEADD(MONTH, -11, GETDATE()), DATEADD(MONTH, 1, GETDATE()), 450000.00, 10.00, 1, 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'PROJ002', N'مشروع تطوير برمجيات', N'CONT002/2023', 150000.00, DATEADD(MONTH, -10, GETDATE()), DATEADD(MONTH, -9, GETDATE()), DATEADD(MONTH, 3, GETDATE()), 120000.00, 5.00, 2, 1, 0, DATEADD(MONTH, -10, GETDATE()), N'System', 0, DATEADD(MONTH, -10, GETDATE())),
(N'PROJ003', N'مشروع صيانة مباني', N'CONT003/2024', 80000.00, DATEADD(MONTH, -6, GETDATE()), DATEADD(MONTH, -5, GETDATE()), DATEADD(MONTH, 2, GETDATE()), 70000.00, 10.00, 1, 1, 0, DATEADD(MONTH, -6, GETDATE()), N'System', 0, DATEADD(MONTH, -6, GETDATE())),
(N'PROJ004', N'مشروع استشارات هندسية', N'CONT004/2024', 30000.00, DATEADD(MONTH, -3, GETDATE()), DATEADD(MONTH, -2, GETDATE()), DATEADD(MONTH, 4, GETDATE()), 25000.00, 5.00, 2, 1, 0, DATEADD(MONTH, -3, GETDATE()), N'System', 0, DATEADD(MONTH, -3, GETDATE())),
(N'PROJ005', N'مشروع ديكور داخلي', N'CONT005/2024', 45000.00, DATEADD(MONTH, -1, GETDATE()), DATEADD(WEEK, -2, GETDATE()), DATEADD(MONTH, 2, GETDATE()), 40000.00, 10.00, 1, 1, 0, DATEADD(MONTH, -1, GETDATE()), N'System', 0, DATEADD(MONTH, -1, GETDATE()));

-- إضافة معدلات الضرائب
INSERT INTO TaxRates (TaxCode, TaxNameAR, TaxRateValue, TaxType, EffectiveDate, CompanyId, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
VALUES
(N'VAT17', N'ضريبة القيمة المضافة 17%', 17.00, 0, DATEADD(MONTH, -12, GETDATE()), 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE())),
(N'VAT0', N'معفى من الضريبة', 0.00, 1, DATEADD(MONTH, -12, GETDATE()), 1, 1, DATEADD(MONTH, -12, GETDATE()), N'System', 0, DATEADD(MONTH, -12, GETDATE()));

PRINT N'تم إدخال البيانات العربية الصحيحة بنجاح!'
PRINT N'الآن يمكنك اختبار النظام مع النصوص العربية الصحيحة.'
PRINT N'استخدم التطبيق لإضافة المزيد من البيانات حسب الحاجة.'






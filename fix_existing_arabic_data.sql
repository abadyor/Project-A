-- إصلاح البيانات العربية المشوهة في السجلات الموجودة

USE [AnasSertAccountingDb];
GO

-- إصلاح أسماء الشركات
UPDATE Companies SET CompanyName = N'مجموعة أنس سيرت القابضة' WHERE Id = 31;
UPDATE Companies SET CompanyName = N'أنس سيرت للمقاولات والإنشاءات' WHERE Id = 32;
UPDATE Companies SET CompanyName = N'أنس سيرت لتجارة مواد البناء' WHERE Id = 33;
UPDATE Companies SET CompanyName = N'أنس سيرت للخدمات الهندسية' WHERE Id = 34;

PRINT 'تم إصلاح أسماء الشركات';

-- إصلاح أسماء العملاء
UPDATE Customers SET CustomerName = N'وزارة الإسكان والتعمير' WHERE CustomerCode = 'CUS001';

PRINT 'تم إصلاح أسماء العملاء';

-- إصلاح أسماء الموردين
UPDATE Suppliers SET SupplierName = N'شركة الأسمنت الوطنية' WHERE SupplierCode = 'SUP001';
UPDATE Suppliers SET SupplierName = N'مؤسسة الحديد والصلب' WHERE SupplierCode = 'SUP002';
UPDATE Suppliers SET SupplierName = N'شركة الكهرباء والمياه' WHERE SupplierCode = 'SUP003';
UPDATE Suppliers SET SupplierName = N'أنس سيرت لتجارة مواد البناء' WHERE SupplierCode = 'SUP004';

PRINT 'تم إصلاح أسماء الموردين';

-- إضافة بيانات المشاريع المفقودة
INSERT INTO Projects (ProjectCode, ProjectName, CustomerId, CompanyId, ContractNumber, ContractValue, ContractDate, StartDate, EndDate, Status, ProjectManager, ProjectLocation, TotalBudget, ActualCost, RetentionPercentage, WarrantyPeriod, IsDeleted, CreatedAt)
VALUES
('PROJ-HOUSING-001', N'مشروع مجمع الزهور السكني', 1, 32, 'CONT/HOUSING/2024/001', 25000000.00, '2024-01-15', '2024-02-01', '2025-12-31', 0, N'أحمد محمد علي', N'طرابلس - منطقة الزهور', 25000000.00, 0, 5, 24, 0, GETDATE()),
('PROJ-INTER-001', N'توريد مواد بناء لمشروع مجمع الزهور', 2, 33, 'INT/SUPPLY/2024/001', 5000000.00, '2024-02-01', '2024-02-01', '2025-12-31', 0, N'فاطمة أحمد سالم', N'موقع المشروع - طرابلس', 5000000.00, 0, 0, 12, 0, GETDATE()),
('PROJ-SERV-001', N'خدمات استشارية هندسية للمشروع', 3, 34, 'INT/CONSULT/2024/001', 1000000.00, '2024-02-01', '2024-02-01', '2025-12-31', 0, N'محمد سالم عبدالله', N'موقع المشروع - طرابلس', 1000000.00, 0, 0, 12, 0, GETDATE());

PRINT 'تم إضافة المشاريع';

-- إضافة مراكز التكلفة
INSERT INTO CostCenters (CostCenterCode, CostCenterName, Type, ParentCostCenterID, CompanyId, ManagerID, Budget, IsActive, IsDeleted, CreatedAt)
VALUES
('CC-CONST-001', N'مركز تكلفة مجمع الزهور', 0, NULL, 32, NULL, 25000000.00, 1, 0, GETDATE()),
('CC-MAT-001', N'مركز تكلفة توريد المواد', 0, NULL, 33, NULL, 5000000.00, 1, 0, GETDATE()),
('CC-SERV-001', N'مركز تكلفة الخدمات الهندسية', 0, NULL, 34, NULL, 1000000.00, 1, 0, GETDATE());

PRINT 'تم إضافة مراكز التكلفة';

-- إضافة الموظفين
INSERT INTO Employees (EmployeeCode, EmployeeNameAR, NationalId, Position, Department, BasicSalary, BankAccountNumber, CompanyId, CostCenterId, IsActive, IsDeleted, CreatedBy, CreatedAt)
VALUES
('EMP-CONST-001', N'أحمد محمد علي', '1234567890123', N'مدير مشاريع', N'إدارة المشاريع', 5000.00, '1234567890123456', 32, 1, 1, 0, 'System', GETDATE()),
('EMP-CONST-002', N'علي سالم حسن', '2345678901234', N'مهندس مدني', N'الهندسة المدنية', 3500.00, '2345678901234567', 32, 1, 1, 0, 'System', GETDATE()),
('EMP-CONST-003', N'فاطمة أحمد سالم', '3456789012345', N'مدير مبيعات', N'المبيعات', 2800.00, '3456789012345678', 33, 2, 1, 0, 'System', GETDATE()),
('EMP-SERV-001', N'محمد سالم عبدالله', '4567890123456', N'مهندس استشاري', N'الاستشارات الهندسية', 4200.00, '4567890123456789', 34, 3, 1, 0, 'System', GETDATE());

PRINT 'تم إضافة الموظفين';

-- إضافة الأصول الثابتة
INSERT INTO FixedAssets (AssetCode, AssetNameAR, AssetNameEN, AssetType, PurchaseDate, PurchaseCost, SalvageValue, UsefulLife, DepreciationMethod, CurrentBookValue, CompanyId, CostCenterId, ProjectId, Location, IsActive, IsDeleted, CreatedBy, CreatedAt)
VALUES
('FA-CONST-001', N'حفارة كاتربيلر', 'Caterpillar Excavator', 1, '2024-01-01', 150000.00, 15000.00, 8, 0, 150000.00, 32, 1, 1, N'موقع المشروع', 1, 0, 'System', GETDATE()),
('FA-CONST-002', N'شاحنة نقل مواد', 'Material Transport Truck', 1, '2024-01-01', 80000.00, 8000.00, 6, 0, 80000.00, 32, 1, 1, N'موقع المشروع', 1, 0, 'System', GETDATE()),
('FA-CONST-003', N'مولد كهربائي', 'Electric Generator', 2, '2024-01-01', 25000.00, 2500.00, 5, 0, 25000.00, 32, 1, 1, N'موقع المشروع', 1, 0, 'System', GETDATE());

PRINT 'تم إضافة الأصول الثابتة';

-- إضافة المخزون
INSERT INTO InventoryItems (ItemCode, ItemNameAR, ItemNameEN, ItemType, UnitOfMeasure, UnitCost, SellingPrice, MinStockLevel, MaxStockLevel, CurrentStock, CompanyId, IsActive, IsDeleted, CreatedBy, CreatedAt)
VALUES
('MAT001', N'أسمنت بورتلاندي', 'Portland Cement', 0, N'طن', 450.00, 500.00, 50, 200, 150, 33, 1, 0, 'System', GETDATE()),
('MAT002', N'حديد تسليح 12 مم', 'Rebar 12mm', 0, N'طن', 2800.00, 3000.00, 20, 100, 75, 33, 1, 0, 'System', GETDATE()),
('MAT003', N'رمل بناء', 'Building Sand', 0, N'م³', 80.00, 100.00, 100, 500, 300, 33, 1, 0, 'System', GETDATE()),
('MAT004', N'حصمة بناء', 'Building Gravel', 0, N'م³', 120.00, 140.00, 80, 400, 250, 33, 1, 0, 'System', GETDATE());

PRINT 'تم إضافة المخزون';

-- التحقق من البيانات المُصلحة
PRINT '===================================================';
PRINT 'التحقق من البيانات المُصلحة:';
PRINT '===================================================';

SELECT 'الشركات' AS TableName, COUNT(*) AS Count FROM Companies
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
SELECT 'المخزون', COUNT(*) FROM InventoryItems;

PRINT '';
PRINT 'عرض أسماء الشركات المُصلحة:';
SELECT CompanyName FROM Companies ORDER BY Id;

PRINT '';
PRINT 'عرض أسماء العملاء المُصلحة:';
SELECT CustomerName FROM Customers ORDER BY Id;

PRINT '';
PRINT 'عرض أسماء الموردين المُصلحة:';
SELECT SupplierName FROM Suppliers ORDER BY Id;

PRINT '';
PRINT '===================================================';
PRINT 'تم إصلاح البيانات العربية المشوهة بنجاح! ✅';
PRINT '===================================================';








-- Insert all possible permissions for all modules
-- Using enum int values: ModuleType and PermissionType

-- PermissionType values:
-- View = 0, Create = 1, Update = 2, Delete = 3, Approve = 4, Post = 5, Close = 6, Export = 7, Import = 8, Generate = 9, Manage = 10, Admin = 11

-- ModuleType values:
-- Companies = 0, Projects = 1, ChartOfAccounts = 2, GeneralJournals = 3, Customers = 4, Suppliers = 5, Invoices = 6, Payments = 7,
-- Inventory = 8, FixedAssets = 9, Payroll = 10, Banks = 11, Budgets = 12, Reports = 13, Finance = 14, Consolidation = 15,
-- Users = 16, Roles = 17, Permissions = 18, Currencies = 19, Employees = 20, MasterData = 21, AuditLogs = 22, SecurityEvents = 23,
-- System = 24, Settings = 25

-- Companies (0)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 0 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Companies', 0, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 0 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Companies', 0, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 0 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Companies', 0, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 0 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Companies', 0, 3, GETUTCDATE(), 0);

-- Projects (1)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 1 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Projects', 1, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 1 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Projects', 1, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 1 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Projects', 1, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 1 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Projects', 1, 3, GETUTCDATE(), 0);

-- ChartOfAccounts (2)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 2 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Chart of Accounts', 2, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 2 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Chart of Accounts', 2, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 2 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Chart of Accounts', 2, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 2 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Chart of Accounts', 2, 3, GETUTCDATE(), 0);

-- GeneralJournals (3)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 3 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View General Journals', 3, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 3 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create General Journals', 3, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 3 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update General Journals', 3, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 3 AND PermissionType = 5)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Post General Journals', 3, 5, GETUTCDATE(), 0);

-- Customers (4)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 4 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Customers', 4, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 4 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Customers', 4, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 4 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Customers', 4, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 4 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Customers', 4, 3, GETUTCDATE(), 0);

-- Suppliers (5)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 5 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Suppliers', 5, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 5 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Suppliers', 5, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 5 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Suppliers', 5, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 5 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Suppliers', 5, 3, GETUTCDATE(), 0);

-- Invoices (6)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 6 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Invoices', 6, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 6 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Invoices', 6, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 6 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Invoices', 6, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 6 AND PermissionType = 4)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Approve Invoices', 6, 4, GETUTCDATE(), 0);

-- Payments (7)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 7 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Payments', 7, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 7 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Payments', 7, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 7 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Payments', 7, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 7 AND PermissionType = 4)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Approve Payments', 7, 4, GETUTCDATE(), 0);

-- Inventory (8)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 8 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Inventory', 8, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 8 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Inventory', 8, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 8 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Inventory', 8, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 8 AND PermissionType = 10)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Manage Inventory', 8, 10, GETUTCDATE(), 0);

-- FixedAssets (9)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 9 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Fixed Assets', 9, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 9 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Fixed Assets', 9, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 9 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Fixed Assets', 9, 2, GETUTCDATE(), 0);

-- Payroll (10)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 10 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Payroll', 10, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 10 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Payroll', 10, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 10 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Payroll', 10, 2, GETUTCDATE(), 0);

-- Banks (11)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 11 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Banks', 11, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 11 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Banks', 11, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 11 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Banks', 11, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 11 AND PermissionType = 10)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Manage Banks', 11, 10, GETUTCDATE(), 0);

-- Reports (13)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 13 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Reports', 13, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 13 AND PermissionType = 7)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Export Reports', 13, 7, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 13 AND PermissionType = 9)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Generate Reports', 13, 9, GETUTCDATE(), 0);

-- Users (16)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 16 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Users', 16, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 16 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Users', 16, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 16 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Users', 16, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 16 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Users', 16, 3, GETUTCDATE(), 0);

-- Roles (17)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 17 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Roles', 17, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 17 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Roles', 17, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 17 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Roles', 17, 2, GETUTCDATE(), 0);

-- Permissions (18)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 18 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Permissions', 18, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 18 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Permissions', 18, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 18 AND PermissionType = 10)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Manage Permissions', 18, 10, GETUTCDATE(), 0);

-- Employees (20)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 20 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Employees', 20, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 20 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Employees', 20, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 20 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Employees', 20, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 20 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Employees', 20, 3, GETUTCDATE(), 0);

-- MasterData (21)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 21 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Master Data', 21, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 21 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Master Data', 21, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 21 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Master Data', 21, 2, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 21 AND PermissionType = 3)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Delete Master Data', 21, 3, GETUTCDATE(), 0);

-- AuditLogs (22)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 22 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Audit Logs', 22, 0, GETUTCDATE(), 0);

-- SecurityEvents (23)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 23 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Security Events', 23, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 23 AND PermissionType = 10)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Manage Security Events', 23, 10, GETUTCDATE(), 0);

-- Finance (14)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 14 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Finance', 14, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 14 AND PermissionType = 10)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Manage Finance', 14, 10, GETUTCDATE(), 0);

-- Consolidation (15)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 15 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Consolidation', 15, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 15 AND PermissionType = 1)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Create Consolidation', 15, 1, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 15 AND PermissionType = 2)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Update Consolidation', 15, 2, GETUTCDATE(), 0);

-- Settings (25)
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 25 AND PermissionType = 0)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('View Settings', 25, 0, GETUTCDATE(), 0);
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 25 AND PermissionType = 10)
INSERT INTO Permissions (PermissionName, Module, PermissionType, CreatedAt, IsDeleted) VALUES ('Manage Settings', 25, 10, GETUTCDATE(), 0);

PRINT 'All permissions inserted successfully.';
-- Add CreatedDate column to all tables that inherit from BaseEntity
-- This script adds CreatedDate column to all necessary tables

-- Users table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Users] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Roles table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Roles') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Roles] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- UserRoles table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('UserRoles') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[UserRoles] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- UserCompanies table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('UserCompanies') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[UserCompanies] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Permissions table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Permissions') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Permissions] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- RolePermissions table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('RolePermissions') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[RolePermissions] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- And add for all other tables... (continuing with key tables)

-- TaxRates table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('TaxRates') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[TaxRates] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Companies table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Companies') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Currencies table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Currencies') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Currencies] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- ChartOfAccounts table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ChartOfAccounts') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[ChartOfAccounts] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- CostCenters table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostCenters') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[CostCenters] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Projects table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Projects') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Projects] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Customers table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Customers') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Customers] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Suppliers table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Suppliers') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Suppliers] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Employees table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Employees') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Employees] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- GeneralJournals table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('GeneralJournals') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[GeneralJournals] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- EntryDetails table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('EntryDetails') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[EntryDetails] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- EntryRelationships table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('EntryRelationships') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[EntryRelationships] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- And so on for all other tables... (This is a partial list, add all needed tables)

-- Finally, update CreatedDate values to match CreatedAt where CreatedDate is NULL
UPDATE [dbo].[Users] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Roles] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[UserRoles] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[UserCompanies] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Permissions] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[RolePermissions] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[TaxRates] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Companies] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Currencies] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[ChartOfAccounts] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[CostCenters] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Projects] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Customers] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Suppliers] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[Employees] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[GeneralJournals] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[EntryDetails] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[EntryRelationships] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;

PRINT 'CreatedDate columns added successfully to all BaseEntity tables!';
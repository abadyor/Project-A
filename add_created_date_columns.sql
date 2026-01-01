-- Add CreatedDate column to SecurityEvents table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('SecurityEvents') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[SecurityEvents] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Add CreatedDate column to AuditEntries table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AuditEntries') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[AuditEntries] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Add CreatedDate column to BankReconciliations table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('BankReconciliations') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[BankReconciliations] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Add CreatedDate column to BankReconciliationItems table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('BankReconciliationItems') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[BankReconciliationItems] ADD [CreatedDate] [datetime2](7) NULL;
END
GO

-- Update CreatedDate values to match CreatedAt where CreatedDate is NULL
UPDATE [dbo].[SecurityEvents] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[AuditEntries] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[BankReconciliations] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;
UPDATE [dbo].[BankReconciliationItems] SET [CreatedDate] = [CreatedAt] WHERE [CreatedDate] IS NULL;

PRINT 'CreatedDate columns added successfully to all tables!';
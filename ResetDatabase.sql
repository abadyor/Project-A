// SQL Script to reset database and apply migrations correctly
// WARNING: This will delete all data!

USE [master];
GO

-- Drop the database if it exists
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'AnasSertAccountingDB')
BEGIN
    ALTER DATABASE [AnasSertAccountingDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [AnasSertAccountingDB];
END
GO

-- Create fresh database
CREATE DATABASE [AnasSertAccountingDB];
GO

USE [AnasSertAccountingDB];
GO

PRINT 'Database reset successfully!';
PRINT 'Now run: dotnet ef database update';
GO

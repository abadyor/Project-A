-- Fix SecurityEvents table UserId column type from nvarchar to int
-- This script will alter the UserId column to be int instead of nvarchar

USE [AnasSertAccountingDb]
GO

-- First, backup existing data (if any)
IF EXISTS (SELECT * FROM sysobjects WHERE name='SecurityEvents' AND xtype='U')
BEGIN
    -- Create backup table
    SELECT * INTO SecurityEvents_Backup_UserId_Fix
    FROM SecurityEvents
    WHERE UserId IS NOT NULL

    -- Update UserId values that can be converted to int
    UPDATE SecurityEvents
    SET UserId = CASE
        WHEN ISNUMERIC(UserId) = 1 AND UserId NOT LIKE '%.%' THEN CAST(UserId AS int)
        ELSE NULL
    END
    WHERE UserId IS NOT NULL

    -- Alter the column type
    ALTER TABLE SecurityEvents
    ALTER COLUMN UserId int NULL

    PRINT 'SecurityEvents.UserId column type changed from nvarchar(450) to int'
END
GO
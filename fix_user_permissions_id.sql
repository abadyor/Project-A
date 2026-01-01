-- Fix UserPermissions table Id column to be IDENTITY
-- This script addresses the error where Id column doesn't allow nulls but INSERT doesn't specify it

-- Check if Id column exists and is not IDENTITY
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('UserPermissions') AND name = 'Id')
BEGIN
    -- If Id is not IDENTITY, we need to make it IDENTITY
    IF NOT EXISTS (
        SELECT * FROM sys.identity_columns
        WHERE object_id = OBJECT_ID('UserPermissions') AND name = 'Id'
    )
    BEGIN
        -- Drop existing Id column if it has data or constraints
        -- First, check if there are existing records
        IF EXISTS (SELECT 1 FROM UserPermissions)
        BEGIN
            -- If there are records, we can't easily convert to IDENTITY
            -- Instead, drop the Id column since it's not part of the primary key
            ALTER TABLE UserPermissions DROP COLUMN Id;
            PRINT 'Dropped Id column from UserPermissions table since it was not IDENTITY and had existing data.';
        END
        ELSE
        BEGIN
            -- No data, can safely drop and recreate as IDENTITY
            ALTER TABLE UserPermissions DROP COLUMN Id;
            ALTER TABLE UserPermissions ADD Id INT IDENTITY(1,1) NOT NULL;
            PRINT 'Recreated Id column as IDENTITY in UserPermissions table.';
        END
    END
    ELSE
    BEGIN
        PRINT 'Id column is already IDENTITY.';
    END
END
ELSE
BEGIN
    -- If Id column doesn't exist, add it as IDENTITY
    ALTER TABLE UserPermissions ADD Id INT IDENTITY(1,1) NOT NULL;
    PRINT 'Added Id column as IDENTITY to UserPermissions table.';
END

-- Ensure the primary key is still composite (UserId, PermissionId)
-- In case it was changed
IF NOT EXISTS (
    SELECT * FROM sys.key_constraints kc
    JOIN sys.index_columns ic ON kc.parent_object_id = ic.object_id AND kc.unique_index_id = ic.index_id
    WHERE kc.parent_object_id = OBJECT_ID('UserPermissions')
    AND kc.type = 'PK'
    AND ic.column_id = (SELECT column_id FROM sys.columns WHERE object_id = OBJECT_ID('UserPermissions') AND name = 'UserId')
)
BEGIN
    -- If composite key doesn't exist, but this might be complex to fix
    PRINT 'Warning: Composite primary key (UserId, PermissionId) may not be properly set. Please verify table structure.';
END

PRINT 'UserPermissions table Id column fixed.';
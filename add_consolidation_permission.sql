-- Add Consolidation View permission if not exists
-- ModuleType.Consolidation = 15, PermissionType.View = 0

IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 15 AND PermissionType = 0)
BEGIN
    INSERT INTO Permissions (PermissionName, Description, Module, PermissionType, CreatedAt, IsDeleted)
    VALUES ('View Consolidation', 'View consolidation reports and data', 15, 0, GETUTCDATE(), 0);

    PRINT 'Consolidation View permission added successfully.';
END
ELSE
BEGIN
    PRINT 'Consolidation View permission already exists.';
END

-- Also add other Consolidation permissions if needed
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 15 AND PermissionType = 1)
BEGIN
    INSERT INTO Permissions (PermissionName, Description, Module, PermissionType, CreatedAt, IsDeleted)
    VALUES ('Create Consolidation', 'Create new consolidation runs', 15, 1, GETUTCDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM Permissions WHERE Module = 15 AND PermissionType = 2)
BEGIN
    INSERT INTO Permissions (PermissionName, Description, Module, PermissionType, CreatedAt, IsDeleted)
    VALUES ('Update Consolidation', 'Update existing consolidation runs', 15, 2, GETUTCDATE(), 0);
END
-- Grant Consolidation View permission to admin user
-- First find the permission ID and admin user ID

DECLARE @PermissionId INT;
DECLARE @AdminUserId INT;

SELECT @PermissionId = Id FROM Permissions WHERE Module = 15 AND PermissionType = 0 AND IsDeleted = 0;
SELECT @AdminUserId = Id FROM Users WHERE Username = 'admin';

IF @PermissionId IS NOT NULL AND @AdminUserId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM UserPermissions WHERE UserId = @AdminUserId AND PermissionId = @PermissionId)
    BEGIN
        INSERT INTO UserPermissions (UserId, PermissionId, IsGranted, CreatedAt, IsDeleted)
        VALUES (@AdminUserId, @PermissionId, 1, GETUTCDATE(), 0);

        PRINT 'Consolidation View permission granted to admin successfully.';
    END
    ELSE
    BEGIN
        PRINT 'Admin already has Consolidation View permission.';
    END
END
ELSE
BEGIN
    PRINT 'Error: Permission or Admin user not found.';
END
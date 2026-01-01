-- Insert admin user permissions (all permissions)
-- First, get the admin user ID
DECLARE @AdminUserId INT;
SELECT @AdminUserId = Id FROM Users WHERE Username = 'admin';

-- If admin user exists, insert all permissions for him
IF @AdminUserId IS NOT NULL
BEGIN
    -- Delete existing permissions to avoid duplicates
    DELETE FROM UserPermissions WHERE UserId = @AdminUserId;

    -- Insert all permissions from the Permissions table
    INSERT INTO UserPermissions (UserId, PermissionId, IsGranted, CreatedAt, IsDeleted)
    SELECT @AdminUserId, Id, 1, GETUTCDATE(), 0
    FROM Permissions;

    PRINT 'Admin user permissions inserted successfully';
END
ELSE
BEGIN
    PRINT 'Admin user not found';
END
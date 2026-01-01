-- Assign Viewer role to viewer user
INSERT INTO UserRoles (UserId, RoleId, IsActive, AssignedDate, CreatedAt)
VALUES (3, 3, 1, GETUTCDATE(), GETUTCDATE());
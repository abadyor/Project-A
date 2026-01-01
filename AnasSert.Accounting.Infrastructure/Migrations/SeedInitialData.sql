-- Script لإنشاء مستخدم إداري أولي
-- كلمة المرور: Admin@123 (يجب تغييرها بعد أول تسجيل دخول)

USE [AnasSertAccountingDb]
GO

-- التحقق من وجود المستخدم
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    -- إنشاء مستخدم إداري
    INSERT INTO Users (
        Username, 
        Email, 
        PasswordHash, 
        FirstName, 
        LastName, 
        IsActive, 
        EmailConfirmed,
        CreatedAt,
        IsDeleted
    )
    VALUES (
        'admin',
        'admin@anassert.com',
        -- Password: Admin@123 (SHA256 Hash -> Base64)
        '6G94qKPK8LYNjnTllCqm2G3BUM08AzOK7yW30tfjrMc=',
        'مدير',
        'النظام',
        1, -- IsActive
        1, -- EmailConfirmed
        GETUTCDATE(),
        0  -- IsDeleted
    );
    
    PRINT 'تم إنشاء المستخدم الإداري بنجاح';
    PRINT 'اسم المستخدم: admin';
    PRINT 'كلمة المرور: Admin@123';
    PRINT 'يرجى تغيير كلمة المرور بعد أول تسجيل دخول!';
END
ELSE
BEGIN
    PRINT 'المستخدم الإداري موجود بالفعل';
END
GO

-- إنشاء الأدوار الأساسية
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Admin')
BEGIN
    INSERT INTO Roles (RoleName, Description, IsSystemRole, CreatedAt, IsDeleted)
    VALUES ('Admin', 'مدير النظام - جميع الصلاحيات', 1, GETUTCDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Accountant')
BEGIN
    INSERT INTO Roles (RoleName, Description, IsSystemRole, CreatedAt, IsDeleted)
    VALUES ('Accountant', 'محاسب - إدارة الحسابات والقيود', 1, GETUTCDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Viewer')
BEGIN
    INSERT INTO Roles (RoleName, Description, IsSystemRole, CreatedAt, IsDeleted)
    VALUES ('Viewer', 'مشاهد - عرض التقارير فقط', 1, GETUTCDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Manager')
BEGIN
    INSERT INTO Roles (RoleName, Description, IsSystemRole, CreatedAt, IsDeleted)
    VALUES ('Manager', 'مدير - إدارة الفواتير والمدفوعات', 1, GETUTCDATE(), 0);
END
GO

-- ربط المستخدم الإداري بدور Admin
DECLARE @AdminUserId INT;
DECLARE @AdminRoleId INT;

SELECT @AdminUserId = Id FROM Users WHERE Username = 'admin';
SELECT @AdminRoleId = Id FROM Roles WHERE RoleName = 'Admin';

IF @AdminUserId IS NOT NULL AND @AdminRoleId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE UserId = @AdminUserId AND RoleId = @AdminRoleId)
    BEGIN
        INSERT INTO UserRoles (UserId, RoleId, IsActive, AssignedDate, CreatedAt, IsDeleted)
        VALUES (@AdminUserId, @AdminRoleId, 1, GETUTCDATE(), GETUTCDATE(), 0);
        
        PRINT 'تم ربط المستخدم الإداري بدور Admin';
    END
END
GO

PRINT 'تم إكمال تهيئة البيانات الأساسية بنجاح!';
GO


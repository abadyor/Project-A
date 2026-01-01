using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Infrastructure.Persistence
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Seed Users
            if (!await context.Users.AnyAsync(u => u.Username == "admin"))
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@anassert.com",
                    PasswordHash = HashPassword("Admin@123"),
                    FirstName = "مدير",
                    LastName = "النظام",
                    IsActive = true,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                await context.SaveChangesAsync();

                // Seed Roles
                var adminRole = new Role
                {
                    RoleName = "Admin",
                    Description = "مدير النظام - جميع الصلاحيات",
                    IsSystemRole = true,
                    CreatedAt = DateTime.UtcNow
                };

                var accountantRole = new Role
                {
                    RoleName = "Accountant",
                    Description = "محاسب - إدارة الحسابات والقيود",
                    IsSystemRole = true,
                    CreatedAt = DateTime.UtcNow
                };

                var viewerRole = new Role
                {
                    RoleName = "Viewer",
                    Description = "مشاهد - عرض التقارير فقط",
                    IsSystemRole = true,
                    CreatedAt = DateTime.UtcNow
                };

                var managerRole = new Role
                {
                    RoleName = "Manager",
                    Description = "مدير - إدارة الفواتير والمدفوعات",
                    IsSystemRole = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Roles.AddRange(adminRole, accountantRole, viewerRole, managerRole);
                await context.SaveChangesAsync();

                // Assign Admin role to admin user
                var userRole = new UserRole
                {
                    UserId = adminUser.Id,
                    RoleId = adminRole.Id,
                    IsActive = true,
                    AssignedDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                context.UserRoles.Add(userRole);
                await context.SaveChangesAsync();

                // Seed Viewer user for testing
                if (!await context.Users.AnyAsync(u => u.Username == "viewer"))
                {
                    var viewerUser = new User
                    {
                        Username = "viewer",
                        Email = "viewer@test.com",
                        PasswordHash = HashPassword("Viewer@123"),
                        FirstName = "Viewer",
                        LastName = "User",
                        PhoneNumber = "123456789",
                        IsActive = true,
                        EmailConfirmed = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.Users.Add(viewerUser);
                    await context.SaveChangesAsync();

                    // Assign Viewer role to viewer user
                    var viewerUserRole = new UserRole
                    {
                        UserId = viewerUser.Id,
                        RoleId = viewerRole.Id,
                        IsActive = true,
                        AssignedDate = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.UserRoles.Add(viewerUserRole);
                    await context.SaveChangesAsync();
                }

                // Seed Permissions
                if (!await context.Permissions.AnyAsync())
                {
                    var permissions = new[]
                    {
                        // Users Permissions
                        new Permission { PermissionName = "View Users", Module = ModuleType.Users, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Users", Module = ModuleType.Users, PermissionType = PermissionType.Create, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Update Users", Module = ModuleType.Users, PermissionType = PermissionType.Update, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Delete Users", Module = ModuleType.Users, PermissionType = PermissionType.Delete, CreatedAt = DateTime.UtcNow },

                        // Roles Permissions
                        new Permission { PermissionName = "View Roles", Module = ModuleType.Roles, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Roles", Module = ModuleType.Roles, PermissionType = PermissionType.Create, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Update Roles", Module = ModuleType.Roles, PermissionType = PermissionType.Update, CreatedAt = DateTime.UtcNow },

                        // Permissions Permissions
                        new Permission { PermissionName = "View Permissions", Module = ModuleType.Settings, PermissionType = PermissionType.View, Resource = "Permissions", CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Permissions", Module = ModuleType.Settings, PermissionType = PermissionType.Create, Resource = "Permissions", CreatedAt = DateTime.UtcNow },

                        // Companies Permissions
                        new Permission { PermissionName = "View Companies", Module = ModuleType.Companies, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Companies", Module = ModuleType.Companies, PermissionType = PermissionType.Create, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Update Companies", Module = ModuleType.Companies, PermissionType = PermissionType.Update, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Delete Companies", Module = ModuleType.Companies, PermissionType = PermissionType.Delete, CreatedAt = DateTime.UtcNow },

                        // Projects Permissions
                        new Permission { PermissionName = "View Projects", Module = ModuleType.Projects, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Projects", Module = ModuleType.Projects, PermissionType = PermissionType.Create, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Update Projects", Module = ModuleType.Projects, PermissionType = PermissionType.Update, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Delete Projects", Module = ModuleType.Projects, PermissionType = PermissionType.Delete, CreatedAt = DateTime.UtcNow },

                        // Employees Permissions
                        new Permission { PermissionName = "View Employees", Module = ModuleType.Employees, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Employees", Module = ModuleType.Employees, PermissionType = PermissionType.Create, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Update Employees", Module = ModuleType.Employees, PermissionType = PermissionType.Update, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Delete Employees", Module = ModuleType.Employees, PermissionType = PermissionType.Delete, CreatedAt = DateTime.UtcNow },

                        // Master Data Permissions
                        new Permission { PermissionName = "View Master Data", Module = ModuleType.MasterData, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Create Master Data", Module = ModuleType.MasterData, PermissionType = PermissionType.Create, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Update Master Data", Module = ModuleType.MasterData, PermissionType = PermissionType.Update, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Delete Master Data", Module = ModuleType.MasterData, PermissionType = PermissionType.Delete, CreatedAt = DateTime.UtcNow },

                        // Reports Permissions
                        new Permission { PermissionName = "View Reports", Module = ModuleType.Reports, PermissionType = PermissionType.View, CreatedAt = DateTime.UtcNow },
                        new Permission { PermissionName = "Export Reports", Module = ModuleType.Reports, PermissionType = PermissionType.Export, CreatedAt = DateTime.UtcNow },

                        // Audit Logs Permissions
                        new Permission { PermissionName = "View Audit Logs", Module = ModuleType.Settings, PermissionType = PermissionType.View, Resource = "AuditLogs", CreatedAt = DateTime.UtcNow },
                    };

                    context.Permissions.AddRange(permissions);
                    await context.SaveChangesAsync();

                    // Assign all permissions to Admin role
                    var adminRolePermissions = permissions.Select(p => new RolePermission
                    {
                        RoleId = adminRole.Id,
                        PermissionId = p.Id,
                        CreatedAt = DateTime.UtcNow
                    });

                    // Assign limited permissions to Accountant role
                    var accountantPermissions = permissions.Where(p =>
                        p.Module == ModuleType.Reports ||
                        p.Module == ModuleType.ChartOfAccounts ||
                        p.Module == ModuleType.GeneralJournals ||
                        p.Module == ModuleType.Customers ||
                        p.Module == ModuleType.Suppliers ||
                        p.Module == ModuleType.Invoices ||
                        p.Module == ModuleType.Payments ||
                        p.Module == ModuleType.Companies ||
                        p.Module == ModuleType.Projects).Select(p => new RolePermission
                        {
                            RoleId = accountantRole.Id,
                            PermissionId = p.Id,
                            CreatedAt = DateTime.UtcNow
                        });

                    // Assign view permissions to Viewer role
                    var viewerPermissions = permissions.Where(p => p.PermissionType == PermissionType.View).Select(p => new RolePermission
                    {
                        RoleId = viewerRole.Id,
                        PermissionId = p.Id,
                        CreatedAt = DateTime.UtcNow
                    });

                    // Assign management permissions to Manager role
                    var managerPermissions = permissions.Where(p =>
                        p.Module == ModuleType.Invoices ||
                        p.Module == ModuleType.Payments ||
                        p.Module == ModuleType.Customers ||
                        p.Module == ModuleType.Suppliers ||
                        (p.Module == ModuleType.Reports && p.PermissionType == PermissionType.View)).Select(p => new RolePermission
                        {
                            RoleId = managerRole.Id,
                            PermissionId = p.Id,
                            CreatedAt = DateTime.UtcNow
                        });

                    context.RolePermissions.AddRange(adminRolePermissions);
                    context.RolePermissions.AddRange(accountantPermissions);
                    context.RolePermissions.AddRange(viewerPermissions);
                    context.RolePermissions.AddRange(managerPermissions);
                    await context.SaveChangesAsync();

                    // Assign all permissions directly to admin user as well
                    var adminUserPermissions = permissions.Select(p => new UserPermission
                    {
                        UserId = adminUser.Id,
                        PermissionId = p.Id,
                        CreatedAt = DateTime.UtcNow
                    });

                    context.UserPermissions.AddRange(adminUserPermissions);
                    await context.SaveChangesAsync();
                }
            }

            // Seed Business Data
            await AnasSert.Accounting.Infrastructure.Persistence.Seed.DataSeeder.SeedAsync(context);
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}










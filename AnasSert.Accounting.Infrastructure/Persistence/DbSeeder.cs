using System;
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
            }
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}










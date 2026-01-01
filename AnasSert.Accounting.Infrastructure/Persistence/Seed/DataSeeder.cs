using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Domain.Entities;
using AnasSert.Accounting.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Infrastructure.Persistence.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!context.Companies.Any())
            {
                var company = new Company
                {
                    CompanyName = "Anas Sert Company",
                    CompanyNameAR = "شركة أنس سيرت",
                    CompanyNameEN = "Anas Sert Company",
                    TaxNumber = "123456789",
                    Address = "Tripoli, Libya",
                    City = "Tripoli",
                    Phone = "+218 91 123 4567",
                    CurrencyCode = "LYD",
                    IsActive = true,
                    FiscalYearStart = new DateTime(DateTime.Now.Year, 1, 1)
                };
                context.Companies.Add(company);
                await context.SaveChangesAsync();

                await SeedChartOfAccountsAsync(context, company.Id);
                await SeedCurrenciesAsync(context);
                await SeedTaxRatesAsync(context, company.Id);
                await SeedPermissionsAsync(context);
                await SeedRolesAndPermissionsAsync(context);
            }
        }

        private static async Task SeedCurrenciesAsync(ApplicationDbContext context)
        {
            if (!context.Currencies.Any())
            {
                var currencies = new List<Currency>
                {
                    new Currency { CurrencyCode = "LYD", CurrencyName = "Libyan Dinar", CurrencySymbol = "د.ل", ExchangeRate = 1.0m },
                    new Currency { CurrencyCode = "USD", CurrencyName = "US Dollar", CurrencySymbol = "$", ExchangeRate = 4.85m },
                    new Currency { CurrencyCode = "EUR", CurrencyName = "Euro", CurrencySymbol = "€", ExchangeRate = 5.25m }
                };
                context.Currencies.AddRange(currencies);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedTaxRatesAsync(ApplicationDbContext context, int companyId)
        {
            if (!context.TaxRates.Any())
            {
                context.TaxRates.Add(new TaxRate
                {
                    TaxCode = "VAT",
                    TaxNameAR = "ضريبة القيمة المضافة",
                    TaxNameEN = "VAT",
                    TaxRateValue = 0m, // 0% in Libya usually, but just in case
                    CompanyId = companyId,
                    IsActive = true
                });
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedChartOfAccountsAsync(ApplicationDbContext context, int companyId)
        {
            if (context.ChartOfAccounts.Any(c => c.CompanyId == companyId)) return;

            var accounts = new List<ChartOfAccount>();

            // Level 1
            var assets = CreateAccount("1000", "الأصول", "Assets", AccountType.Asset, AccountNature.Debit, 1, null, companyId);
            var liabilities = CreateAccount("2000", "الخصوم", "Liabilities", AccountType.Liability, AccountNature.Credit, 1, null, companyId);
            var equity = CreateAccount("3000", "حقوق الملكية", "Equity", AccountType.Equity, AccountNature.Credit, 1, null, companyId);
            var revenue = CreateAccount("4000", "الإيرادات", "Revenue", AccountType.Revenue, AccountNature.Credit, 1, null, companyId);
            var expenses = CreateAccount("5000", "المصاريف", "Expenses", AccountType.Expense, AccountNature.Debit, 1, null, companyId);

            context.ChartOfAccounts.AddRange(assets, liabilities, equity, revenue, expenses);
            await context.SaveChangesAsync();

            // Level 2 (Selected subset for brevity, matching SQL logic)
            // Assets
            var currentAssets = CreateAccount("1100", "الأصول المتداولة", "Current Assets", AccountType.Asset, AccountNature.Debit, 2, assets.Id, companyId);
            var fixedAssets = CreateAccount("1200", "الأصول الثابتة", "Fixed Assets", AccountType.Asset, AccountNature.Debit, 2, assets.Id, companyId);

            // Liabilities
            var currentLiabilities = CreateAccount("2100", "الخصوم المتداولة", "Current Liabilities", AccountType.Liability, AccountNature.Credit, 2, liabilities.Id, companyId);

            // Equity
            var capital = CreateAccount("3100", "رأس المال", "Capital", AccountType.Equity, AccountNature.Credit, 2, equity.Id, companyId);
            var retainedEarnings = CreateAccount("3200", "الأرباح المحتجزة", "Retained Earnings", AccountType.Equity, AccountNature.Credit, 2, equity.Id, companyId);

            // Revenue
            var opRevenue = CreateAccount("4100", "إيرادات التشغيل", "Operating Revenue", AccountType.Revenue, AccountNature.Credit, 2, revenue.Id, companyId);

            // Expenses
            var opExpenses = CreateAccount("5100", "مصاريف التشغيل", "Operating Expenses", AccountType.Expense, AccountNature.Debit, 2, expenses.Id, companyId);

            context.ChartOfAccounts.AddRange(currentAssets, fixedAssets, currentLiabilities, capital, retainedEarnings, opRevenue, opExpenses);
            await context.SaveChangesAsync();

            // Level 3 (Common Leaf Accounts)
            var cash = CreateAccount("1110", "النقدية", "Cash", AccountType.Asset, AccountNature.Debit, 3, currentAssets.Id, companyId);
            var receivables = CreateAccount("1120", "الذمم المدينة", "Receivables", AccountType.Asset, AccountNature.Debit, 3, currentAssets.Id, companyId);
            var sales = CreateAccount("4110", "المبيعات", "Sales", AccountType.Revenue, AccountNature.Credit, 3, opRevenue.Id, companyId);
            var salaries = CreateAccount("5110", "الرواتب", "Salaries", AccountType.Expense, AccountNature.Debit, 3, opExpenses.Id, companyId);

            context.ChartOfAccounts.AddRange(cash, receivables, sales, salaries);
            await context.SaveChangesAsync();
        }

        private static ChartOfAccount CreateAccount(string code, string nameAR, string nameEN, AccountType type, AccountNature nature, int level, int? parentId, int companyId)
        {
            return new ChartOfAccount
            {
                AccountCode = code,
                AccountNameAR = nameAR,
                AccountNameEN = nameEN,
                Type = type,
                AccountNature = nature,
                Level = level,
                ParentAccountId = parentId,
                CompanyId = companyId,
                IsActive = true,
                CurrentBalance = 0
            };
        }

        private static async Task SeedPermissionsAsync(ApplicationDbContext context)
        {
            if (!context.Permissions.Any())
            {
                var permissions = new List<Permission>
                {
                    // Companies
                    new Permission { PermissionName = "ViewCompanies", Description = "عرض الشركات", Module = ModuleType.Companies, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateCompanies", Description = "إضافة شركات", Module = ModuleType.Companies, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateCompanies", Description = "تعديل الشركات", Module = ModuleType.Companies, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteCompanies", Description = "حذف الشركات", Module = ModuleType.Companies, PermissionType = PermissionType.Delete },

                    // Chart of Accounts
                    new Permission { PermissionName = "ViewChartOfAccounts", Description = "عرض دليل الحسابات", Module = ModuleType.ChartOfAccounts, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateChartOfAccounts", Description = "إضافة حسابات", Module = ModuleType.ChartOfAccounts, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateChartOfAccounts", Description = "تعديل الحسابات", Module = ModuleType.ChartOfAccounts, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteChartOfAccounts", Description = "حذف الحسابات", Module = ModuleType.ChartOfAccounts, PermissionType = PermissionType.Delete },

                    // Users
                    new Permission { PermissionName = "ViewUsers", Description = "عرض المستخدمين", Module = ModuleType.Users, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateUsers", Description = "إضافة مستخدمين", Module = ModuleType.Users, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateUsers", Description = "تعديل المستخدمين", Module = ModuleType.Users, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteUsers", Description = "حذف المستخدمين", Module = ModuleType.Users, PermissionType = PermissionType.Delete },

                    // Roles
                    new Permission { PermissionName = "ViewRoles", Description = "عرض الأدوار", Module = ModuleType.Roles, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateRoles", Description = "إضافة أدوار", Module = ModuleType.Roles, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateRoles", Description = "تعديل الأدوار", Module = ModuleType.Roles, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteRoles", Description = "حذف الأدوار", Module = ModuleType.Roles, PermissionType = PermissionType.Delete },
                    new Permission { PermissionName = "ManageRolePermissions", Description = "إدارة صلاحيات الأدوار", Module = ModuleType.Roles, PermissionType = PermissionType.Manage },

                    // Permissions
                    new Permission { PermissionName = "ViewPermissions", Description = "عرض الصلاحيات", Module = ModuleType.Permissions, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreatePermissions", Description = "إضافة صلاحيات", Module = ModuleType.Permissions, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdatePermissions", Description = "تعديل الصلاحيات", Module = ModuleType.Permissions, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeletePermissions", Description = "حذف الصلاحيات", Module = ModuleType.Permissions, PermissionType = PermissionType.Delete },

                    // Currencies
                    new Permission { PermissionName = "ViewCurrencies", Description = "عرض العملات", Module = ModuleType.Currencies, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateCurrencies", Description = "إضافة عملات", Module = ModuleType.Currencies, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateCurrencies", Description = "تعديل العملات", Module = ModuleType.Currencies, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteCurrencies", Description = "حذف العملات", Module = ModuleType.Currencies, PermissionType = PermissionType.Delete },

                    // Employees
                    new Permission { PermissionName = "ViewEmployees", Description = "عرض الموظفين", Module = ModuleType.Employees, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateEmployees", Description = "إضافة موظفين", Module = ModuleType.Employees, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateEmployees", Description = "تعديل الموظفين", Module = ModuleType.Employees, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteEmployees", Description = "حذف الموظفين", Module = ModuleType.Employees, PermissionType = PermissionType.Delete },

                    // General Journal
                    new Permission { PermissionName = "ViewGeneralJournal", Description = "عرض اليومية العامة", Module = ModuleType.GeneralJournals, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateGeneralJournal", Description = "إضافة قيود يومية", Module = ModuleType.GeneralJournals, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateGeneralJournal", Description = "تعديل القيود اليومية", Module = ModuleType.GeneralJournals, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteGeneralJournal", Description = "حذف القيود اليومية", Module = ModuleType.GeneralJournals, PermissionType = PermissionType.Delete },
                    new Permission { PermissionName = "PostGeneralJournal", Description = "ترحيل القيود اليومية", Module = ModuleType.GeneralJournals, PermissionType = PermissionType.Post },

                    // Reports
                    new Permission { PermissionName = "ViewReports", Description = "عرض التقارير", Module = ModuleType.Reports, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "GenerateReports", Description = "توليد التقارير", Module = ModuleType.Reports, PermissionType = PermissionType.Generate },
                    new Permission { PermissionName = "ExportReports", Description = "تصدير التقارير", Module = ModuleType.Reports, PermissionType = PermissionType.Export },

                    // Banking
                    new Permission { PermissionName = "ViewBanking", Description = "عرض البنوك والحسابات", Module = ModuleType.Banks, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "CreateBanking", Description = "إضافة حسابات بنكية", Module = ModuleType.Banks, PermissionType = PermissionType.Create },
                    new Permission { PermissionName = "UpdateBanking", Description = "تعديل الحسابات البنكية", Module = ModuleType.Banks, PermissionType = PermissionType.Update },
                    new Permission { PermissionName = "DeleteBanking", Description = "حذف الحسابات البنكية", Module = ModuleType.Banks, PermissionType = PermissionType.Delete },

                    // Audit Logs
                    new Permission { PermissionName = "ViewAuditLogs", Description = "عرض سجلات التدقيق", Module = ModuleType.AuditLogs, PermissionType = PermissionType.View },

                    // Security Events
                    new Permission { PermissionName = "ViewSecurityEvents", Description = "عرض الأحداث الأمنية", Module = ModuleType.SecurityEvents, PermissionType = PermissionType.View },
                    new Permission { PermissionName = "ManageSecurityEvents", Description = "إدارة الأحداث الأمنية", Module = ModuleType.SecurityEvents, PermissionType = PermissionType.Manage },

                    // System Administration
                    new Permission { PermissionName = "SystemAdministration", Description = "إدارة النظام", Module = ModuleType.System, PermissionType = PermissionType.Admin }
                };

                context.Permissions.AddRange(permissions);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedRolesAndPermissionsAsync(ApplicationDbContext context)
        {
            if (!context.Roles.Any())
            {
                // Create default roles
                var adminRole = new Role
                {
                    RoleName = "Administrator",
                    Description = "مدير النظام - صلاحيات كاملة",
                    IsSystemRole = true
                };

                var accountantRole = new Role
                {
                    RoleName = "Accountant",
                    Description = "محاسب - صلاحيات محاسبة أساسية",
                    IsSystemRole = true
                };

                var viewerRole = new Role
                {
                    RoleName = "Viewer",
                    Description = "مراقب - صلاحيات عرض فقط",
                    IsSystemRole = true
                };

                context.Roles.AddRange(adminRole, accountantRole, viewerRole);
                await context.SaveChangesAsync();

                // Get all permissions
                var allPermissions = await context.Permissions.ToListAsync();

                // Admin gets all permissions
                foreach (var permission in allPermissions)
                {
                    context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = adminRole.Id,
                        PermissionId = permission.Id,
                        IsGranted = true,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                // Accountant gets accounting-related permissions
                var accountantPermissionNames = new[]
                {
                    "ViewCompanies", "ViewChartOfAccounts", "CreateChartOfAccounts", "UpdateChartOfAccounts",
                    "ViewGeneralJournal", "CreateGeneralJournal", "UpdateGeneralJournal", "PostGeneralJournal",
                    "ViewReports", "GenerateReports", "ExportReports",
                    "ViewBanking", "CreateBanking", "UpdateBanking",
                    "ViewAuditLogs"
                };

                var accountantPermissions = allPermissions.Where(p => accountantPermissionNames.Contains(p.PermissionName)).ToList();
                foreach (var permission in accountantPermissions)
                {
                    context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = accountantRole.Id,
                        PermissionId = permission.Id,
                        IsGranted = true,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                // Viewer gets only view permissions
                var viewerPermissions = allPermissions.Where(p => p.PermissionType == PermissionType.View).ToList();
                foreach (var permission in viewerPermissions)
                {
                    context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = viewerRole.Id,
                        PermissionId = permission.Id,
                        IsGranted = true,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await context.SaveChangesAsync();
            }
        }
    }
}

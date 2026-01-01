using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum PermissionType
    {
        View,
        Create,
        Update,
        Delete,
        Approve,
        Post,
        Close,
        Export,
        Import,
        Generate,
        Manage,
        Admin
    }

    public enum ModuleType
    {
        Companies,
        Projects,
        ChartOfAccounts,
        GeneralJournals,
        Customers,
        Suppliers,
        Invoices,
        Payments,
        Inventory,
        FixedAssets,
        Payroll,
        Banks,
        Budgets,
        Reports,
        Finance,
        Consolidation,
        Users,
        Roles,
        Permissions,
        Currencies,
        Employees,
        MasterData,
        AuditLogs,
        SecurityEvents,
        System,
        Settings
    }

    public class Permission : BaseEntity
    {
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ModuleType Module { get; set; }
        public PermissionType PermissionType { get; set; }
        public string? Resource { get; set; } // Specific resource identifier

        // Navigation properties
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}










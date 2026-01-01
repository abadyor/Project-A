using System.Reflection;
using System.Linq;
using AnasSert.Accounting.Domain.Entities;
using AnasSert.Accounting.Domain.Common;
using AnasSert.Accounting.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<ChartOfAccount> ChartOfAccounts { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<CostCenter> CostCenters { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<GeneralJournal> GeneralJournals { get; set; }
        public DbSet<EntryDetail> EntryDetails { get; set; }
        public DbSet<EntryRelationship> EntryRelationships { get; set; }
        public DbSet<CustomerInvoice> CustomerInvoices { get; set; }
        public DbSet<SupplierInvoice> SupplierInvoices { get; set; }
        public DbSet<IntercompanyInvoice> IntercompanyInvoices { get; set; }
        public DbSet<PaymentOrder> PaymentOrders { get; set; }
        public DbSet<ApprovalChain> ApprovalChains { get; set; }
        public DbSet<TaxRate> TaxRates { get; set; }
        public DbSet<InvoiceTax> InvoiceTaxes { get; set; }
        public DbSet<FixedAsset> FixedAssets { get; set; }
        public DbSet<AssetDepreciation> AssetDepreciations { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<BankStatement> BankStatements { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<ProjectBudget> ProjectBudgets { get; set; }
        public DbSet<CostAllocation> CostAllocations { get; set; }
        public DbSet<CostAllocationDetail> CostAllocationDetails { get; set; }
        public DbSet<ProjectProvision> ProjectProvisions { get; set; }
        public DbSet<IntercompanySettlement> IntercompanySettlements { get; set; }
        public DbSet<FinancialPeriod> FinancialPeriods { get; set; }
        public DbSet<ClosingEntry> ClosingEntries { get; set; }
        public DbSet<ReportDefinition> ReportDefinitions { get; set; }
        public DbSet<ReportParameter> ReportParameters { get; set; }
        public DbSet<ReportHistory> ReportHistories { get; set; }

        // Authentication & Authorization
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<UserCompany> UserCompanies { get; set; }

        // Audit Trail
        public DbSet<AuditLog> AuditLogs { get; set; }

        // Financial Consolidation
        public DbSet<ConsolidationRun> ConsolidationRuns { get; set; }
        public DbSet<ConsolidationCompany> ConsolidationCompanies { get; set; }
        public DbSet<ConsolidationEntry> ConsolidationEntries { get; set; }
        public DbSet<IntercompanyElimination> IntercompanyEliminations { get; set; }
        public DbSet<CurrencyRate> CurrencyRates { get; set; }

        // Advanced Reports (Keyless Entities)
        public DbSet<SalesMonthlyReportDto> SalesMonthlyReports { get; set; }
        public DbSet<OperatingExpensesReportDto> OperatingExpensesReports { get; set; }
        public DbSet<KPIReportDto> KPIReports { get; set; }
        public DbSet<RevenueByProjectReportDto> RevenueByProjectReports { get; set; }
        public DbSet<SlowMovingInventoryReportDto> SlowMovingInventoryReports { get; set; }

        // Inventory Enhancements
        public DbSet<InventoryBatch> InventoryBatches { get; set; }
        public DbSet<InventoryCostLayer> InventoryCostLayers { get; set; }

        // HR Enhancements
        public DbSet<EmployeeAttendance> EmployeeAttendances { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveBalance> LeaveBalances { get; set; }
        public DbSet<PayrollComponent> PayrollComponents { get; set; }
        public DbSet<EmployeePayrollComponent> EmployeePayrollComponents { get; set; }
        public DbSet<PayrollEntry> PayrollEntries { get; set; }
        public DbSet<PayrollPeriod> PayrollPeriods { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<ReviewPeriod> ReviewPeriods { get; set; }
        public DbSet<PerformanceKPI> PerformanceKPIs { get; set; }
        public DbSet<PerformanceGoal> PerformanceGoals { get; set; }

        // Banking Enhancements
        public DbSet<BankReconciliation> BankReconciliations { get; set; }
        public DbSet<BankReconciliationItem> BankReconciliationItems { get; set; }
        public DbSet<BankStatementImport> BankStatementImports { get; set; }
        public DbSet<BankStatementTransaction> BankStatementTransactions { get; set; }
        public DbSet<PaymentBatch> PaymentBatches { get; set; }
        public DbSet<PaymentBatchLog> PaymentBatchLogs { get; set; }
        public DbSet<BankIntegration> BankIntegrations { get; set; }
        public DbSet<BankIntegrationLog> BankIntegrationLogs { get; set; }
        public DbSet<BankApiConfiguration> BankApiConfigurations { get; set; }

        // SP Result DTOs (Keyless Entities)
        public DbSet<TrialBalanceSPResultDto> TrialBalanceResults { get; set; }
        public DbSet<BalanceSheetSPResultDto> BalanceSheetResults { get; set; }
        public DbSet<IncomeStatementSPResultDto> IncomeStatementResults { get; set; }
        public DbSet<AgingSPResultDto> AgingResults { get; set; }
        public DbSet<TaxReportSPResultDto> TaxReportResults { get; set; }
        public DbSet<GeneralLedgerSPResultDto> GeneralLedgerResults { get; set; }
        public DbSet<SalesByCustomerSPResultDto> SalesByCustomerResults { get; set; }
        public DbSet<InventoryMovementSPResultDto> InventoryMovementResults { get; set; }
        public DbSet<CashFlowSPResultDto> CashFlowResults { get; set; }

        // Security & Audit Enhancements
        public DbSet<AuditEntry> AuditEntries { get; set; }
        public DbSet<AuditConfiguration> AuditConfigurations { get; set; }
        public DbSet<AuditReport> AuditReports { get; set; }
        public DbSet<AuditReportExecution> AuditReportExecutions { get; set; }
        public DbSet<SecurityEvent> SecurityEvents { get; set; }
        public DbSet<SecurityAlertRule> SecurityAlertRules { get; set; }
        public DbSet<SecuritySettings> SecuritySettings { get; set; }
        public DbSet<BlockedIP> BlockedIPs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply all configurations in this assembly
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Register Advanced Reports as Keyless Entities
            builder.Entity<SalesMonthlyReportDto>().HasNoKey();
            builder.Entity<OperatingExpensesReportDto>().HasNoKey();
            builder.Entity<KPIReportDto>().HasNoKey();
            builder.Entity<RevenueByProjectReportDto>().HasNoKey();
            builder.Entity<SlowMovingInventoryReportDto>().HasNoKey();

            // Register SP Result DTOs as Keyless Entities
            builder.Entity<TrialBalanceSPResultDto>().HasNoKey();
            builder.Entity<BalanceSheetSPResultDto>().HasNoKey();
            builder.Entity<IncomeStatementSPResultDto>().HasNoKey();
            builder.Entity<AgingSPResultDto>().HasNoKey();
            builder.Entity<TaxReportSPResultDto>().HasNoKey();
            builder.Entity<GeneralLedgerSPResultDto>().HasNoKey();
            builder.Entity<SalesByCustomerSPResultDto>().HasNoKey();
            builder.Entity<InventoryMovementSPResultDto>().HasNoKey();
            builder.Entity<CashFlowSPResultDto>().HasNoKey();

            // Global Query Filter for Soft Delete
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    builder.Entity(entityType.ClrType).HasQueryFilter(ConvertFilterExpression(entityType.ClrType));
                }
            }

            // Decimal Precision
            foreach (var property in builder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }

        private static System.Linq.Expressions.LambdaExpression ConvertFilterExpression(System.Type type)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(type, "e");
            var property = System.Linq.Expressions.Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
            var condition = System.Linq.Expressions.Expression.Equal(property, System.Linq.Expressions.Expression.Constant(false));
            return System.Linq.Expressions.Expression.Lambda(condition, parameter);
        }
    }
}

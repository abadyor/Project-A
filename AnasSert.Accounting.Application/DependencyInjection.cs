using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Application.Services;
using Microsoft.Extensions.DependencyInjection;

// Add using for PermissionService interface
using AnasSert.Accounting.Application.Services;

namespace AnasSert.Accounting.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IChartOfAccountService, ChartOfAccountService>();
            services.AddScoped<IGeneralJournalService, GeneralJournalService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<ICustomerInvoiceService, CustomerInvoiceService>();
            services.AddScoped<ICostCenterService, CostCenterService>();
            services.AddScoped<ICurrencyService, CurrencyService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IPayrollService, PayrollService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IFixedAssetService, FixedAssetService>();
            services.AddScoped<IBankService, BankService>();
            services.AddScoped<IBudgetingService, BudgetingService>();
            services.AddScoped<IFinanceService, FinanceService>();
            services.AddScoped<IPaymentInvoicingService, PaymentInvoicingService>();
            services.AddScoped<IEntryRelationshipService, EntryRelationshipService>();
            services.AddScoped<IInvoiceTaxService, InvoiceTaxService>();
            services.AddScoped<ICostAllocationDetailService, CostAllocationDetailService>();
            services.AddScoped<ISupplierInvoiceService, SupplierInvoiceService>();
            services.AddScoped<IPaymentOrderService, PaymentOrderService>();
            services.AddScoped<IFixedAssetService, FixedAssetService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IHRService, HRService>();
            services.AddScoped<IBankService, BankService>();

            // New Services
            services.AddScoped<ITaxService, TaxService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IPaymentOrderService, PaymentOrderService>();
            services.AddScoped<IIntercompanyInvoiceService, IntercompanyInvoiceService>();

            // Authentication & Authorization
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IRoleService, RoleService>();


            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.Role, AnasSert.Accounting.Application.DTOs.RoleDto, AnasSert.Accounting.Application.DTOs.CreateRoleDto, AnasSert.Accounting.Application.DTOs.UpdateRoleDto>, RoleService>();

            // Audit Trail
            services.AddScoped<IAuditService, AuditService>();

            // Financial Consolidation
            services.AddScoped<IConsolidationService, ConsolidationService>();

            // Enhanced Inventory Services
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.InventoryBatch, AnasSert.Accounting.Application.DTOs.InventoryBatchDto, AnasSert.Accounting.Application.DTOs.CreateInventoryBatchDto, AnasSert.Accounting.Application.DTOs.UpdateInventoryBatchDto>, InventoryService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.InventoryCostLayer, AnasSert.Accounting.Application.DTOs.InventoryCostLayerDto, AnasSert.Accounting.Application.DTOs.CreateInventoryCostLayerDto, AnasSert.Accounting.Application.DTOs.UpdateInventoryCostLayerDto>, InventoryService>();

            // Enhanced HR Services
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.EmployeeAttendance, AnasSert.Accounting.Application.DTOs.EmployeeAttendanceDto, AnasSert.Accounting.Application.DTOs.CreateEmployeeAttendanceDto, AnasSert.Accounting.Application.DTOs.UpdateEmployeeAttendanceDto>, HRService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.LeaveRequest, AnasSert.Accounting.Application.DTOs.LeaveRequestDto, AnasSert.Accounting.Application.DTOs.CreateLeaveRequestDto, AnasSert.Accounting.Application.DTOs.UpdateLeaveRequestDto>, HRService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PayrollComponent, AnasSert.Accounting.Application.DTOs.PayrollComponentDto, AnasSert.Accounting.Application.DTOs.CreatePayrollComponentDto, AnasSert.Accounting.Application.DTOs.UpdatePayrollComponentDto>, PayrollService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.EmployeePayrollComponent, AnasSert.Accounting.Application.DTOs.EmployeePayrollComponentDto, AnasSert.Accounting.Application.DTOs.CreateEmployeePayrollComponentDto, AnasSert.Accounting.Application.DTOs.UpdateEmployeePayrollComponentDto>, PayrollService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PayrollEntry, AnasSert.Accounting.Application.DTOs.PayrollEntryDto, AnasSert.Accounting.Application.DTOs.CreatePayrollEntryDto, AnasSert.Accounting.Application.DTOs.UpdatePayrollEntryDto>, PayrollService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PayrollPeriod, AnasSert.Accounting.Application.DTOs.PayrollPeriodDto, AnasSert.Accounting.Application.DTOs.CreatePayrollPeriodDto, AnasSert.Accounting.Application.DTOs.UpdatePayrollPeriodDto>, PayrollService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PerformanceReview, AnasSert.Accounting.Application.DTOs.PerformanceReviewDto, AnasSert.Accounting.Application.DTOs.CreatePerformanceReviewDto, AnasSert.Accounting.Application.DTOs.UpdatePerformanceReviewDto>, HRService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.ReviewPeriod, AnasSert.Accounting.Application.DTOs.ReviewPeriodDto, AnasSert.Accounting.Application.DTOs.CreateReviewPeriodDto, AnasSert.Accounting.Application.DTOs.UpdateReviewPeriodDto>, HRService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PerformanceKPI, AnasSert.Accounting.Application.DTOs.PerformanceKPIDto, AnasSert.Accounting.Application.DTOs.CreatePerformanceKPIDto, AnasSert.Accounting.Application.DTOs.UpdatePerformanceKPIDto>, HRService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PerformanceGoal, AnasSert.Accounting.Application.DTOs.PerformanceGoalDto, AnasSert.Accounting.Application.DTOs.CreatePerformanceGoalDto, AnasSert.Accounting.Application.DTOs.UpdatePerformanceGoalDto>, HRService>();

            // Enhanced Banking Services
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankReconciliation, AnasSert.Accounting.Application.DTOs.BankReconciliationDto, AnasSert.Accounting.Application.DTOs.CreateBankReconciliationDto, AnasSert.Accounting.Application.DTOs.UpdateBankReconciliationDto>, BankService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankReconciliationItem, AnasSert.Accounting.Application.DTOs.BankReconciliationItemDto, AnasSert.Accounting.Application.DTOs.CreateBankReconciliationItemDto, AnasSert.Accounting.Application.DTOs.UpdateBankReconciliationItemDto>, BankService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankStatementImport, AnasSert.Accounting.Application.DTOs.BankStatementImportDto, AnasSert.Accounting.Application.DTOs.CreateBankStatementImportDto, AnasSert.Accounting.Application.DTOs.UpdateBankStatementImportDto>, BankService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankStatementTransaction, AnasSert.Accounting.Application.DTOs.BankStatementTransactionDto, AnasSert.Accounting.Application.DTOs.CreateBankStatementTransactionDto, AnasSert.Accounting.Application.DTOs.UpdateBankStatementTransactionDto>, BankService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PaymentBatch, AnasSert.Accounting.Application.DTOs.PaymentBatchDto, AnasSert.Accounting.Application.DTOs.CreatePaymentBatchDto, AnasSert.Accounting.Application.DTOs.UpdatePaymentBatchDto>, PaymentOrderService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.PaymentBatchLog, AnasSert.Accounting.Application.DTOs.PaymentBatchLogDto, AnasSert.Accounting.Application.DTOs.CreatePaymentBatchLogDto, AnasSert.Accounting.Application.DTOs.UpdatePaymentBatchLogDto>, PaymentOrderService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankIntegration, AnasSert.Accounting.Application.DTOs.BankIntegrationDto, AnasSert.Accounting.Application.DTOs.CreateBankIntegrationDto, AnasSert.Accounting.Application.DTOs.UpdateBankIntegrationDto>, BankService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankIntegrationLog, AnasSert.Accounting.Application.DTOs.BankIntegrationLogDto, AnasSert.Accounting.Application.DTOs.CreateBankIntegrationLogDto, AnasSert.Accounting.Application.DTOs.UpdateBankIntegrationLogDto>, BankService>();
            // services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BankApiConfiguration, AnasSert.Accounting.Application.DTOs.BankApiConfigurationDto, AnasSert.Accounting.Application.DTOs.CreateBankApiConfigurationDto, AnasSert.Accounting.Application.DTOs.UpdateBankApiConfigurationDto>, BankService>();

            // Enhanced Security & Audit Services
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.AuditEntry, AnasSert.Accounting.Application.DTOs.AuditEntryDto, AnasSert.Accounting.Application.DTOs.CreateAuditEntryDto, AnasSert.Accounting.Application.DTOs.UpdateAuditEntryDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.AuditConfiguration, AnasSert.Accounting.Application.DTOs.AuditConfigurationDto, AnasSert.Accounting.Application.DTOs.CreateAuditConfigurationDto, AnasSert.Accounting.Application.DTOs.UpdateAuditConfigurationDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.AuditReport, AnasSert.Accounting.Application.DTOs.AuditReportDto, AnasSert.Accounting.Application.DTOs.CreateAuditReportDto, AnasSert.Accounting.Application.DTOs.UpdateAuditReportDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.AuditReportExecution, AnasSert.Accounting.Application.DTOs.AuditReportExecutionDto, AnasSert.Accounting.Application.DTOs.CreateAuditReportExecutionDto, AnasSert.Accounting.Application.DTOs.UpdateAuditReportExecutionDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.SecurityEvent, AnasSert.Accounting.Application.DTOs.SecurityEventDto, AnasSert.Accounting.Application.DTOs.CreateSecurityEventDto, AnasSert.Accounting.Application.DTOs.UpdateSecurityEventDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.SecurityAlertRule, AnasSert.Accounting.Application.DTOs.SecurityAlertRuleDto, AnasSert.Accounting.Application.DTOs.CreateSecurityAlertRuleDto, AnasSert.Accounting.Application.DTOs.UpdateSecurityAlertRuleDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.SecuritySettings, AnasSert.Accounting.Application.DTOs.SecuritySettingsDto, AnasSert.Accounting.Application.DTOs.CreateSecuritySettingsDto, AnasSert.Accounting.Application.DTOs.UpdateSecuritySettingsDto>, AuditService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.BlockedIP, AnasSert.Accounting.Application.DTOs.BlockedIPDto, AnasSert.Accounting.Application.DTOs.CreateBlockedIPDto, AnasSert.Accounting.Application.DTOs.UpdateBlockedIPDto>, AuditService>();

            // Add Permission and User services
            // UserService with dependencies
            services.AddScoped<UserService>();
            services.AddScoped<IGenericService<AnasSert.Accounting.Domain.Entities.User, AnasSert.Accounting.Application.DTOs.UserDto, AnasSert.Accounting.Application.DTOs.CreateUserDto, AnasSert.Accounting.Application.DTOs.UpdateUserDto>, UserService>();

            // EntryDetail Service
            services.AddScoped<EntryDetailService>();

            return services;
        }
    }
}

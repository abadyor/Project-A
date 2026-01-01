using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnasSert.Accounting.Infrastructure.Persistence.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.CompanyNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.CompanyNameEN).HasMaxLength(200);
            builder.Property(e => e.TaxNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.TaxNumber).IsUnique();
            builder.Property(e => e.CommercialRegister).HasMaxLength(100);
            builder.Property(e => e.Address).IsRequired().HasMaxLength(500);
            builder.Property(e => e.City).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Phone).IsRequired().HasMaxLength(50);
            builder.Property(e => e.CurrencyCode).HasMaxLength(10);

            builder.HasOne(e => e.ParentCompany)
                .WithMany(e => e.Subsidiaries)
                .HasForeignKey(e => e.ParentCompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ChartOfAccountConfiguration : IEntityTypeConfiguration<ChartOfAccount>
    {
        public void Configure(EntityTypeBuilder<ChartOfAccount> builder)
        {
            builder.Property(e => e.AccountCode).IsRequired().HasMaxLength(50);
            builder.Property(e => e.AccountNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.AccountNameEN).HasMaxLength(200);
            builder.HasIndex(e => new { e.AccountCode, e.CompanyId }).IsUnique();

            builder.HasOne(e => e.ParentAccount)
                .WithMany(e => e.SubAccounts)
                .HasForeignKey(e => e.ParentAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Company)
                .WithMany(e => e.Accounts)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(e => e.CustomerCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.CustomerCode).IsUnique();
            builder.Property(e => e.CustomerName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.CustomerNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.TaxNumber).HasMaxLength(50);
            builder.Property(e => e.TaxCardNumber).HasMaxLength(50);
            builder.Property(e => e.City).HasMaxLength(100);
            builder.Property(e => e.Address).HasMaxLength(500);

            builder.HasOne(e => e.Company)
                .WithMany(e => e.Customers)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.Property(e => e.SupplierCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.SupplierCode).IsUnique();
            builder.Property(e => e.SupplierName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.SupplierNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.TaxNumber).HasMaxLength(50);
            builder.Property(e => e.BankDetails).HasMaxLength(500);

            builder.HasOne(e => e.Company)
                .WithMany(e => e.Suppliers)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.Property(e => e.ProjectCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.ProjectCode).IsUnique();
            builder.Property(e => e.ProjectName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.ContractNumber).IsRequired().HasMaxLength(100);
            builder.Property(e => e.ProjectLocation).HasMaxLength(500);

            builder.HasOne(e => e.Customer)
                .WithMany(e => e.Projects)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Company)
                .WithMany(e => e.Projects)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CostCenterConfiguration : IEntityTypeConfiguration<CostCenter>
    {
        public void Configure(EntityTypeBuilder<CostCenter> builder)
        {
            builder.Property(e => e.CostCenterCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.CostCenterCode).IsUnique();
            builder.Property(e => e.CostCenterName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.CostCenterNameAR).IsRequired().HasMaxLength(200);

            builder.HasOne(e => e.ParentCostCenter)
                .WithMany(e => e.SubCostCenters)
                .HasForeignKey(e => e.ParentCostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class GeneralJournalConfiguration : IEntityTypeConfiguration<GeneralJournal>
    {
        public void Configure(EntityTypeBuilder<GeneralJournal> builder)
        {
            builder.Property(e => e.JournalNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.JournalNumber).IsUnique();
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.ReferenceNumber).HasMaxLength(100);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class EntryDetailConfiguration : IEntityTypeConfiguration<EntryDetail>
    {
        public void Configure(EntityTypeBuilder<EntryDetail> builder)
        {
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.ReferenceNumber).HasMaxLength(100);

            builder.HasOne(e => e.GeneralJournal)
                .WithMany(e => e.EntryDetails)
                .HasForeignKey(e => e.JournalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CostCenter)
                .WithMany(e => e.EntryDetails)
                .HasForeignKey(e => e.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Project)
                .WithMany(e => e.EntryDetails)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CustomerInvoiceConfiguration : IEntityTypeConfiguration<CustomerInvoice>
    {
        public void Configure(EntityTypeBuilder<CustomerInvoice> builder)
        {
            builder.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
            builder.HasIndex(e => e.InvoiceNumber).IsUnique();
            builder.Property(e => e.PaymentTerms).HasMaxLength(500);

            builder.HasOne(e => e.Customer)
                .WithMany(e => e.Invoices)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class IntercompanyInvoiceConfiguration : IEntityTypeConfiguration<IntercompanyInvoice>
    {
        public void Configure(EntityTypeBuilder<IntercompanyInvoice> builder)
        {
            builder.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.InvoiceNumber).IsUnique();

            builder.HasOne(e => e.FromCompany)
                .WithMany()
                .HasForeignKey(e => e.FromCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ToCompany)
                .WithMany()
                .HasForeignKey(e => e.ToCompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class FixedAssetConfiguration : IEntityTypeConfiguration<FixedAsset>
    {
        public void Configure(EntityTypeBuilder<FixedAsset> builder)
        {
            builder.Property(e => e.AssetCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.AssetCode).IsUnique();
            builder.Property(e => e.AssetNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Location).HasMaxLength(500);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.EmployeeCode).IsUnique();
            builder.Property(e => e.EmployeeNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.NationalId).IsRequired().HasMaxLength(50);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class EntryRelationshipConfiguration : IEntityTypeConfiguration<EntryRelationship>
    {
        public void Configure(EntityTypeBuilder<EntryRelationship> builder)
        {
            builder.HasOne(e => e.SourceJournal)
                .WithMany()
                .HasForeignKey(e => e.SourceJournalId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SourceEntryDetail)
                .WithMany()
                .HasForeignKey(e => e.SourceEntryDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.TargetJournal)
                .WithMany()
                .HasForeignKey(e => e.TargetJournalId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.TargetEntryDetail)
                .WithMany()
                .HasForeignKey(e => e.TargetEntryDetailId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ApprovalChainConfiguration : IEntityTypeConfiguration<ApprovalChain>
    {
        public void Configure(EntityTypeBuilder<ApprovalChain> builder)
        {
            builder.Property(e => e.Comments).HasMaxLength(500);
        }
    }

    public class TaxRateConfiguration : IEntityTypeConfiguration<TaxRate>
    {
        public void Configure(EntityTypeBuilder<TaxRate> builder)
        {
            builder.Property(e => e.TaxCode).IsRequired().HasMaxLength(20);
            builder.HasIndex(e => e.TaxCode).IsUnique();
            builder.Property(e => e.TaxNameAR).IsRequired().HasMaxLength(100);
            builder.Property(e => e.TaxNameEN).HasMaxLength(100);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class PaymentOrderConfiguration : IEntityTypeConfiguration<PaymentOrder>
    {
        public void Configure(EntityTypeBuilder<PaymentOrder> builder)
        {
            builder.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.OrderNumber).IsUnique();
            builder.Property(e => e.Description).HasMaxLength(500);

            builder.HasOne(e => e.Supplier)
                .WithMany()
                .HasForeignKey(e => e.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Journal)
                .WithMany()
                .HasForeignKey(e => e.JournalId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.PaymentBatch)
                .WithMany(e => e.Payments)
                .HasForeignKey(e => e.PaymentBatchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class InvoiceTaxConfiguration : IEntityTypeConfiguration<InvoiceTax>
    {
        public void Configure(EntityTypeBuilder<InvoiceTax> builder)
        {
            builder.HasOne(e => e.Invoice)
                .WithMany(e => e.InvoiceTaxes)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.TaxRate)
                .WithMany()
                .HasForeignKey(e => e.TaxRateId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class AssetDepreciationConfiguration : IEntityTypeConfiguration<AssetDepreciation>
    {
        public void Configure(EntityTypeBuilder<AssetDepreciation> builder)
        {
            builder.HasOne(e => e.Asset)
                .WithMany(e => e.Depreciations)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.Property(e => e.ItemCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.ItemCode).IsUnique();
            builder.Property(e => e.ItemNameAR).IsRequired().HasMaxLength(200);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
    {
        public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
        {
            builder.HasOne(e => e.Item)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.Property(e => e.AccountNumber).IsRequired().HasMaxLength(100);
            builder.Property(e => e.BankName).IsRequired().HasMaxLength(200);
            builder.Property(e => e.BankNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.CurrencyCode).IsRequired().HasMaxLength(10);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class BankStatementConfiguration : IEntityTypeConfiguration<BankStatement>
    {
        public void Configure(EntityTypeBuilder<BankStatement> builder)
        {
            builder.HasOne(e => e.BankAccount)
                .WithMany(e => e.Statements)
                .HasForeignKey(e => e.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
    {
        public void Configure(EntityTypeBuilder<Payroll> builder)
        {
            builder.HasOne(e => e.Employee)
                .WithMany(e => e.Payrolls)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ProjectBudgetConfiguration : IEntityTypeConfiguration<ProjectBudget>
    {
        public void Configure(EntityTypeBuilder<ProjectBudget> builder)
        {
            builder.HasOne(e => e.Project)
                .WithMany(e => e.ProjectBudgets)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CostAllocationConfiguration : IEntityTypeConfiguration<CostAllocation>
    {
        public void Configure(EntityTypeBuilder<CostAllocation> builder)
        {
            builder.Property(e => e.AllocationName).IsRequired().HasMaxLength(100);
        }
    }

    public class CostAllocationDetailConfiguration : IEntityTypeConfiguration<CostAllocationDetail>
    {
        public void Configure(EntityTypeBuilder<CostAllocationDetail> builder)
        {
            builder.HasOne(e => e.Allocation)
                .WithMany(e => e.Details)
                .HasForeignKey(e => e.AllocationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class ProjectProvisionConfiguration : IEntityTypeConfiguration<ProjectProvision>
    {
        public void Configure(EntityTypeBuilder<ProjectProvision> builder)
        {
            builder.HasOne(e => e.Project)
                .WithMany(e => e.Provisions)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class IntercompanySettlementConfiguration : IEntityTypeConfiguration<IntercompanySettlement>
    {
        public void Configure(EntityTypeBuilder<IntercompanySettlement> builder)
        {
            builder.Property(e => e.SettlementNumber).IsRequired().HasMaxLength(50);

            // FIX: Multi-FK cycle protection
            builder.HasOne(e => e.FromCompany)
                .WithMany()
                .HasForeignKey(e => e.FromCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ToCompany)
                .WithMany()
                .HasForeignKey(e => e.ToCompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class FinancialPeriodConfiguration : IEntityTypeConfiguration<FinancialPeriod>
    {
        public void Configure(EntityTypeBuilder<FinancialPeriod> builder)
        {
            builder.Property(e => e.PeriodName).IsRequired().HasMaxLength(100);
        }
    }

    public class ClosingEntryConfiguration : IEntityTypeConfiguration<ClosingEntry>
    {
        public void Configure(EntityTypeBuilder<ClosingEntry> builder)
        {
            builder.HasOne(e => e.Period)
                .WithMany()
                .HasForeignKey(e => e.PeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ClosingJournal)
                .WithMany()
                .HasForeignKey(e => e.ClosingJournalId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ReportDefinitionConfiguration : IEntityTypeConfiguration<ReportDefinition>
    {
        public void Configure(EntityTypeBuilder<ReportDefinition> builder)
        {
            builder.Property(e => e.ReportCode).IsRequired().HasMaxLength(50);
            builder.Property(e => e.ReportNameAR).IsRequired().HasMaxLength(200);
            builder.Property(e => e.ReportNameEN).HasMaxLength(200);
            builder.HasIndex(e => e.ReportCode).IsUnique();
        }
    }

    public class ReportParameterConfiguration : IEntityTypeConfiguration<ReportParameter>
    {
        public void Configure(EntityTypeBuilder<ReportParameter> builder)
        {
            builder.Property(e => e.ParameterName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.ParameterLabelAR).HasMaxLength(200);
            builder.Property(e => e.ParameterLabelEN).HasMaxLength(200);
            builder.Property(e => e.DefaultValue).HasMaxLength(500);

            builder.HasOne(e => e.ReportDefinition)
                .WithMany(r => r.Parameters)
                .HasForeignKey(e => e.ReportDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class ReportHistoryConfiguration : IEntityTypeConfiguration<ReportHistory>
    {
        public void Configure(EntityTypeBuilder<ReportHistory> builder)
        {
            builder.Property(e => e.FilePath).HasMaxLength(500);

            builder.HasOne(e => e.ReportDefinition)
                .WithMany(r => r.History)
                .HasForeignKey(e => e.ReportDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.Property(e => e.CurrencyCode).IsRequired().HasMaxLength(10);
            builder.HasIndex(e => e.CurrencyCode).IsUnique();
            builder.Property(e => e.CurrencyName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.CurrencySymbol).HasMaxLength(10);
            builder.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        }
    }

    public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
    {
        public void Configure(EntityTypeBuilder<UserPermission> builder)
        {
            builder.HasKey(e => new { e.UserId, e.PermissionId });

            // Since we have composite key, ignore the inherited Id field
            builder.Ignore(e => e.Id);

            builder.HasOne(e => e.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Permission)
                .WithMany()
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

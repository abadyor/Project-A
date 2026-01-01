using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ProjectStatus
    {
        Pending,
        Planning,
        Active,
        OnHold,
        Completed,
        Cancelled,
        Suspended
    }

    public enum ProjectType
    {
        LongTerm,
        ShortTerm,
        Continuous,
        Internal
    }

    public class Project : BaseEntity
    {
        public string ProjectCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectNameAR { get; set; } = string.Empty;
        public string? ProjectDescription { get; set; }
        
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public string ContractNumber { get; set; } = string.Empty;
        public decimal ContractValue { get; set; }
        public DateTime ContractDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        
        public ProjectStatus Status { get; set; } = ProjectStatus.Pending;
        public string? ProjectManager { get; set; }
        public string? ProjectLocation { get; set; }
        
        public decimal TotalBudget { get; set; } = 0;
        public decimal ActualCost { get; set; } = 0;
        public decimal RetentionPercentage { get; set; } = 5;
        public int WarrantyPeriod { get; set; } = 12;

        public ICollection<CostCenter> CostCenters { get; set; } = new List<CostCenter>();
        public ICollection<EntryDetail> EntryDetails { get; set; } = new List<EntryDetail>();
        public ICollection<CustomerInvoice> Invoices { get; set; } = new List<CustomerInvoice>();
        public ICollection<IntercompanyInvoice> IntercompanyInvoices { get; set; } = new List<IntercompanyInvoice>();
        public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
        public ICollection<FixedAsset> FixedAssets { get; set; } = new List<FixedAsset>();
        public ICollection<ProjectBudget> ProjectBudgets { get; set; } = new List<ProjectBudget>();
        public ICollection<CostAllocationDetail> CostAllocationDetails { get; set; } = new List<CostAllocationDetail>();
        public ICollection<ProjectProvision> Provisions { get; set; } = new List<ProjectProvision>();
    }
}

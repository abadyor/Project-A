using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum BudgetType
    {
        Initial,
        Revised,
        Final
    }

    public enum AllocationType
    {
        Direct,
        Indirect,
        Overhead,
        Administrative
    }

    public enum AllocationMethod
    {
        Percentage,
        FixedAmount,
        ActivityBased,
        HeadCount
    }

    public enum ProvisionType
    {
        Risk,
        Warranty,
        Completion,
        Legal,
        Tax,
        Environmental
    }

    public enum AllocationStatus
    {
        Active,
        Completed,
        Cancelled
    }

    public class ProjectBudget : BaseEntity
    {
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public BudgetType BudgetType { get; set; }
        public int BudgetYear { get; set; }
        public int? BudgetMonth { get; set; }
        
        public int AccountId { get; set; }
        public ChartOfAccount? Account { get; set; }
        
        public decimal BudgetAmount { get; set; }
        public decimal ActualAmount { get; set; } = 0;
        public decimal Variance { get; set; } = 0;
    }

    public class CostAllocation : BaseEntity
    {
        public string AllocationCode { get; set; } = string.Empty;
        public string AllocationName { get; set; } = string.Empty;
        
        public int SourceCompanyId { get; set; }
        public Company? SourceCompany { get; set; }
        
        public AllocationType AllocationType { get; set; }
        public AllocationMethod AllocationMethod { get; set; }
        public decimal TotalAmount { get; set; }
        
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        public AllocationStatus AllocationStatus { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
        
        public ICollection<CostAllocationDetail> Details { get; set; } = new List<CostAllocationDetail>();
    }

    public class CostAllocationDetail : BaseEntity
    {
        public int AllocationId { get; set; }
        public CostAllocation? Allocation { get; set; }
        
        public int? TargetCompanyId { get; set; }
        public Company? TargetCompany { get; set; }
        
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public int? CostCenterId { get; set; }
        public CostCenter? CostCenter { get; set; }
        
        public decimal? AllocationPercentage { get; set; }
        public decimal AllocationAmount { get; set; }
        public string? Description { get; set; }
    }

    public class ProjectProvision : BaseEntity
    {
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public ProvisionType ProvisionType { get; set; }
        public decimal ProvisionAmount { get; set; }
        public DateTime ProvisionDate { get; set; }
        public decimal ExpectedUtilization { get; set; } = 0;
        public decimal ActualUtilization { get; set; } = 0;
        public string? Description { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
    }
}

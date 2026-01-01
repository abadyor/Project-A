using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class ProjectBudgetDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public BudgetType BudgetType { get; set; }
        public int BudgetYear { get; set; }
        public int? BudgetMonth { get; set; }
        public int AccountId { get; set; }
        public decimal BudgetAmount { get; set; }
        public decimal ActualAmount { get; set; }
        public decimal Variance { get; set; }
    }

    public class CreateProjectBudgetDto
    {
        public int ProjectId { get; set; }
        public BudgetType BudgetType { get; set; }
        public int BudgetYear { get; set; }
        public int? BudgetMonth { get; set; }
        public int AccountId { get; set; }
        public decimal BudgetAmount { get; set; }
    }

    public class CostAllocationDto
    {
        public int Id { get; set; }
        public string AllocationCode { get; set; } = string.Empty;
        public string AllocationName { get; set; } = string.Empty;
        public int SourceCompanyId { get; set; }
        public AllocationType AllocationType { get; set; }
        public AllocationMethod AllocationMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public AllocationStatus AllocationStatus { get; set; }
    }

    public class CreateCostAllocationDto
    {
        public string AllocationCode { get; set; } = string.Empty;
        public string AllocationName { get; set; } = string.Empty;
        public int SourceCompanyId { get; set; }
        public AllocationType AllocationType { get; set; }
        public AllocationMethod AllocationMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class CostAllocationDetailDto
    {
        public int Id { get; set; }
        public int AllocationId { get; set; }
        public int? TargetCompanyId { get; set; }
        public int? ProjectId { get; set; }
        public int? CostCenterId { get; set; }
        public decimal? AllocationPercentage { get; set; }
        public decimal AllocationAmount { get; set; }
        public string? Description { get; set; }
    }

    public class ProjectProvisionDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public ProvisionType ProvisionType { get; set; }
        public decimal ProvisionAmount { get; set; }
        public DateTime ProvisionDate { get; set; }
        public decimal ExpectedUtilization { get; set; }
        public decimal ActualUtilization { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateProjectBudgetDto : CreateProjectBudgetDto
    {
    }

    public class UpdateCostAllocationDto : CreateCostAllocationDto
    {
        public AllocationStatus AllocationStatus { get; set; }
    }

    public class CreateProjectProvisionDto
    {
        public int ProjectId { get; set; }
        public ProvisionType ProvisionType { get; set; }
        public decimal ProvisionAmount { get; set; }
        public DateTime ProvisionDate { get; set; }
        public decimal ExpectedUtilization { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateProjectProvisionDto : CreateProjectProvisionDto
    {
        public decimal ActualUtilization { get; set; }
    }
}

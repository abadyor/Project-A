using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string ProjectCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string? ProjectDescription { get; set; }
        public string ContractNumber { get; set; } = string.Empty;
        public decimal ContractValue { get; set; }
        public DateTime? ContractDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public ProjectStatus Status { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal ActualCost { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int CompanyId { get; set; }
    }

    public class CreateProjectDto
    {
        public string ProjectCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string? ProjectDescription { get; set; }
        public string ContractNumber { get; set; } = string.Empty;
        public decimal ContractValue { get; set; }
        public DateTime ContractDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalBudget { get; set; }
        public int CustomerId { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateProjectDto : CreateProjectDto
    {
        public ProjectStatus Status { get; set; }
        public DateTime? ActualEndDate { get; set; }
    }
}

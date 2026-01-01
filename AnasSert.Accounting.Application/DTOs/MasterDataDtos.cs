using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class CostCenterDto
    {
        public int Id { get; set; }
        public string CostCenterCode { get; set; } = string.Empty;
        public string CostCenterName { get; set; } = string.Empty;
        public string CostCenterNameAR { get; set; } = string.Empty;
        public CostCenterType Type { get; set; }
        public int? ParentCostCenterId { get; set; }
        public int? ManagerId { get; set; }
        public int CompanyId { get; set; }
        public decimal Budget { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCostCenterDto
    {
        public string CostCenterCode { get; set; } = string.Empty;
        public string CostCenterName { get; set; } = string.Empty;
        public string CostCenterNameAR { get; set; } = string.Empty;
        public CostCenterType Type { get; set; }
        public int? ParentCostCenterId { get; set; }
        public int? ManagerId { get; set; }
        public int CompanyId { get; set; }
        public decimal Budget { get; set; }
    }

    public class UpdateCostCenterDto : CreateCostCenterDto
    {
        public bool IsActive { get; set; }
    }
}

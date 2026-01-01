using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum CostCenterType
    {
        Department,
        Project,
        Activity,
        Geographic,
        Administrative
    }

    public class CostCenter : BaseEntity
    {
        public string CostCenterCode { get; set; } = string.Empty;
        public string CostCenterName { get; set; } = string.Empty;
        public CostCenterType Type { get; set; }
        
        public int? ParentCostCenterId { get; set; }
        public CostCenter? ParentCostCenter { get; set; }
        public ICollection<CostCenter> SubCostCenters { get; set; } = new List<CostCenter>();
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int? ManagerId { get; set; }
        public decimal Budget { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        public ICollection<EntryDetail> EntryDetails { get; set; } = new List<EntryDetail>();
        public ICollection<FixedAsset> FixedAssets { get; set; } = new List<FixedAsset>();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<CostAllocationDetail> CostAllocationDetails { get; set; } = new List<CostAllocationDetail>();
    }
}

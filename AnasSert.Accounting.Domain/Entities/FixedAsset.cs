using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum AssetType
    {
        Building,
        Vehicle,
        Equipment,
        Furniture,
        Computer,
        Machinery
    }

    public enum DepreciationMethod
    {
        StraightLine,
        DecliningBalance
    }

    public enum AssetStatus
    {
        Active = 0,
        UnderMaintenance = 1,
        Sold = 2,
        Scrapped = 3,
        Disposed = 4
    }

    public class FixedAsset : BaseEntity
    {
        public string AssetCode { get; set; } = string.Empty;
        public string AssetNameAR { get; set; } = string.Empty;
        public string? AssetNameEN { get; set; }
        public AssetType AssetType { get; set; }
        
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal SalvageValue { get; set; } = 0;
        public int UsefulLife { get; set; }
        public DepreciationMethod DepreciationMethod { get; set; }
        public decimal CurrentBookValue { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int? CostCenterId { get; set; }
        public CostCenter? CostCenter { get; set; }
        
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public string? Location { get; set; }
        public AssetStatus Status { get; set; } = AssetStatus.Active;
        public bool IsActive => Status == AssetStatus.Active;

        public ICollection<AssetDepreciation> Depreciations { get; set; } = new List<AssetDepreciation>();
    }

    public class AssetDepreciation : BaseEntity
    {
        public int AssetId { get; set; }
        public FixedAsset? Asset { get; set; }
        
        public DateTime DepreciationDate { get; set; }
        public decimal DepreciationAmount { get; set; }
        public decimal AccumulatedDepreciation { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
    }
}

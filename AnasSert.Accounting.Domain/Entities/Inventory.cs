using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ItemType
    {
        Material,
        Equipment,
        Consumable,
        SparePart,
        Tool
    }

    public enum InventoryTransactionType
    {
        Purchase,
        Sale,
        Return,
        Adjustment,
        Transfer,
        Consumption
    }

    public enum InventoryStatus
    {
        Active = 0,
        Inactive = 1,
        Discontinued = 2,
        OutOfStock = 3
    }

    public class InventoryItem : BaseEntity
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemNameAR { get; set; } = string.Empty;
        public string? ItemNameEN { get; set; }
        public string ItemName => ItemNameEN ?? ItemNameAR;
        public ItemType ItemType { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        
        public decimal UnitCost { get; set; } = 0;
        public decimal SellingPrice { get; set; } = 0;
        public int MinStockLevel { get; set; } = 0;
        public int MaxStockLevel { get; set; } = 0;
        public int CurrentStock { get; set; } = 0;
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public InventoryStatus Status { get; set; } = InventoryStatus.Active;
        public bool IsActive => Status == InventoryStatus.Active;
        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
    }

    public class InventoryTransaction : BaseEntity
    {
        public int ItemId { get; set; }
        public InventoryItem? Item { get; set; }
        
        public DateTime TransactionDate { get; set; }
        public InventoryTransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public int? WarehouseId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class InventoryBatch : BaseEntity
    {
        public int InventoryItemId { get; set; }
        public InventoryItem? Item { get; set; }

        public string BatchNumber { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string SupplierBatch { get; set; } = string.Empty;

        // Calculated properties
        public bool IsExpired => DateTime.UtcNow > ExpiryDate;
        public int DaysUntilExpiry => (ExpiryDate - DateTime.UtcNow).Days;

        // Navigation properties
        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
    }

    public class InventoryCostLayer : BaseEntity
    {
        public int InventoryItemId { get; set; }
        public InventoryItem? Item { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal RemainingQuantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public string CostMethod { get; set; } = "FIFO"; // FIFO, LIFO, Weighted Average

        // Calculated properties
        public decimal TotalCost => RemainingQuantity * UnitCost;
        public decimal CostPerUnit => UnitCost;
    }
}





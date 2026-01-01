using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // Inventory Item DTOs (Basic Inventory Management)
    public class InventoryItemDto
    {
        public int Id { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemNameAR { get; set; } = string.Empty;
        public string? ItemNameEN { get; set; }
        public string ItemName => ItemNameEN ?? ItemNameAR;
        public ItemType ItemType { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal UnitCost { get; set; }
        public decimal SellingPrice { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public int CurrentStock { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public InventoryStatus Status { get; set; }
        public bool IsActive => Status == InventoryStatus.Active;
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateInventoryItemDto
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemNameAR { get; set; } = string.Empty;
        public string? ItemNameEN { get; set; }
        public ItemType ItemType { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal UnitCost { get; set; }
        public decimal SellingPrice { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateInventoryItemDto
    {
        public string? ItemNameAR { get; set; }
        public string? ItemNameEN { get; set; }
        public ItemType? ItemType { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? SellingPrice { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public InventoryStatus? Status { get; set; }
    }

    // Inventory Transaction DTOs
    public class InventoryTransactionDto
    {
        public int? Id { get; set; }
        public int? ItemId { get; set; }
        public string? ItemName { get; set; }
        public DateTime TransactionDate { get; set; }
        public InventoryTransactionType? TransactionType { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost { get; set; }
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int? WarehouseId { get; set; }
        public string? WarehouseName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateInventoryTransactionDto
    {
        public int ItemId { get; set; }
        public DateTime TransactionDate { get; set; }
        public InventoryTransactionType TransactionType { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public int? ProjectId { get; set; }
        public int? WarehouseId { get; set; }
    }

    public class UpdateInventoryTransactionDto
    {
        public DateTime? TransactionDate { get; set; }
        public InventoryTransactionType? TransactionType { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public int? ProjectId { get; set; }
        public int? WarehouseId { get; set; }
    }

    // Inventory Batch DTOs
    public class InventoryBatchDto
    {
        public int Id { get; set; }
        public int InventoryItemId { get; set; }
        public string? ItemName { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string SupplierBatch { get; set; } = string.Empty;
        public bool IsExpired { get; set; }
        public int DaysUntilExpiry { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateInventoryBatchDto
    {
        public int InventoryItemId { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string SupplierBatch { get; set; } = string.Empty;
    }

    public class UpdateInventoryBatchDto
    {
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? SupplierBatch { get; set; }
    }

    // Inventory Cost Layer DTOs
    public class InventoryCostLayerDto
    {
        public int Id { get; set; }
        public int InventoryItemId { get; set; }
        public string? ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal RemainingQuantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public string CostMethod { get; set; } = "FIFO";
        public decimal TotalCost { get; set; }
        public decimal CostPerUnit { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateInventoryCostLayerDto
    {
        public int InventoryItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal RemainingQuantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public string CostMethod { get; set; } = "FIFO";
    }

    public class UpdateInventoryCostLayerDto
    {
        public decimal? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RemainingQuantity { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? CostMethod { get; set; }
    }
}
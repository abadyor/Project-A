using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IInventoryService
    {
        // Inventory Batch methods
        Task<IReadOnlyList<InventoryBatchDto>> GetAllBatchesAsync();
        Task<InventoryBatchDto?> GetBatchByIdAsync(int id);
        Task<IReadOnlyList<InventoryBatchDto>> GetBatchesByItemAsync(int inventoryItemId);
        Task<IReadOnlyList<InventoryBatchDto>> GetExpiredBatchesAsync();
        Task<IReadOnlyList<InventoryBatchDto>> GetExpiringBatchesAsync(int daysAhead = 30);
        Task<InventoryBatchDto> CreateBatchAsync(CreateInventoryBatchDto dto);
        Task UpdateBatchAsync(int id, UpdateInventoryBatchDto dto);
        Task DeleteBatchAsync(int id);

        // Inventory Cost Layer methods
        Task<IReadOnlyList<InventoryCostLayerDto>> GetAllCostLayersAsync();
        Task<InventoryCostLayerDto?> GetCostLayerByIdAsync(int id);
        Task<IReadOnlyList<InventoryCostLayerDto>> GetCostLayersByItemAsync(int inventoryItemId);
        Task<InventoryCostLayerDto> CreateCostLayerAsync(CreateInventoryCostLayerDto dto);
        Task UpdateCostLayerAsync(int id, UpdateInventoryCostLayerDto dto);
        Task DeleteCostLayerAsync(int id);

        // Inventory Transaction methods
        Task<IReadOnlyList<InventoryTransactionDto>> GetAllTransactionsAsync();
        Task<InventoryTransactionDto?> GetTransactionByIdAsync(int id);
        Task<IReadOnlyList<InventoryTransactionDto>> GetTransactionsByItemIdAsync(int itemId);
        Task<InventoryTransactionDto> AddTransactionAsync(CreateInventoryTransactionDto dto, string createdBy);
        Task UpdateTransactionAsync(int id, UpdateInventoryTransactionDto dto, string updatedBy);
        Task DeleteTransactionAsync(int id);

        // Inventory calculations and reports
        Task<decimal> CalculateWeightedAverageCostAsync(int inventoryItemId);
        Task<IReadOnlyList<InventoryBatchDto>> GetSlowMovingBatchesAsync(int daysThreshold = 90);
        Task<decimal> GetTotalInventoryValueAsync();
        Task<Dictionary<string, decimal>> GetInventoryValueByCostMethodAsync();

        // Inventory Item methods
        Task<IReadOnlyList<InventoryItemDto>> GetAllItemsAsync();
        Task<InventoryItemDto?> GetItemByIdAsync(int id);
        Task<InventoryItemDto> CreateItemAsync(CreateInventoryItemDto dto);
        Task UpdateItemAsync(int id, UpdateInventoryItemDto dto);
        Task DeleteItemAsync(int id);
    }
}

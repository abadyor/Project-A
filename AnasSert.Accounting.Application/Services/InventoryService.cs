using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Application.Specifications;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AnasSert.Accounting.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IAsyncRepository<InventoryBatch> _batchRepository;
        private readonly IAsyncRepository<InventoryCostLayer> _costLayerRepository;
        private readonly IAsyncRepository<InventoryItem> _inventoryItemRepository;
        private readonly IAsyncRepository<InventoryTransaction> _transactionRepository;
        private readonly ILogger<InventoryService> _logger;

        public InventoryService(
            IAsyncRepository<InventoryBatch> batchRepository,
            IAsyncRepository<InventoryCostLayer> costLayerRepository,
            IAsyncRepository<InventoryItem> inventoryItemRepository,
            IAsyncRepository<InventoryTransaction> transactionRepository,
            ILogger<InventoryService> logger)
        {
            _batchRepository = batchRepository;
            _costLayerRepository = costLayerRepository;
            _inventoryItemRepository = inventoryItemRepository;
            _transactionRepository = transactionRepository;
            _logger = logger;
        }

        #region Inventory Batch Methods

        public async Task<IReadOnlyList<InventoryBatchDto>> GetAllBatchesAsync()
        {
            var batches = await _batchRepository.ListAsync();
            return batches.Select(MapToBatchDto).ToList();
        }

        public async Task<InventoryBatchDto?> GetBatchByIdAsync(int id)
        {
            var batch = await _batchRepository.GetByIdAsync(id);
            return batch != null ? MapToBatchDto(batch) : null;
        }

        public async Task<IReadOnlyList<InventoryBatchDto>> GetBatchesByItemAsync(int inventoryItemId)
        {
            var spec = new InventoryBatchesByItemSpecification(inventoryItemId);
            var batches = await _batchRepository.ListAsync(spec);
            return batches.Select(MapToBatchDto).ToList();
        }

        public async Task<IReadOnlyList<InventoryBatchDto>> GetExpiredBatchesAsync()
        {
            var spec = new ExpiredInventoryBatchesSpecification();
            var batches = await _batchRepository.ListAsync(spec);
            return batches.Select(MapToBatchDto).ToList();
        }

        public async Task<IReadOnlyList<InventoryBatchDto>> GetExpiringBatchesAsync(int daysAhead = 30)
        {
            var expiryThreshold = DateTime.UtcNow.AddDays(daysAhead);
            var spec = new ExpiringInventoryBatchesSpecification(expiryThreshold);
            var batches = await _batchRepository.ListAsync(spec);
            return batches.Select(MapToBatchDto).ToList();
        }

        public async Task<InventoryBatchDto> CreateBatchAsync(CreateInventoryBatchDto dto)
        {
            var batch = MapToBatchEntity(dto);

            await _batchRepository.AddAsync(batch);
            return MapToBatchDto(batch);
        }

        public async Task UpdateBatchAsync(int id, UpdateInventoryBatchDto dto)
        {
            var batch = await _batchRepository.GetByIdAsync(id);
            if (batch == null)
                throw new KeyNotFoundException($"Inventory batch with id {id} not found");

            MapToExistingBatchEntity(dto, batch);

            await _batchRepository.UpdateAsync(batch);
        }

        public async Task DeleteBatchAsync(int id)
        {
            var batch = await _batchRepository.GetByIdAsync(id);
            if (batch == null)
                throw new KeyNotFoundException($"Inventory batch with id {id} not found");

            await _batchRepository.DeleteAsync(batch);

        }

        #endregion

        #region Inventory Cost Layer Methods

        public async Task<IReadOnlyList<InventoryCostLayerDto>> GetAllCostLayersAsync()
        {
            var costLayers = await _costLayerRepository.ListAsync();
            return costLayers.Select(MapToCostLayerDto).ToList();
        }

        public async Task<InventoryCostLayerDto?> GetCostLayerByIdAsync(int id)
        {
            var costLayer = await _costLayerRepository.GetByIdAsync(id);
            return costLayer != null ? MapToCostLayerDto(costLayer) : null;
        }

        public async Task<IReadOnlyList<InventoryCostLayerDto>> GetCostLayersByItemAsync(int inventoryItemId)
        {
            var spec = new InventoryCostLayersByItemSpecification(inventoryItemId);
            var costLayers = await _costLayerRepository.ListAsync(spec);
            return costLayers.Select(MapToCostLayerDto).ToList();
        }

        public async Task<InventoryCostLayerDto> CreateCostLayerAsync(CreateInventoryCostLayerDto dto)
        {
            var costLayer = MapToCostLayerEntity(dto);

            await _costLayerRepository.AddAsync(costLayer);
            return MapToCostLayerDto(costLayer);
        }

        public async Task UpdateCostLayerAsync(int id, UpdateInventoryCostLayerDto dto)
        {
            var costLayer = await _costLayerRepository.GetByIdAsync(id);
            if (costLayer == null)
                throw new KeyNotFoundException($"Inventory cost layer with id {id} not found");

            MapToExistingCostLayerEntity(dto, costLayer);

            await _costLayerRepository.UpdateAsync(costLayer);
        }

        public async Task DeleteCostLayerAsync(int id)
        {
            var costLayer = await _costLayerRepository.GetByIdAsync(id);
            if (costLayer == null)
                throw new KeyNotFoundException($"Inventory cost layer with id {id} not found");

            await _costLayerRepository.DeleteAsync(costLayer);
        }

        #endregion

        #region Calculations and Reports

        public async Task<decimal> CalculateWeightedAverageCostAsync(int inventoryItemId)
        {
            var costLayers = await GetCostLayersByItemAsync(inventoryItemId);
            if (!costLayers.Any())
                return 0;

            var totalValue = costLayers.Sum(cl => cl.TotalCost);
            var totalQuantity = costLayers.Sum(cl => cl.Quantity);

            return totalQuantity > 0 ? totalValue / totalQuantity : 0;
        }

        public async Task<IReadOnlyList<InventoryBatchDto>> GetSlowMovingBatchesAsync(int daysThreshold = 90)
        {
            var thresholdDate = DateTime.UtcNow.AddDays(-daysThreshold);
            var spec = new SlowMovingInventoryBatchesSpecification(thresholdDate);
            var batches = await _batchRepository.ListAsync(spec);

            return batches.Select(MapToBatchDto).ToList();
        }

        public async Task<decimal> GetTotalInventoryValueAsync()
        {
            var batches = await _batchRepository.ListAllAsync();
            return batches.Sum(b => b.Quantity * b.UnitCost);
        }

        public async Task<Dictionary<string, decimal>> GetInventoryValueByCostMethodAsync()
        {
            var costLayers = await _costLayerRepository.ListAllAsync();
            return costLayers
                .GroupBy(cl => cl.CostMethod)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(cl => cl.TotalCost)
                );
        }

        public async Task<IReadOnlyList<InventoryItemDto>> GetAllItemsAsync()
        {
            var items = await _inventoryItemRepository.ListAllAsync();
            return items.Select(MapToItemDto).ToList();
        }

        public async Task<InventoryItemDto?> GetItemByIdAsync(int id)
        {
            var item = await _inventoryItemRepository.GetByIdAsync(id);
            return item != null ? MapToItemDto(item) : null;
        }

        #endregion

        #region Mapping Methods

        private static InventoryBatchDto MapToBatchDto(InventoryBatch batch)
        {
            var dto = new InventoryBatchDto
            {
                Id = batch.Id,
                InventoryItemId = batch.InventoryItemId,
                BatchNumber = batch.BatchNumber,
                ExpiryDate = batch.ExpiryDate,
                ManufacturingDate = batch.ManufacturingDate,
                Quantity = batch.Quantity,
                UnitCost = batch.UnitCost,
                SupplierBatch = batch.SupplierBatch,
                CreatedAt = batch.CreatedAt,
                CreatedBy = batch.CreatedBy
            };

            // Manual property mapping for navigation and calculated properties
            if (batch.Item != null)
            {
                dto.ItemName = batch.Item.ItemName;
            }

            dto.IsExpired = batch.ExpiryDate < DateTime.UtcNow;
            dto.DaysUntilExpiry = (batch.ExpiryDate - DateTime.UtcNow).Days;

            return dto;
        }

        private static InventoryCostLayerDto MapToCostLayerDto(InventoryCostLayer costLayer)
        {
            var dto = new InventoryCostLayerDto
            {
                Id = costLayer.Id,
                InventoryItemId = costLayer.InventoryItemId,
                Quantity = costLayer.Quantity,
                UnitCost = costLayer.UnitCost,
                RemainingQuantity = costLayer.RemainingQuantity,
                TransactionDate = costLayer.TransactionDate,
                CostMethod = costLayer.CostMethod,
                CreatedAt = costLayer.CreatedAt,
                CreatedBy = costLayer.CreatedBy
            };

            // Manual property mapping
            if (costLayer.Item != null)
            {
                dto.ItemName = costLayer.Item.ItemName;
            }

            dto.TotalCost = costLayer.RemainingQuantity * costLayer.UnitCost;
            dto.CostPerUnit = costLayer.UnitCost;

            return dto;
        }

        private static InventoryBatch MapToBatchEntity(CreateInventoryBatchDto dto)
        {
            return new InventoryBatch
            {
                InventoryItemId = dto.InventoryItemId,
                BatchNumber = dto.BatchNumber,
                ExpiryDate = dto.ExpiryDate,
                ManufacturingDate = dto.ManufacturingDate,
                Quantity = dto.Quantity,
                UnitCost = dto.UnitCost,
                SupplierBatch = dto.SupplierBatch,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static void MapToExistingBatchEntity(UpdateInventoryBatchDto dto, InventoryBatch batch)
        {
            if (!string.IsNullOrEmpty(dto.BatchNumber)) batch.BatchNumber = dto.BatchNumber;
            if (dto.ExpiryDate.HasValue) batch.ExpiryDate = dto.ExpiryDate.Value;
            if (dto.ManufacturingDate.HasValue) batch.ManufacturingDate = dto.ManufacturingDate.Value;
            if (dto.Quantity.HasValue) batch.Quantity = dto.Quantity.Value;
            if (dto.UnitCost.HasValue) batch.UnitCost = dto.UnitCost.Value;
            if (!string.IsNullOrEmpty(dto.SupplierBatch)) batch.SupplierBatch = dto.SupplierBatch;
        }

        private static InventoryCostLayer MapToCostLayerEntity(CreateInventoryCostLayerDto dto)
        {
            return new InventoryCostLayer
            {
                InventoryItemId = dto.InventoryItemId,
                Quantity = dto.Quantity,
                UnitCost = dto.UnitCost,
                RemainingQuantity = dto.RemainingQuantity,
                TransactionDate = dto.TransactionDate,
                CostMethod = dto.CostMethod,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static void MapToExistingCostLayerEntity(UpdateInventoryCostLayerDto dto, InventoryCostLayer costLayer)
        {
            if (dto.Quantity.HasValue) costLayer.Quantity = dto.Quantity.Value;
            if (dto.UnitCost.HasValue) costLayer.UnitCost = dto.UnitCost.Value;
            if (dto.RemainingQuantity.HasValue) costLayer.RemainingQuantity = dto.RemainingQuantity.Value;
            if (dto.TransactionDate.HasValue) costLayer.TransactionDate = dto.TransactionDate.Value;
            if (!string.IsNullOrEmpty(dto.CostMethod)) costLayer.CostMethod = dto.CostMethod;
        }

        private static InventoryTransactionDto MapToTransactionDto(InventoryTransaction transaction)
        {
            var dto = new InventoryTransactionDto
            {
                Id = transaction.Id,
                ItemId = transaction.ItemId,
                TransactionDate = transaction.TransactionDate,
                TransactionType = transaction.TransactionType,
                Quantity = transaction.Quantity,
                UnitCost = transaction.UnitCost,
                TotalCost = transaction.TotalCost,
                ReferenceType = transaction.ReferenceType,
                ReferenceId = transaction.ReferenceId,
                ProjectId = transaction.ProjectId,
                WarehouseId = transaction.WarehouseId,
                CreatedAt = transaction.CreatedAt,
                CreatedBy = transaction.CreatedBy
            };

            // Manual property mapping for navigation properties
            if (transaction.Item != null)
            {
                dto.ItemName = transaction.Item.ItemName;
            }

            if (transaction.Project != null)
            {
                dto.ProjectName = transaction.Project.ProjectNameAR;
            }

            return dto;
        }

        private static InventoryTransaction MapToTransactionEntity(CreateInventoryTransactionDto dto)
        {
            return new InventoryTransaction
            {
                ItemId = dto.ItemId,
                TransactionDate = dto.TransactionDate,
                TransactionType = dto.TransactionType,
                Quantity = (int)dto.Quantity,
                UnitCost = dto.UnitCost ?? 0,
                TotalCost = dto.Quantity * (dto.UnitCost ?? 0),
                ReferenceType = dto.ReferenceType,
                ReferenceId = dto.ReferenceId,
                ProjectId = dto.ProjectId,
                WarehouseId = dto.WarehouseId,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static void MapToExistingTransactionEntity(UpdateInventoryTransactionDto dto, InventoryTransaction transaction)
        {
            if (dto.TransactionDate.HasValue) transaction.TransactionDate = dto.TransactionDate.Value;
            if (dto.TransactionType.HasValue) transaction.TransactionType = dto.TransactionType.Value;
            if (dto.Quantity.HasValue) transaction.Quantity = (int)dto.Quantity.Value;
            if (dto.UnitCost.HasValue) transaction.UnitCost = dto.UnitCost.Value;
            if (dto.ReferenceType != null) transaction.ReferenceType = dto.ReferenceType;
            if (dto.ReferenceId.HasValue) transaction.ReferenceId = dto.ReferenceId.Value;
            if (dto.ProjectId.HasValue) transaction.ProjectId = dto.ProjectId.Value;
            if (dto.WarehouseId.HasValue) transaction.WarehouseId = dto.WarehouseId.Value;

            // Recalculate total cost
            transaction.TotalCost = transaction.Quantity * transaction.UnitCost;
        }

        private static InventoryItemDto MapToItemDto(InventoryItem item)
        {
            return new InventoryItemDto
            {
                Id = item.Id,
                ItemCode = item.ItemCode,
                ItemNameAR = item.ItemNameAR,
                ItemNameEN = item.ItemNameEN,
                ItemType = item.ItemType,
                UnitOfMeasure = item.UnitOfMeasure,
                UnitCost = item.UnitCost,
                SellingPrice = item.SellingPrice,
                MinStockLevel = item.MinStockLevel,
                MaxStockLevel = item.MaxStockLevel,
                CurrentStock = item.CurrentStock,
                CompanyId = item.CompanyId,
                Status = item.Status,
                CreatedAt = item.CreatedAt,
                CreatedBy = item.CreatedBy
            };
        }

        #endregion

        #region Transaction Methods

        public async Task<IReadOnlyList<InventoryTransactionDto>> GetAllTransactionsAsync()
        {
            var transactions = await _transactionRepository.ListAllAsync();
            return transactions.Select(MapToTransactionDto).ToList();
        }

        public async Task<InventoryTransactionDto?> GetTransactionByIdAsync(int id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            return transaction != null ? MapToTransactionDto(transaction) : null;
        }

        public async Task<IReadOnlyList<InventoryTransactionDto>> GetTransactionsByItemIdAsync(int itemId)
        {
            var spec = new InventoryTransactionsByItemSpecification(itemId);
            var transactions = await _transactionRepository.ListAsync(spec);
            return transactions.Select(MapToTransactionDto).ToList();
        }

        public async Task<InventoryTransactionDto> AddTransactionAsync(CreateInventoryTransactionDto dto, string createdBy)
        {
            var transaction = MapToTransactionEntity(dto);
            transaction.CreatedBy = createdBy;
            transaction.CreatedAt = DateTime.UtcNow;

            await _transactionRepository.AddAsync(transaction);
            return MapToTransactionDto(transaction);
        }

        public async Task UpdateTransactionAsync(int id, UpdateInventoryTransactionDto dto, string updatedBy)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
                throw new KeyNotFoundException($"Inventory transaction with id {id} not found");

            MapToExistingTransactionEntity(dto, transaction);
            transaction.LastModifiedBy = updatedBy;
            transaction.LastModifiedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction);
        }

        public async Task DeleteTransactionAsync(int id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
                throw new KeyNotFoundException($"Inventory transaction with id {id} not found");

            await _transactionRepository.DeleteAsync(transaction);
        }

        #endregion

        #region Inventory Item Methods

        public async Task<InventoryItemDto> CreateItemAsync(CreateInventoryItemDto dto)
        {
            var item = MapToItemEntity(dto);
            await _inventoryItemRepository.AddAsync(item);
            return MapToItemDto(item);
        }

        public async Task UpdateItemAsync(int id, UpdateInventoryItemDto dto)
        {
            var item = await _inventoryItemRepository.GetByIdAsync(id);
            if (item == null)
                throw new KeyNotFoundException($"Inventory item with id {id} not found");

            MapToExistingItemEntity(dto, item);
            await _inventoryItemRepository.UpdateAsync(item);
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await _inventoryItemRepository.GetByIdAsync(id);
            if (item == null)
                throw new KeyNotFoundException($"Inventory item with id {id} not found");

            await _inventoryItemRepository.DeleteAsync(item);
        }

        private static InventoryItem MapToItemEntity(CreateInventoryItemDto dto)
        {
            return new InventoryItem
            {
                ItemCode = dto.ItemCode,
                ItemNameAR = dto.ItemNameAR,
                ItemNameEN = dto.ItemNameEN,
                ItemType = dto.ItemType,
                UnitOfMeasure = dto.UnitOfMeasure,
                UnitCost = dto.UnitCost,
                SellingPrice = dto.SellingPrice,
                MinStockLevel = dto.MinStockLevel,
                MaxStockLevel = dto.MaxStockLevel,
                CurrentStock = 0, // Start with zero stock
                CompanyId = dto.CompanyId,
                Status = InventoryStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static void MapToExistingItemEntity(UpdateInventoryItemDto dto, InventoryItem item)
        {
            if (!string.IsNullOrEmpty(dto.ItemNameAR)) item.ItemNameAR = dto.ItemNameAR;
            if (!string.IsNullOrEmpty(dto.ItemNameEN)) item.ItemNameEN = dto.ItemNameEN;
            if (dto.ItemType.HasValue) item.ItemType = dto.ItemType.Value;
            if (!string.IsNullOrEmpty(dto.UnitOfMeasure)) item.UnitOfMeasure = dto.UnitOfMeasure;
            if (dto.UnitCost.HasValue) item.UnitCost = dto.UnitCost.Value;
            if (dto.SellingPrice.HasValue) item.SellingPrice = dto.SellingPrice.Value;
            if (dto.MinStockLevel.HasValue) item.MinStockLevel = dto.MinStockLevel.Value;
            if (dto.MaxStockLevel.HasValue) item.MaxStockLevel = dto.MaxStockLevel.Value;
            if (dto.Status.HasValue) item.Status = dto.Status.Value;
        }

        #endregion
    }
}
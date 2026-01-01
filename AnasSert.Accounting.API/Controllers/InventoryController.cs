using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<InventoryItemDto>>> GetAllItems()
        {
            var items = await _inventoryService.GetAllItemsAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<InventoryItemDto>> CreateItem(CreateInventoryItemDto dto)
        {
            var item = await _inventoryService.CreateItemAsync(dto);
            return CreatedAtAction(nameof(GetAllItems), new { id = item.Id }, item);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryItemDto>> GetItemById(int id)
        {
            var item = await _inventoryService.GetItemByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, UpdateInventoryItemDto dto)
        {
            await _inventoryService.UpdateItemAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            await _inventoryService.DeleteItemAsync(id);
            return NoContent();
        }

        #region Inventory Batch Endpoints

        [HttpGet("batches")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetAllBatches()
        {
            var batches = await _inventoryService.GetAllBatchesAsync();
            return Ok(batches);
        }

        [HttpGet("batches/{id}")]
        public async Task<ActionResult<InventoryBatchDto>> GetBatchById(int id)
        {
            var batch = await _inventoryService.GetBatchByIdAsync(id);
            if (batch == null)
                return NotFound();

            return Ok(batch);
        }

        [HttpGet("items/{itemId}/batches")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetBatchesByItem(int itemId)
        {
            var batches = await _inventoryService.GetBatchesByItemAsync(itemId);
            return Ok(batches);
        }

        [HttpGet("batches/expired")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetExpiredBatches()
        {
            var batches = await _inventoryService.GetExpiredBatchesAsync();
            return Ok(batches);
        }

        [HttpGet("batches/expiring")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetExpiringBatches([FromQuery] int daysAhead = 30)
        {
            var batches = await _inventoryService.GetExpiringBatchesAsync(daysAhead);
            return Ok(batches);
        }

        [HttpPost("batches")]
        public async Task<ActionResult<InventoryBatchDto>> CreateBatch(CreateInventoryBatchDto dto)
        {
            var batch = await _inventoryService.CreateBatchAsync(dto);
            return CreatedAtAction(nameof(GetBatchById), new { id = batch.Id }, batch);
        }

        [HttpPut("batches/{id}")]
        public async Task<IActionResult> UpdateBatch(int id, UpdateInventoryBatchDto dto)
        {
            await _inventoryService.UpdateBatchAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("batches/{id}")]
        public async Task<IActionResult> DeleteBatch(int id)
        {
            await _inventoryService.DeleteBatchAsync(id);
            return NoContent();
        }

        #endregion

        #region Inventory Cost Layer Endpoints

        [HttpGet("cost-layers")]
        public async Task<ActionResult<IReadOnlyList<InventoryCostLayerDto>>> GetAllCostLayers()
        {
            var costLayers = await _inventoryService.GetAllCostLayersAsync();
            return Ok(costLayers);
        }

        [HttpGet("cost-layers/{id}")]
        public async Task<ActionResult<InventoryCostLayerDto>> GetCostLayerById(int id)
        {
            var costLayer = await _inventoryService.GetCostLayerByIdAsync(id);
            if (costLayer == null)
                return NotFound();

            return Ok(costLayer);
        }

        [HttpGet("items/{itemId}/cost-layers")]
        public async Task<ActionResult<IReadOnlyList<InventoryCostLayerDto>>> GetCostLayersByItem(int itemId)
        {
            var costLayers = await _inventoryService.GetCostLayersByItemAsync(itemId);
            return Ok(costLayers);
        }

        [HttpPost("cost-layers")]
        public async Task<ActionResult<InventoryCostLayerDto>> CreateCostLayer(CreateInventoryCostLayerDto dto)
        {
            var costLayer = await _inventoryService.CreateCostLayerAsync(dto);
            return CreatedAtAction(nameof(GetCostLayerById), new { id = costLayer.Id }, costLayer);
        }

        [HttpPut("cost-layers/{id}")]
        public async Task<IActionResult> UpdateCostLayer(int id, UpdateInventoryCostLayerDto dto)
        {
            await _inventoryService.UpdateCostLayerAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("cost-layers/{id}")]
        public async Task<IActionResult> DeleteCostLayer(int id)
        {
            await _inventoryService.DeleteCostLayerAsync(id);
            return NoContent();
        }

        #endregion

        #region Calculations and Reports

        [HttpGet("items/{itemId}/weighted-average-cost")]
        public async Task<ActionResult<decimal>> GetWeightedAverageCost(int itemId)
        {
            var cost = await _inventoryService.CalculateWeightedAverageCostAsync(itemId);
            return Ok(cost);
        }

        [HttpGet("batches/slow-moving")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetSlowMovingBatches([FromQuery] int daysThreshold = 90)
        {
            var batches = await _inventoryService.GetSlowMovingBatchesAsync(daysThreshold);
            return Ok(batches);
        }

        [HttpGet("total-value")]
        public async Task<ActionResult<decimal>> GetTotalInventoryValue()
        {
            var value = await _inventoryService.GetTotalInventoryValueAsync();
            return Ok(value);
        }

        [HttpGet("value-by-cost-method")]
        public async Task<ActionResult<Dictionary<string, decimal>>> GetInventoryValueByCostMethod()
        {
            var values = await _inventoryService.GetInventoryValueByCostMethodAsync();
            return Ok(values);
        }

        #endregion
    }
}
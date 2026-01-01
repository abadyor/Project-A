using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryBatchesController : BaseController<InventoryBatch, InventoryBatchDto, CreateInventoryBatchDto, UpdateInventoryBatchDto>
    {
        private readonly IGenericService<InventoryBatch, InventoryBatchDto, CreateInventoryBatchDto, UpdateInventoryBatchDto> _batchService;

        public InventoryBatchesController(
            IGenericService<InventoryBatch, InventoryBatchDto, CreateInventoryBatchDto, UpdateInventoryBatchDto> batchService)
            : base(batchService)
        {
            _batchService = batchService;
        }

        [HttpGet("item/{itemId}")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetBatchesByItem(int itemId)
        {
            try
            {
                var batches = await _batchService.GetAllAsync();
                var filteredBatches = batches.Where(b => b.InventoryItemId == itemId).ToList();
                return Ok(filteredBatches);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("expiring-soon")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetExpiringSoon(int daysAhead = 30)
        {
            try
            {
                var batches = await _batchService.GetAllAsync();
                var expiringSoon = batches.Where(b => b.DaysUntilExpiry <= daysAhead && b.DaysUntilExpiry > 0).ToList();
                return Ok(expiringSoon);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("expired")]
        public async Task<ActionResult<IReadOnlyList<InventoryBatchDto>>> GetExpiredBatches()
        {
            try
            {
                var batches = await _batchService.GetAllAsync();
                var expired = batches.Where(b => b.IsExpired).ToList();
                return Ok(expired);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

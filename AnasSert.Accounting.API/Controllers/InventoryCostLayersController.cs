using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryCostLayersController : BaseController<InventoryCostLayer, InventoryCostLayerDto, CreateInventoryCostLayerDto, UpdateInventoryCostLayerDto>
    {
        private readonly IGenericService<InventoryCostLayer, InventoryCostLayerDto, CreateInventoryCostLayerDto, UpdateInventoryCostLayerDto> _costLayerService;

        public InventoryCostLayersController(
            IGenericService<InventoryCostLayer, InventoryCostLayerDto, CreateInventoryCostLayerDto, UpdateInventoryCostLayerDto> costLayerService)
            : base(costLayerService)
        {
            _costLayerService = costLayerService;
        }

        [HttpGet("item/{itemId}")]
        public async Task<ActionResult<IReadOnlyList<InventoryCostLayerDto>>> GetCostLayersByItem(int itemId)
        {
            try
            {
                var costLayers = await _costLayerService.GetAllAsync();
                var filteredLayers = costLayers.Where(cl => cl.InventoryItemId == itemId).ToList();
                return Ok(filteredLayers);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("fifo/{itemId}")]
        public async Task<ActionResult<IReadOnlyList<InventoryCostLayerDto>>> GetFIFOCostLayers(int itemId)
        {
            try
            {
                var costLayers = await _costLayerService.GetAllAsync();
                var fifoLayers = costLayers
                    .Where(cl => cl.InventoryItemId == itemId)
                    .OrderBy(cl => cl.TransactionDate)
                    .ToList();
                return Ok(fifoLayers);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("lifo/{itemId}")]
        public async Task<ActionResult<IReadOnlyList<InventoryCostLayerDto>>> GetLIFOCostLayers(int itemId)
        {
            try
            {
                var costLayers = await _costLayerService.GetAllAsync();
                var lifoLayers = costLayers
                    .Where(cl => cl.InventoryItemId == itemId)
                    .OrderByDescending(cl => cl.TransactionDate)
                    .ToList();
                return Ok(lifoLayers);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

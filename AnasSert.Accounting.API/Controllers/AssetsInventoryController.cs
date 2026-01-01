using System.Threading.Tasks;
using System.Security.Claims;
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
    public class InventoryItemsController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        public InventoryItemsController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // Transactions
        [HttpGet("transactions/item/{itemId}")]
        public async Task<ActionResult<IReadOnlyList<InventoryTransactionDto>>> GetTransactionsByItem(int itemId)
        {
            return Ok(await _inventoryService.GetTransactionsByItemIdAsync(itemId));
        }

        [HttpGet("transactions/{id}")]
        public async Task<ActionResult<InventoryTransactionDto>> GetTransactionById(int id)
        {
            return Ok(await _inventoryService.GetTransactionByIdAsync(id));
        }

        [HttpPost("transactions")]
        public async Task<ActionResult<InventoryTransactionDto>> AddTransaction(CreateInventoryTransactionDto transactionDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            return Ok(await _inventoryService.AddTransactionAsync(transactionDto, userId));
        }

        [HttpPut("transactions/{id}")]
        public async Task<ActionResult> UpdateTransaction(int id, UpdateInventoryTransactionDto transactionDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _inventoryService.UpdateTransactionAsync(id, transactionDto, userId);
            return NoContent();
        }

        [HttpDelete("transactions/{id}")]
        public async Task<ActionResult> DeleteTransaction(int id)
        {
            await _inventoryService.DeleteTransactionAsync(id);
            return NoContent();
        }
    }
}

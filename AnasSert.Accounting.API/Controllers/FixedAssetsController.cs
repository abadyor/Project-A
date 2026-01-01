using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FixedAssetsController : BaseController<FixedAsset, FixedAssetDto, CreateFixedAssetDto, UpdateFixedAssetDto>
    {
        private readonly IFixedAssetService _assetService;

        public FixedAssetsController(IFixedAssetService service) : base(service)
        {
            _assetService = service;
        }

        [HttpPost]
        public override async Task<ActionResult<FixedAssetDto>> Create([FromBody] CreateFixedAssetDto createDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _assetService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] UpdateFixedAssetDto updateDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.UpdateAsync(id, updateDto, userId);
            return NoContent();
        }

        // عمليات إدارة الأصول
        [HttpPost("{id}/transfer")]
        public async Task<IActionResult> Transfer(int id, [FromBody] TransferAssetDto transferDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.TransferAsync(id, transferDto.NewCostCenterId, userId);
            return NoContent();
        }

        [HttpPost("{id}/maintenance")]
        public async Task<IActionResult> Maintenance(int id, [FromBody] MaintenanceDto maintenanceDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.MaintenanceAsync(id, userId, maintenanceDto.Notes);
            return NoContent();
        }

        [HttpPost("{id}/dispose")]
        public async Task<IActionResult> Dispose(int id, [FromBody] DisposeAssetDto disposeDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.DisposeAsync(id, userId, disposeDto.Reason);
            return NoContent();
        }

        [HttpPost("{id}/sell")]
        public async Task<IActionResult> Sell(int id, [FromBody] SellAssetDto sellDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.SellAsync(id, sellDto.SalePrice, userId);
            return NoContent();
        }

        // حساب الإهلاك
        [HttpPost("{id}/calculate-depreciation")]
        public async Task<IActionResult> CalculateDepreciation(int id, [FromQuery] DateTime calculationDate)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.CalculateDepreciationAsync(id, calculationDate, userId);
            return NoContent();
        }

        // عرض تفاصيل الأصل
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var asset = await _assetService.GetByIdAsync(id);
            if (asset == null)
                return NotFound();

            return Ok(asset);
        }

        // عرض تاريخ الإهلاك
        [HttpGet("{id}/depreciation-history")]
        public async Task<IActionResult> GetDepreciationHistory(int id)
        {
            var history = await _assetService.GetDepreciationHistoryAsync(id);
            return Ok(history);
        }

        // إنشاء قيد الشراء
        [HttpPost("{id}/generate-purchase-journal")]
        public async Task<IActionResult> GeneratePurchaseJournal(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _assetService.GeneratePurchaseJournalAsync(id, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }

        // إنشاء قيد الإهلاك
        [HttpPost("{id}/generate-depreciation-journal")]
        public async Task<IActionResult> GenerateDepreciationJournal(int id, [FromBody] DepreciationJournalDto depreciationDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _assetService.GenerateDepreciationJournalAsync(id, depreciationDto.DepreciationDate, depreciationDto.DepreciationAmount, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }

        // Depreciation operations
        [HttpGet("depreciations/asset/{assetId}")]
        public async Task<IActionResult> GetDepreciationsByAsset(int assetId)
        {
            var depreciations = await _assetService.GetDepreciationsByAssetIdAsync(assetId);
            return Ok(depreciations);
        }

        [HttpGet("depreciations/{id}")]
        public async Task<IActionResult> GetDepreciationById(int id)
        {
            var depreciation = await _assetService.GetDepreciationByIdAsync(id);
            if (depreciation == null)
                return NotFound();
            return Ok(depreciation);
        }

        [HttpPost("depreciations")]
        public async Task<IActionResult> AddDepreciation([FromBody] CreateAssetDepreciationDto depreciationDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var depreciation = await _assetService.AddDepreciationAsync(depreciationDto, userId);
            return CreatedAtAction(nameof(GetDepreciationById), new { id = depreciation.Id }, depreciation);
        }

        [HttpPut("depreciations/{id}")]
        public async Task<IActionResult> UpdateDepreciation(int id, [FromBody] UpdateAssetDepreciationDto depreciationDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _assetService.UpdateDepreciationAsync(id, depreciationDto, userId);
            return NoContent();
        }

        [HttpDelete("depreciations/{id}")]
        public async Task<IActionResult> DeleteDepreciation(int id)
        {
            await _assetService.DeleteDepreciationAsync(id);
            return NoContent();
        }
    }

    // DTOs إضافية للعمليات
    public class TransferAssetDto
    {
        public int NewCostCenterId { get; set; }
    }

    public class MaintenanceDto
    {
        public string Notes { get; set; } = string.Empty;
    }

    public class DisposeAssetDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class SellAssetDto
    {
        public decimal SalePrice { get; set; }
    }

    public class DepreciationJournalDto
    {
        public DateTime DepreciationDate { get; set; }
        public decimal DepreciationAmount { get; set; }
    }
}

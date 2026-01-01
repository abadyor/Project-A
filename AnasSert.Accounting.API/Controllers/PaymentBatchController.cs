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
    public class PaymentBatchController : BaseController<PaymentBatch, PaymentBatchDto, CreatePaymentBatchDto, UpdatePaymentBatchDto>
    {
        private readonly IGenericService<PaymentBatch, PaymentBatchDto, CreatePaymentBatchDto, UpdatePaymentBatchDto> _batchService;

        public PaymentBatchController(
            IGenericService<PaymentBatch, PaymentBatchDto, CreatePaymentBatchDto, UpdatePaymentBatchDto> batchService)
            : base(batchService)
        {
            _batchService = batchService;
        }

        [HttpPost("create-batch")]
        public async Task<ActionResult<PaymentBatchDto>> CreatePaymentBatch(CreatePaymentBatchDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
                var result = await _batchService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{batchId}/approve")]
        public async Task<ActionResult<PaymentBatchDto>> ApproveBatch(int batchId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdatePaymentBatchDto
                {
                    Status = BatchStatus.Approved,
                    ApprovedDate = DateTime.UtcNow
                };

                await _batchService.UpdateAsync(batchId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{batchId}/process")]
        public async Task<ActionResult<PaymentBatchDto>> ProcessBatch(int batchId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdatePaymentBatchDto
                {
                    Status = BatchStatus.Processing,
                    ProcessedDate = DateTime.UtcNow
                };

                await _batchService.UpdateAsync(batchId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{batchId}/complete")]
        public async Task<ActionResult<PaymentBatchDto>> CompleteBatch(int batchId, [FromBody] CompleteBatchDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdatePaymentBatchDto
                {
                    Status = BatchStatus.Completed,
                    ProcessedAmount = dto.ProcessedAmount,
                    FailedPayments = dto.FailedPayments
                };

                await _batchService.UpdateAsync(batchId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IReadOnlyList<PaymentBatchDto>>> GetBatchesByStatus(BatchStatus status)
        {
            try
            {
                var batches = await _batchService.GetAllAsync();
                var filteredBatches = batches.Where(b => b.Status == status).ToList();
                return Ok(filteredBatches);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IReadOnlyList<PaymentBatchDto>>> GetBatchesByCompany(int companyId)
        {
            try
            {
                var batches = await _batchService.GetAllAsync();
                var companyBatches = batches.Where(b => b.CompanyId == companyId).ToList();
                return Ok(companyBatches);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{batchId}/add-payment")]
        public async Task<ActionResult<PaymentBatchDto>> AddPaymentToBatch(int batchId, [FromBody] AddPaymentToBatchDto dto)
        {
            try
            {
                // This would typically update the batch with new payment
                // For now, returning the batch
                var batch = await _batchService.GetByIdAsync(batchId);
                if (batch == null)
                    return NotFound("Batch not found");

                return Ok(batch);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{batchId}/remove-payment/{paymentId}")]
        public async Task<ActionResult<PaymentBatchDto>> RemovePaymentFromBatch(int batchId, int paymentId)
        {
            try
            {
                // This would typically remove payment from batch
                // For now, returning the batch
                var batch = await _batchService.GetByIdAsync(batchId);
                if (batch == null)
                    return NotFound("Batch not found");

                return Ok(batch);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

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
    public class BankReconciliationController : BaseController<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>
    {
        private readonly IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto> _reconciliationService;

        public BankReconciliationController(
            IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto> reconciliationService)
            : base(reconciliationService)
        {
            _reconciliationService = reconciliationService;
        }

        [HttpPost("{reconciliationId}/reconcile")]
        public async Task<ActionResult<BankReconciliationDto>> PerformReconciliation(int reconciliationId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                // Get reconciliation
                var reconciliation = await _reconciliationService.GetByIdAsync(reconciliationId);
                if (reconciliation == null)
                    return NotFound("Reconciliation not found");

                // Update status to reconciled
                var updateDto = new UpdateBankReconciliationDto
                {
                    Status = ReconciliationStatus.Reconciled,
                    ReconciledDate = DateTime.UtcNow
                };

                await _reconciliationService.UpdateAsync(reconciliationId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("account/{bankAccountId}")]
        public async Task<ActionResult<IReadOnlyList<BankReconciliationDto>>> GetReconciliationsByAccount(int bankAccountId)
        {
            try
            {
                var reconciliations = await _reconciliationService.GetAllAsync();
                var accountReconciliations = reconciliations.Where(r => r.BankAccountId == bankAccountId).ToList();
                return Ok(accountReconciliations);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("unreconciled/{bankAccountId}")]
        public async Task<ActionResult<IReadOnlyList<BankReconciliationDto>>> GetUnreconciledItems(int bankAccountId)
        {
            try
            {
                var reconciliations = await _reconciliationService.GetAllAsync();
                var unreconciled = reconciliations.Where(r =>
                    r.BankAccountId == bankAccountId &&
                    r.Status != ReconciliationStatus.Reconciled).ToList();
                return Ok(unreconciled);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{reconciliationId}/auto-match")]
        public async Task<ActionResult<AutoMatchResultDto>> AutoMatchTransactions(int reconciliationId, [FromBody] AutoMatchCriteriaDto criteria)
        {
            try
            {
                // This would typically be handled by a bank reconciliation service
                // For now, returning a basic result
                var result = new AutoMatchResultDto
                {
                    ReconciliationId = reconciliationId,
                    MatchedTransactions = 15,
                    UnmatchedTransactions = 3,
                    DiscrepanciesFound = 1,
                    TotalMatchedAmount = 45000.00m
                };

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
